using System;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gère les règles de la partie : chronomètre, score, bonus de temps et fin de partie.
/// </summary>
public class GameManager : MonoBehaviour
{
    [Header("Réglages de la partie")]
    [SerializeField] private float startingTimeSeconds = 90f;
    [SerializeField] private float bonusTimePerDelivery = 15f;
    [SerializeField] private int moneyPerDelivery = 10;

    [Header("Références (auto-détectées si vides)")]
    [SerializeField] private DeliveryManager deliveryManager;
    [SerializeField] private CarController carController;

    private float _timeRemaining;
    private int _score;
    private int _deliveries;
    private bool _isGameOver;

    public float TimeRemaining => _timeRemaining;
    public int Score => _score;
    public int Deliveries => _deliveries;
    public bool IsGameOver => _isGameOver;

    public event Action<float> OnTimeChanged;
    public event Action<int, int> OnScoreChanged; // (score, livraisons)
    public event Action<int, int> OnGameOver;     // (scoreFinal, livraisonsFinales)

    private void Start()
    {
        Time.timeScale = 1f;

        if (deliveryManager == null)
        {
            deliveryManager = FindAnyObjectByType<DeliveryManager>();
        }

        if (carController == null)
        {
            carController = FindAnyObjectByType<CarController>();
        }

        if (deliveryManager != null)
        {
            deliveryManager.OnPackageDelivered += HandlePackageDelivered;
        }

        _timeRemaining = startingTimeSeconds;
        _score = 0;
        _deliveries = 0;
        _isGameOver = false;

        OnTimeChanged?.Invoke(_timeRemaining);
        OnScoreChanged?.Invoke(_score, _deliveries);
    }

    private void OnDestroy()
    {
        if (deliveryManager != null)
        {
            deliveryManager.OnPackageDelivered -= HandlePackageDelivered;
        }
    }

    private void Update()
    {
        if (_isGameOver)
        {
            return;
        }

        _timeRemaining -= Time.deltaTime;
        if (_timeRemaining <= 0f)
        {
            _timeRemaining = 0f;
            OnTimeChanged?.Invoke(_timeRemaining);
            TriggerGameOver();
            return;
        }

        OnTimeChanged?.Invoke(_timeRemaining);
    }

    private void HandlePackageDelivered(int totalDeliveries)
    {
        if (_isGameOver)
        {
            return;
        }

        _deliveries = totalDeliveries;
        _score += moneyPerDelivery;
        _timeRemaining += bonusTimePerDelivery;

        OnScoreChanged?.Invoke(_score, _deliveries);
        OnTimeChanged?.Invoke(_timeRemaining);
    }

    private void TriggerGameOver()
    {
        _isGameOver = true;

        if (carController != null)
        {
            carController.enabled = false;
        }

        Time.timeScale = 0f;
        OnGameOver?.Invoke(_score, _deliveries);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
