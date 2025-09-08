using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlacementStabilizer : MonoBehaviour
{
    public ARRaycastManager raycaster;
    public ARAnchorManager anchorManager;

    [Header("Stabilize")]
    [Range(0.05f, 2f)] public float stabilizeSeconds = 0.7f;

    [Header("Kalman (position only)")]
    public float kalmanQ = 0.01f;
    public float kalmanR = 0.10f;
    [Range(0f, 1f)] public float rotAlpha = 0.2f;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    class KF1D
    {
        float q, r, x, p = 1f, k;
        bool init;
        public KF1D(float q, float r) { this.q = q; this.r = r; }
        public float Update(float m)
        {
            if (!init) { x = m; init = true; return x; }
            p = p + q;              // predict cov
            k = p / (p + r);        // gain
            x = x + k * (m - x);    // update state
            p = (1 - k) * p;        // update cov
            return x;
        }
        public void Reset() { init = false; p = 1f; }
    }
    KF1D kx, ky, kz;
    Quaternion rotSmooth;
    bool rotInit;

    void Awake()
    {
        if (!raycaster) raycaster = FindObjectOfType<ARRaycastManager>();
        if (!anchorManager) anchorManager = FindObjectOfType<ARAnchorManager>();
    }

    public void BeginStabilize(Transform target, Pose initialPose)
    {
        StopAllCoroutines();
        kx = new KF1D(kalmanQ, kalmanR);
        ky = new KF1D(kalmanQ, kalmanR);
        kz = new KF1D(kalmanQ, kalmanR);
        rotInit = false;
        StartCoroutine(StabilizeRoutine(target, initialPose));
    }

    IEnumerator StabilizeRoutine(Transform target, Pose pose)
    {
        target.SetPositionAndRotation(pose.position, pose.rotation);

        float t = 0f;
        var center = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);

        while (t < stabilizeSeconds)
        {
            if (raycaster && raycaster.Raycast(center, hits, TrackableType.PlaneWithinPolygon))
            {
                var hp = hits[0].pose;
                Vector3 raw = hp.position;
                Vector3 filt = new Vector3(
                    kx.Update(raw.x),
                    ky.Update(raw.y),
                    kz.Update(raw.z)
                );

                if (!rotInit) { rotSmooth = hp.rotation; rotInit = true; }
                rotSmooth = Quaternion.Slerp(rotSmooth, hp.rotation, rotAlpha);

                target.SetPositionAndRotation(filt, rotSmooth);
            }

            t += Time.deltaTime;
            yield return null;
        }

        if (anchorManager && anchorManager.subsystem != null && anchorManager.subsystem.running)
        {
            if (!target.GetComponent<ARAnchor>())
                target.gameObject.AddComponent<ARAnchor>();
        }
        else
        {
            Debug.LogWarning("Anchor subsystem not running (Editor 或未初始化)，跳过锚定。");
        }
    }
}


