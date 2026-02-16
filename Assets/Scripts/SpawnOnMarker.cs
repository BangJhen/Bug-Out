using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class SpawnOnMarker : MonoBehaviour
{
    public GameObject characterPrefab;

    private ARTrackedImageManager imageManager;
    private Dictionary<TrackableId, GameObject> spawnedObjects = new();

    void Awake()
    {
        imageManager = GetComponent<ARTrackedImageManager>();
    }

    void OnEnable()
    {
        imageManager.trackedImagesChanged += OnTrackablesChanged;
    }

    void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnTrackablesChanged;
    }

    void OnTrackablesChanged(ARTrackedImagesChangedEventArgs args)
    {
        // Marker baru
        foreach (var trackedImage in args.added)
        {
            Debug.Log("Marker detected: " + trackedImage.referenceImage.name);
            
            if (characterPrefab == null)
            {
                Debug.LogError("Character Prefab is NULL! Please assign a prefab in Inspector.");
                return;
            }

            GameObject obj = Instantiate(characterPrefab);
            obj.transform.SetParent(trackedImage.transform, false);
            obj.transform.localPosition = new Vector3(0, 0.05f, 0);
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one * 1.0f;
            
            spawnedObjects.Add(trackedImage.trackableId, obj);

            Debug.Log("3D Model spawned! Scale: " + obj.transform.localScale + 
                      " | Position: " + obj.transform.localPosition +
                      " | Active: " + obj.activeSelf);
        }

        // Marker update - tidak perlu update manual karena sudah menjadi child
        foreach (var trackedImage in args.updated)
        {
            if (spawnedObjects.TryGetValue(trackedImage.trackableId, out GameObject obj))
            {
                obj.SetActive(trackedImage.trackingState == TrackingState.Tracking);
            }
        }

        // Marker hilang
        foreach (var trackedImage in args.removed)
        {
            if (spawnedObjects.TryGetValue(trackedImage.trackableId, out GameObject obj))
            {
                Destroy(obj);
                spawnedObjects.Remove(trackedImage.trackableId);
            }
        }
    }
}
