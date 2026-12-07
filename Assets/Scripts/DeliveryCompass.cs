using UnityEngine;

/// <summary>
/// Flèche GPS 3D qui pointe en permanence vers l'objectif actif du DeliveryManager.
/// À placer sur un objet enfant de la voiture (au-dessus du toit) dont l'axe +Z (bleu) est la pointe de la flèche.
/// </summary>
public class DeliveryCompass : MonoBehaviour
{
    [Header("Références")]
    [SerializeField] private DeliveryManager deliveryManager;

    [Header("Comportement")]
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float hideWhenCloserThan = 3f;

    [Header("Couleur dynamique (optionnel)")]
    [SerializeField] private Renderer[] arrowRenderers;
    [SerializeField] private Color pickupColor = new Color(1f, 0.75f, 0f);   // Jaune/Orange : aller chercher le colis
    [SerializeField] private Color dropoffColor = new Color(0.2f, 0.9f, 0.4f); // Vert : livrer au client

    private void Start()
    {
        if (deliveryManager == null)
        {
            deliveryManager = FindAnyObjectByType<DeliveryManager>();
        }

        if (deliveryManager != null)
        {
            deliveryManager.OnTargetChanged += HandleTargetChanged;
            // Applique la couleur initiale si une cible existe déjà
            UpdateArrowColor(!deliveryManager.HasPackage);
        }
    }

    private void OnDestroy()
    {
        if (deliveryManager != null)
        {
            deliveryManager.OnTargetChanged -= HandleTargetChanged;
        }
    }

    private void LateUpdate()
    {
        if (deliveryManager == null || deliveryManager.CurrentTarget == null)
        {
            SetVisualsVisible(false);
            return;
        }

        Vector3 direction = deliveryManager.CurrentTarget.transform.position - transform.position;
        direction.y = 0f; // On garde la flèche bien à l'horizontale

        float distance = direction.magnitude;
        if (distance < hideWhenCloserThan)
        {
            SetVisualsVisible(false);
            return;
        }

        SetVisualsVisible(true);

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void HandleTargetChanged(DeliveryPoint newTarget, bool isPickup)
    {
        UpdateArrowColor(isPickup);
    }

    private void UpdateArrowColor(bool isPickup)
    {
        if (arrowRenderers == null || arrowRenderers.Length == 0)
        {
            return;
        }

        Color targetColor = isPickup ? pickupColor : dropoffColor;
        foreach (Renderer rend in arrowRenderers)
        {
            if (rend != null)
            {
                rend.material.color = targetColor;
            }
        }
    }

    private void SetVisualsVisible(bool visible)
    {
        if (arrowRenderers == null)
        {
            return;
        }

        foreach (Renderer rend in arrowRenderers)
        {
            if (rend != null && rend.enabled != visible)
            {
                rend.enabled = visible;
            }
        }
    }
}
