using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class PlaceOnPlane : MonoBehaviour
{
    public GameObject prefab;

    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();
        Debug.Log("RaycastManager found: " + (raycastManager != null));
    }

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        bool hit = raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon);

        Debug.Log("Raycast hit: " + hit);

        if (hit)
        {
            Instantiate(
                prefab,
                hits[0].pose.position,
                Quaternion.identity
            );

            enabled = false;
        }
    }
}
