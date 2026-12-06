using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class CameraMovement : MonoBehaviour
{
    [SerializeField] private GameObject targetForCamera;
    [SerializeField] private CinemachineCamera cinemachineCam;
    [SerializeField] private float dragSpeed = 5f;
    [SerializeField] private float zoomSpeed = 1f;
    [SerializeField] private float minZoom = 1f;
    [SerializeField] private float maxZoom = 5f;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;

        if (cinemachineCam == null)
        {
            cinemachineCam = FindAnyObjectByType<CinemachineCamera>();
        }
    }

    private void Update()
    {
        HandleDrag();
        HandleZoom();
    }

    private void HandleDrag()
    {
        if (Mouse.current.middleButton.isPressed)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            Vector3 move = new Vector3(-mouseDelta.x * dragSpeed * Time.deltaTime, -mouseDelta.y * dragSpeed * Time.deltaTime, 0);
            targetForCamera.transform.Translate(move, Space.World);
        }
    }

    private void HandleZoom()
    {
        float scroll = Mouse.current.scroll.y.ReadValue();

        if (Mathf.Abs(scroll) > 0.01f)
        {
            var currentLens = cinemachineCam.Lens;

            float newSize = currentLens.OrthographicSize - (scroll * 0.05f * zoomSpeed);

            currentLens.OrthographicSize = Mathf.Clamp(newSize, minZoom, maxZoom);
            cinemachineCam.Lens = currentLens;
        }
    }
}