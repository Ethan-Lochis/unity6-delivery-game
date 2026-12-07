using TMPro;
using UnityEngine;

/// <summary>
/// Met à jour l'interface utilisateur (HUD) : score, chronomètre, objectif actuel et écran de fin.
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("HUD en jeu")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text objectiveText;

    [Header("Écran de fin de partie")]
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TMP_Text finalScoreText;

    [Header("Références (auto-détectées si vides)")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private DeliveryManager deliveryManager;

    private void Start()
    {
        if (gameManager == null)
        {
            gameManager = FindAnyObjectByType<GameManager>();
        }

        if (deliveryManager == null)
        {
            deliveryManager = FindAnyObjectByType<DeliveryManager>();
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (gameManager != null)
        {
            gameManager.OnTimeChanged += UpdateTimer;
            gameManager.OnScoreChanged += UpdateScore;
            gameManager.OnGameOver += ShowGameOver;

            UpdateTimer(gameManager.TimeRemaining);
            UpdateScore(gameManager.Score, gameManager.Deliveries);
        }

        if (deliveryManager != null)
        {
            deliveryManager.OnTargetChanged += UpdateObjective;
            if (deliveryManager.CurrentTarget != null)
            {
                UpdateObjective(deliveryManager.CurrentTarget, !deliveryManager.HasPackage);
            }
        }
    }

    private void OnDestroy()
    {
        if (gameManager != null)
        {
            gameManager.OnTimeChanged -= UpdateTimer;
            gameManager.OnScoreChanged -= UpdateScore;
            gameManager.OnGameOver -= ShowGameOver;
        }

        if (deliveryManager != null)
        {
            deliveryManager.OnTargetChanged -= UpdateObjective;
        }
    }

    private void UpdateScore(int score, int deliveries)
    {
        if (scoreText != null)
        {
            scoreText.text = $"Gain : {score} € ({deliveries} colis)";
        }
    }

    private void UpdateTimer(float timeRemaining)
    {
        if (timerText == null)
        {
            return;
        }

        int totalSeconds = Mathf.CeilToInt(timeRemaining);
        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;
        timerText.text = $"Temps : {minutes:00}:{seconds:00}";

        // Passe le texte en rouge quand il reste moins de 15 secondes
        timerText.color = totalSeconds <= 15 ? Color.red : Color.white;
    }

    private void UpdateObjective(DeliveryPoint target, bool isPickup)
    {
        if (objectiveText == null || target == null)
        {
            return;
        }

        if (isPickup)
        {
            objectiveText.text = $"Va chercher le colis : {target.PointName}";
            objectiveText.color = new Color(1f, 0.8f, 0.2f);
        }
        else
        {
            objectiveText.text = $"Livre le colis à : {target.PointName}";
            objectiveText.color = new Color(0.3f, 1f, 0.5f);
        }
    }

    private void ShowGameOver(int finalScore, int finalDeliveries)
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = $"Temps écoulé !\nLivraisons : {finalDeliveries}\nGain total : {finalScore} €";
        }
    }

    /// <summary>
    /// À appeler depuis le bouton "Rejouer" de l'UI.
    /// </summary>
    public void OnRestartButtonClicked()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
}
