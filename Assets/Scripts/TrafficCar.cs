using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Fait circuler une voiture de trafic :
/// - Mode Réseau (recommandé) : suit les TrafficWaypoint et choisit aléatoirement aux carrefours.
/// - Mode Circuit simple : suit les enfants d'un "Waypoint Path" en boucle.
/// S'arrête automatiquement si un obstacle (joueur ou autre voiture) est devant elle.
/// </summary>
public class TrafficCar : MonoBehaviour
{
    [Header("Mode Réseau (recommandé : laisser vide pour auto-détecter le point le plus proche)")]
    [SerializeField] private TrafficWaypoint startingWaypoint;

    [Header("Mode Circuit simple (optionnel, utilisé seulement si rempli)")]
    [SerializeField] private Transform waypointPath;

    [Header("Vitesse & Virages")]
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float acceleration = 6f;
    [SerializeField] private float brakeDeceleration = 14f;
    [SerializeField] private float turnSpeed = 7f;
    [SerializeField] private float reachDistance = 7f;
    [Tooltip("Décalage vers la voie de droite (0 = suit exactement le point, ex: 3.5 = points au milieu de la route).")]
    [SerializeField] private float laneOffset = 3.5f;

    [Header("Détection d'obstacle & Croisements")]
    [SerializeField] private float detectionDistance = 6.5f;
    [SerializeField] private float sideDetectionDistance = 5.5f;
    [SerializeField] private float sensorHeight = 0.7f;
    [SerializeField] private float sensorForwardOffset = 2.2f;
    [SerializeField] private float sensorRadius = 0.8f;

    private readonly List<Transform> _pathWaypoints = new List<Transform>();
    private int _currentPathIndex;
    private TrafficWaypoint _currentNetworkWaypoint;
    private TrafficWaypoint _previousNetworkWaypoint;
    private Vector3 _segmentStartPos;
    private float _currentSpeed;
    private float _stoppedTimer;
    private float _deadlockBypassTimer;
    private float _deadlockTimeout;

    private void Start()
    {
        _segmentStartPos = transform.position;
        _deadlockTimeout = Random.Range(2.0f, 3.8f);

        if (waypointPath != null)
        {
            LoadPathWaypoints();
            if (_pathWaypoints.Count > 0)
            {
                _currentPathIndex = FindClosestPathIndex();
            }
        }
        else
        {
            _currentNetworkWaypoint = startingWaypoint != null
                ? startingWaypoint
                : FindBestStartingWaypoint();

            if (_currentNetworkWaypoint != null)
            {
                // On cale le début du segment sur l'axe central de la route (jamais sur la position latérale du véhicule)
                _previousNetworkWaypoint = FindPreviousWaypointFor(_currentNetworkWaypoint);
                if (_previousNetworkWaypoint != null)
                {
                    _segmentStartPos = _previousNetworkWaypoint.transform.position;
                }
                else
                {
                    Vector3 flatForward = transform.forward;
                    flatForward.y = 0f;
                    flatForward = flatForward.sqrMagnitude > 0.001f ? flatForward.normalized : Vector3.forward;
                    _segmentStartPos = _currentNetworkWaypoint.transform.position - flatForward * 50f;
                }
            }
        }
    }

    private void Update()
    {
        Transform targetTransform = GetCurrentTargetTransform();
        if (targetTransform == null)
        {
            return;
        }

        bool obstacleAhead = IsObstacleAhead(out bool hitIsTrafficCar);

        // Anti-blocage aux croisements : si bloquée par une autre voiture de trafic depuis un moment,
        // une des voitures (délai aléatoire) se dégage pour libérer le carrefour.
        if (obstacleAhead && hitIsTrafficCar)
        {
            _stoppedTimer += Time.deltaTime;
            if (_stoppedTimer >= _deadlockTimeout)
            {
                _deadlockBypassTimer = 1.5f;
                _stoppedTimer = 0f;
            }
        }
        else
        {
            _stoppedTimer = 0f;
        }

        if (_deadlockBypassTimer > 0f)
        {
            _deadlockBypassTimer -= Time.deltaTime;
            if (hitIsTrafficCar)
            {
                obstacleAhead = false;
            }
        }

        float targetSpeed = obstacleAhead ? 0f : maxSpeed;
        float rate = obstacleAhead ? brakeDeceleration : acceleration;
        _currentSpeed = Mathf.MoveTowards(_currentSpeed, targetSpeed, rate * Time.deltaTime);

        MoveTowardTarget(targetTransform);
    }

