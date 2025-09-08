using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class PlaceInFrontOfCamera : MonoBehaviour
{
    public float distanceInFront = 1.5f;

    void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            Vector3 forward = cam.transform.forward;
            Vector3 spawnPos = cam.transform.position + forward * distanceInFront;
            transform.position = spawnPos;

            transform.LookAt(cam.transform);
        }
    }
}
