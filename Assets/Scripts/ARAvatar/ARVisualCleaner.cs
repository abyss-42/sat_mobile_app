using UnityEngine;
using UnityEngine.XR.ARFoundation;
using System.Linq;

public class ARVisualCleaner : MonoBehaviour
{
    public ARPlaneManager planeManager;

    void Start()
    {
        if (planeManager)
        {
            foreach (var plane in planeManager.trackables)
            {
                var mr = plane.GetComponent<MeshRenderer>();
                if (mr) mr.enabled = false;

                var mf = plane.GetComponent<MeshFilter>();
                if (mf) mf.mesh = null;

                var vis = plane.GetComponent<ARPlaneMeshVisualizer>();
                if (vis) vis.enabled = false;
            }
        }

        foreach (var lr in FindObjectsOfType<LineRenderer>())
        {
            Destroy(lr.gameObject);
        }
    }
}

