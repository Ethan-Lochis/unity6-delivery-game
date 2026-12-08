using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Point du réseau routier pour le trafic.
/// Aux carrefours, ajoutez plusieurs points dans "Next Waypoints" : les voitures choisiront au hasard !
/// </summary>
public class TrafficWaypoint : MonoBehaviour
{
    [Tooltip("Points suivants possibles depuis ce point (1 seul en ligne droite, plusieurs à un carrefour).")]
    [SerializeField] private List<TrafficWaypoint> nextWaypoints = new List<TrafficWaypoint>();

    [Header("Aperçu éditeur")]
    [Tooltip("Prévisualise la voie de droite dans la vue Scène (doit correspondre au Lane Offset des voitures).")]
    [SerializeField] private float previewLaneOffset = 3.5f;

    public IReadOnlyList<TrafficWaypoint> NextWaypoints => nextWaypoints;

    /// <summary>
    /// Retourne un point suivant au hasard, en évitant de faire demi-tour vers previousWaypoint
    /// (sauf si c'est la seule sortie / cul-de-sac).
    /// </summary>
    public TrafficWaypoint GetNextWaypoint(TrafficWaypoint previousWaypoint = null)
    {
        if (nextWaypoints == null || nextWaypoints.Count == 0)
        {
            return null;
        }

        // Construit la liste des choix valides sans le point d'où l'on vient
        List<TrafficWaypoint> choices = new List<TrafficWaypoint>();
        foreach (TrafficWaypoint wp in nextWaypoints)
        {
            if (wp != null && wp != previousWaypoint)
            {
                choices.Add(wp);
            }
        }

        if (choices.Count > 0)
        {
            return choices[Random.Range(0, choices.Count)];
        }

        // Cul-de-sac : on autorise le demi-tour si c'est l'unique option
        foreach (TrafficWaypoint wp in nextWaypoints)
        {
            if (wp != null) return wp;
        }

        return null;
    }

    private void OnDrawGizmos()
    {
        // Point de carrefour bien visible
        Gizmos.color = Color.white;
        Gizmos.DrawSphere(transform.position, 0.55f);

        if (nextWaypoints == null)
        {
            return;
        }

        foreach (TrafficWaypoint next in nextWaypoints)
        {
            if (next == null) continue;

            Vector3 start = transform.position;
            Vector3 end = next.transform.position;
            Vector3 diff = end - start;
            diff.y = 0f;
            if (diff.sqrMagnitude < 0.01f) continue;

            Vector3 dir = diff.normalized;
            Vector3 right = Vector3.Cross(Vector3.up, dir);

            // Ligne centrale (verte)
            Gizmos.color = new Color(0.2f, 0.9f, 0.4f, 0.5f);
            Gizmos.DrawLine(start, end);

            // Aperçu de la voie de droite réelle (cyan) + flèche de direction
            Vector3 laneStart = start + right * previewLaneOffset;
            Vector3 laneEnd = end + right * previewLaneOffset;

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(laneStart, laneEnd);

            // Pointe de flèche au milieu de la voie
            Vector3 mid = Vector3.Lerp(laneStart, laneEnd, 0.55f);
            Vector3 arrowBack = mid - dir * 1.1f;
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(mid, arrowBack + right * 0.55f);
            Gizmos.DrawLine(mid, arrowBack - right * 0.55f);
        }
    }
}
