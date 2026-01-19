using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class Trashcan : MonoBehaviour
{
    [SerializeField] public List<Transform> draggable = new List<Transform>();

    private Camera cam;
    private Transform currentDragged;

    private Vector3 mouseDragStartPosition;
    private Vector3 objectDragStartPosition;

    void Awake()
    {
        cam = Camera.main;
    }

    void Update()
    {
        HandleDrag();
    }

    void HandleDrag()
    {
        if (Mouse.current == null) return;

        Vector3 mouseWorldPos = cam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        mouseWorldPos.z = 0f;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);

            if (hit.collider != null && draggable.Contains(hit.collider.transform))
            {
                currentDragged = hit.collider.transform;
                mouseDragStartPosition = mouseWorldPos;
                objectDragStartPosition = currentDragged.position;
            }
        }

        if (Mouse.current.leftButton.isPressed && currentDragged != null)
        {
            Vector3 offset = mouseWorldPos - mouseDragStartPosition;
            currentDragged.position = objectDragStartPosition + offset;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            currentDragged = null;
        }
    }
}
