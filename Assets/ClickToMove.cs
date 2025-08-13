using System;
using UnityEngine;

public class ClickToMove : MonoBehaviour
{
    public float forceAmount = 5;
    
    private Rigidbody dragObject;
    private Camera camera;

    private float selectionDistance;
    
    void Start()
    {
        camera = Camera.main != null ? Camera.main : FindFirstObjectByType<Camera>();
    }
    
    void Update()
    {
        Ray ray = camera.ScreenPointToRay(Input.mousePosition);

        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, maxDistance: 40))
            {
                selectionDistance = hit.distance;
                dragObject = hit.rigidbody;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            dragObject = null;
        }

        if (dragObject != null)
        {
            selectionDistance += Input.mouseScrollDelta.y;
        }
    }

    private void FixedUpdate()
    {
        if (dragObject)
        {
            Vector3 cameraObjectDelta = camera.ScreenToWorldPoint(
                new Vector3(
                    Input.mousePosition.x,
                    Input.mousePosition.y,
                    selectionDistance)
            );
            Vector3 objectMouseDirection = cameraObjectDelta - dragObject.transform.position;
            // objectMouseDirection = objectMouseDirection.magnitude > 1f
            //    ? objectMouseDirection.normalized
            //    : objectMouseDirection;
            dragObject.linearVelocity = objectMouseDirection * forceAmount;
        }
    }
}
