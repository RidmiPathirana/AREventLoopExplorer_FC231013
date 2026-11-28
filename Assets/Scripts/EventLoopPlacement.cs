
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class EventLoopPlacement : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;

    [Header("Object to Place")]
    public GameObject eventLoopPrefab;

    private GameObject placedObject;

    private static List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    void Update()
    {
        if (Input.touchCount == 0)
            return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
            return;

        if (raycastManager.Raycast(
            touch.position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (placedObject != null)
            {
                Destroy(placedObject);
            }

            placedObject = Instantiate(
                eventLoopPrefab,
                hitPose.position,
                hitPose.rotation
            );
        }
    }
}