using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Gère la boucle de livraison :
/// 1. Choisit un point de retrait (Pickup).
/// 2. Quand le joueur le touche, il récupère le colis.
/// 3. Choisit un point de livraison (Dropoff).
/// 4. Quand le joueur le touche, la livraison est validée et on recommence.
/// </summary>
public class DeliveryManager : MonoBehaviour
{
    [Header("Points dans la ville")]
    [Tooltip("Zones où le joueur récupère un colis (ex: restaurants, entrepôts).")]
    [SerializeField] private List<DeliveryPoint> pickupPoints = new List<DeliveryPoint>();

    [Tooltip("Zones où le joueur livre le colis (ex: maisons, bureaux).")]
    [SerializeField] private List<DeliveryPoint> dropoffPoints = new List<DeliveryPoint>();

    [Header("État (lecture seule)")]
    [SerializeField] private bool hasPackage;
    [SerializeField] private int deliveriesCompleted;

    private DeliveryPoint _currentTarget;
    private DeliveryPoint _lastPickup;
    private DeliveryPoint _lastDropoff;

    public bool HasPackage => hasPackage;
    public int DeliveriesCompleted => deliveriesCompleted;
    public DeliveryPoint CurrentTarget => _currentTarget;

    // Événements pour le GPS (Étape 4) et l'UI / GameManager (Étape 5)
    public event Action<DeliveryPoint, bool> OnTargetChanged; // (cible, estUnPickup)
    public event Action OnPackagePickedUp;
    public event Action<int> OnPackageDelivered; // (nombre total de livraisons)

    private void Start()
    {
        foreach (DeliveryPoint point in pickupPoints)
        {
            if (point != null) point.Initialize(this);
        }

        foreach (DeliveryPoint point in dropoffPoints)
        {
            if (point != null) point.Initialize(this);
        }

        StartNewMission();
    }

    public void StartNewMission()
    {
        hasPackage = false;
        DeliveryPoint nextPickup = ChooseRandomPoint(pickupPoints, _lastPickup);
        _lastPickup = nextPickup;
        SetCurrentTarget(nextPickup, isPickup: true);
    }

    public void OnPlayerReachedPoint(DeliveryPoint point)
    {
        if (point != _currentTarget)
        {
            return;
        }

        if (!hasPackage)
        {
            // Colis récupéré -> direction un point de livraison
            hasPackage = true;
            Debug.Log($"[Livraison] Colis récupéré à : {point.PointName} ! Direction le client.");
            OnPackagePickedUp?.Invoke();

            DeliveryPoint nextDropoff = ChooseRandomPoint(dropoffPoints, _lastDropoff);
            _lastDropoff = nextDropoff;
            SetCurrentTarget(nextDropoff, isPickup: false);
        }
        else
        {
            // Colis livré -> +1 livraison et nouvelle mission
            deliveriesCompleted++;
            Debug.Log($"[Livraison] Colis livré à : {point.PointName} ! Total livraisons : {deliveriesCompleted}");
            OnPackageDelivered?.Invoke(deliveriesCompleted);

            StartNewMission();
        }
    }

    private void SetCurrentTarget(DeliveryPoint newTarget, bool isPickup)
    {
        if (_currentTarget != null)
        {
            _currentTarget.SetAsActiveTarget(false);
        }

        _currentTarget = newTarget;

        if (_currentTarget == null)
        {
            Debug.LogWarning("[DeliveryManager] Aucun point configuré dans la liste !");
            return;
        }

        _currentTarget.SetAsActiveTarget(true);
        OnTargetChanged?.Invoke(_currentTarget, isPickup);
    }

    private DeliveryPoint ChooseRandomPoint(List<DeliveryPoint> points, DeliveryPoint exclude)
    {
        if (points == null || points.Count == 0)
        {
            return null;
        }

        if (points.Count == 1)
        {
            return points[0];
        }

        DeliveryPoint chosen;
        int safety = 0;
        do
        {
            chosen = points[UnityEngine.Random.Range(0, points.Count)];
            safety++;
        }
        while ((chosen == null || chosen == exclude) && safety < 20);

        return chosen;
    }
}
