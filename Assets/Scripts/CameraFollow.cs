using UnityEngine;

/// <summary>
/// Caméra à la troisième personne qui suit la voiture avec un léger lissage.
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Cible")]
    [SerializeField] private Transform target;

    [Header("Position & Lissage")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 5.5f, -9f);
    [SerializeField] private float positionSmoothSpeed = 8f;
    [SerializeField] private float rotationSmoothSpeed = 10f;
    [SerializeField] private Vector3 lookAtOffset = new Vector3(0f, 1.2f, 2f);

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // Position désirée derrière et au-dessus de la voiture
        Vector3 desiredPosition = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, positionSmoothSpeed * Time.deltaTime);

        // Regarde légèrement devant la voiture
        Vector3 lookTarget = target.TransformPoint(lookAtOffset);
        Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, rotationSmoothSpeed * Time.deltaTime);
    }
}
