using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class SelectAndMoveObject : MonoBehaviour
{
    private ARRaycastManager raycastManager;
    private Camera arCamera;

    private GameObject selectedObject;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        arCamera = Camera.main;
    }

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            TrySelectObject(touch.position);
        }
        else if (touch.phase == TouchPhase.Moved && selectedObject != null)
        {
            MoveSelectedObject(touch.position);
        }
        else if (touch.phase == TouchPhase.Ended)
        {
            selectedObject = null;
        }
    }

    void TrySelectObject(Vector2 touchPosition)
    {
        Ray ray = arCamera.ScreenPointToRay(touchPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            selectedObject = hit.collider.gameObject;
            Debug.Log("Object selected: " + selectedObject.name);
        }
    }

    void MoveSelectedObject(Vector2 touchPosition)
    {
        if (raycastManager.Raycast(
            touchPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            selectedObject.transform.position =
                hits[0].pose.position + Vector3.up * 0.05f;
        }
    }
}
