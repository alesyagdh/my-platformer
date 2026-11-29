using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Range(0f, 1f)] private float parallaxFactor = 0.2f;

    private Vector3 startPosition;
    private Vector3 startCameraPosition;

    private void Awake()
    {
        startPosition = transform.position;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (cameraTransform != null)
            startCameraPosition = cameraTransform.position;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        float deltaX = (cameraTransform.position.x - startCameraPosition.x) * parallaxFactor;
        transform.position = new Vector3(startPosition.x + deltaX, startPosition.y, startPosition.z);
    }
}