using UnityEngine;

/// <summary>
/// Représente une zone de retrait (Pickup) ou de livraison (Dropoff) dans la ville.
/// À placer sur un GameObject équipé d'un Collider (coché "Is Trigger").
/// </summary>
[RequireComponent(typeof(Collider))]
public class DeliveryPoint : MonoBehaviour
{
    [Header("Visuel de la zone")]
    [Tooltip("Objet visuel (ex: cylindre/anneau) affiché uniquement quand ce point est l'objectif actif.")]
    [SerializeField] private GameObject visualIndicator;

    [SerializeField] private string pointName = "Point de livraison";

    private DeliveryManager _manager;
    private bool _isActiveTarget;

    public string PointName => pointName;
    public bool IsActiveTarget => _isActiveTarget;

    private void Awake()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;

        SetAsActiveTarget(false);
    }

    public void Initialize(DeliveryManager manager)
    {
        _manager = manager;
    }

    /// <summary>
    /// Active ou désactive ce point comme objectif actuel du joueur.
    /// </summary>
    public void SetAsActiveTarget(bool active)
    {
        _isActiveTarget = active;

        if (visualIndicator != null)
        {
            visualIndicator.SetActive(active);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_isActiveTarget || _manager == null)
        {
            return;
        }

        // Vérifie si c'est la voiture du joueur (via le tag "Player" ou le composant CarController sur un parent)
        bool isPlayer = other.CompareTag("Player") || other.GetComponentInParent<CarController>() != null;
        if (!isPlayer)
        {
            return;
        }

        _manager.OnPlayerReachedPoint(this);
    }
}