    private Transform GetCurrentTargetTransform()
    {
        if (waypointPath != null)
        {
            return _pathWaypoints.Count > 0 ? _pathWaypoints[_currentPathIndex] : null;
        }

        return _currentNetworkWaypoint != null ? _currentNetworkWaypoint.transform : null;
    }

    private void AdvanceToNextTarget()
    {
        Transform oldTarget = GetCurrentTargetTransform();
        if (oldTarget != null)
        {
            _segmentStartPos = oldTarget.position;
        }

        if (waypointPath != null)
        {
            _currentPathIndex = (_currentPathIndex + 1) % _pathWaypoints.Count;
        }
        else if (_currentNetworkWaypoint != null)
        {
            TrafficWaypoint next = _currentNetworkWaypoint.GetNextWaypoint(_previousNetworkWaypoint);
            if (next != null)
            {
                _previousNetworkWaypoint = _currentNetworkWaypoint;
                _currentNetworkWaypoint = next;
            }
        }
    }

    private void MoveTowardTarget(Transform target)
    {
        Vector3 aimPoint = GetAimPoint(target.position, out float distanceToSegmentEnd);

        if (distanceToSegmentEnd <= reachDistance)
        {
            AdvanceToNextTarget();
            target = GetCurrentTargetTransform();
            if (target == null) return;

            aimPoint = GetAimPoint(target.position, out _);
        }

        Vector3 toAim = aimPoint - transform.position;
        toAim.y = 0f;

        if (toAim.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(toAim.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }

        transform.position += transform.forward * (_currentSpeed * Time.deltaTime);
    }

    private Vector3 GetAimPoint(Vector3 targetPosition, out float distanceToEnd)
    {
        Vector3 start = _segmentStartPos;
        start.y = 0f;
        Vector3 end = targetPosition;
        end.y = 0f;
        Vector3 carPos = transform.position;
        carPos.y = 0f;

        Vector3 segment = end - start;
        float segmentLength = segment.magnitude;
        if (segmentLength < 0.01f)
        {
            distanceToEnd = 0f;
            return targetPosition;
        }

        Vector3 dir = segment / segmentLength;
        Vector3 rightVector = Vector3.Cross(Vector3.up, dir);

        // Projection de la voiture le long de la ligne droite entre start et end
        float along = Vector3.Dot(carPos - start, dir);
        distanceToEnd = segmentLength - along;

        // Point visé 4m devant sur la voie de droite : la voiture se cale vite dans sa voie puis roule droit
        float lookAheadDistance = Mathf.Clamp(along + 4f, 0f, segmentLength);
        return start + dir * lookAheadDistance + rightVector * laneOffset;
    }

    private void LoadPathWaypoints()
    {
        _pathWaypoints.Clear();
        for (int i = 0; i < waypointPath.childCount; i++)
        {
            _pathWaypoints.Add(waypointPath.GetChild(i));
        }
    }

    private int FindClosestPathIndex()
    {
        int bestIndex = 0;
        float bestDistSqr = float.MaxValue;

        for (int i = 0; i < _pathWaypoints.Count; i++)
        {
            float distSqr = (_pathWaypoints[i].position - transform.position).sqrMagnitude;
            if (distSqr < bestDistSqr)
            {
                bestDistSqr = distSqr;
                bestIndex = i;
            }
        }

        return bestIndex;
    }

    private TrafficWaypoint FindBestStartingWaypoint()
    {
        TrafficWaypoint[] allWaypoints = FindObjectsByType<TrafficWaypoint>();
        TrafficWaypoint bestInFront = null;
        float bestFrontDistSqr = float.MaxValue;
        TrafficWaypoint closestAny = null;
        float bestAnyDistSqr = float.MaxValue;

        foreach (TrafficWaypoint wp in allWaypoints)
        {
            Vector3 toWp = wp.transform.position - transform.position;
            toWp.y = 0f;
            float distSqr = toWp.sqrMagnitude;

            if (distSqr < bestAnyDistSqr)
            {
                bestAnyDistSqr = distSqr;
                closestAny = wp;
            }

            if (distSqr > 1f && Vector3.Dot(transform.forward, toWp.normalized) > 0.2f && distSqr < bestFrontDistSqr)
            {
                bestFrontDistSqr = distSqr;
                bestInFront = wp;
            }
        }

        return bestInFront != null ? bestInFront : closestAny;
    }

    private TrafficWaypoint FindPreviousWaypointFor(TrafficWaypoint target)
    {
        TrafficWaypoint[] allWaypoints = FindObjectsByType<TrafficWaypoint>();
        TrafficWaypoint best = null;
        float bestScore = float.MinValue;

        foreach (TrafficWaypoint wp in allWaypoints)
        {
            if (wp == target || wp.NextWaypoints == null) continue;

            bool connectsToTarget = false;
            for (int i = 0; i < wp.NextWaypoints.Count; i++)
            {
                if (wp.NextWaypoints[i] == target)
                {
                    connectsToTarget = true;
                    break;
                }
            }

            if (!connectsToTarget) continue;

            // Préfère le point situé derrière la voiture et aligné avec la route
            Vector3 roadDir = (target.transform.position - wp.transform.position);
            roadDir.y = 0f;
            if (roadDir.sqrMagnitude < 0.01f) continue;

            float alignment = Vector3.Dot(transform.forward, roadDir.normalized);
            if (alignment > bestScore)
            {
                bestScore = alignment;
                best = wp;
            }
        }

        return best;
    }

    private bool IsObstacleAhead(out bool hitIsTrafficCar)
    {
        hitIsTrafficCar = false;
        Vector3 origin = transform.position + Vector3.up * sensorHeight + transform.forward * sensorForwardOffset;

        // 1. Capteur principal droit devant
        if (CastSensor(origin, transform.forward, detectionDistance, out RaycastHit frontHit))
        {
            hitIsTrafficCar = frontHit.transform.GetComponentInParent<TrafficCar>() != null;
            return true;
        }

        // 2. Capteurs en diagonale (croisements) : priorité à droite + véhicule déjà engagé
        Vector3 rightDiag = Quaternion.Euler(0f, 32f, 0f) * transform.forward;
        if (CastSensor(origin, rightDiag, sideDetectionDistance, out RaycastHit rightHit))
        {
            hitIsTrafficCar = rightHit.transform.GetComponentInParent<TrafficCar>() != null;
            return true;
        }

        Vector3 leftDiag = Quaternion.Euler(0f, -32f, 0f) * transform.forward;
        if (CastSensor(origin, leftDiag, sideDetectionDistance * 0.75f, out RaycastHit leftHit))
        {
            // À gauche, on s'arrête seulement si l'autre voiture est déjà engagée devant nous
            Vector3 toOther = leftHit.transform.position - transform.position;
            if (Vector3.Dot(transform.forward, toOther) > 2f)
            {
                hitIsTrafficCar = leftHit.transform.GetComponentInParent<TrafficCar>() != null;
                return true;
            }
        }

        return false;
    }

    private bool CastSensor(Vector3 origin, Vector3 direction, float distance, out RaycastHit validHit)
    {
        if (Physics.SphereCast(origin, sensorRadius, direction, out validHit, distance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (validHit.transform.IsChildOf(transform) || validHit.transform == transform)
            {
                return false;
            }

            // Ignore le sol / route si jamais le rayon touche bas
            if (validHit.normal.y > 0.7f && validHit.transform.GetComponentInParent<CarController>() == null && validHit.transform.GetComponentInParent<TrafficCar>() == null)
            {
                return false;
            }

            return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position + Vector3.up * sensorHeight + transform.forward * sensorForwardOffset;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(origin + transform.forward * detectionDistance, sensorRadius);
        Gizmos.DrawLine(origin, origin + transform.forward * detectionDistance);

        if (waypointPath != null && waypointPath.childCount >= 2)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypointPath.childCount; i++)
            {
                Transform a = waypointPath.GetChild(i);
                Transform b = waypointPath.GetChild((i + 1) % waypointPath.childCount);
                Gizmos.DrawSphere(a.position, 0.4f);
                Gizmos.DrawLine(a.position, b.position);
            }
        }
    }
}
