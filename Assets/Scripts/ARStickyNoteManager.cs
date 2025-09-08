using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;
using System.Collections.Generic;

public class ARStickyNoteManager : MonoBehaviour
{
    [Header("Sticky Note Prefab")]
    public GameObject stickyNotePrefab;

    [Header("AR Components")]
    public ARRaycastManager raycastManager;

    private bool notePlaced = false; 
    private string reminderText;

    void Start()
    {
        reminderText = PlayerPrefs.GetString("ReminderText", "Pause and Breathe");
    }

    void Update()
    {
        if (!notePlaced)
        {
            TryPlaceStickyNote(reminderText);
        }
    }

    void TryPlaceStickyNote(string noteText)
    {
        if (notePlaced) return; 

        Debug.Log("[AR] Start!");
        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        List<ARRaycastHit> hits = new List<ARRaycastHit>();

        if (raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon))
        {
            Debug.Log("[AR] 111111");
            Pose hitPose = hits[0].pose; 

            Vector3 offset = hitPose.forward * 1.5f; 
            GameObject note = Instantiate(stickyNotePrefab, hitPose.position + offset, hitPose.rotation);

            Debug.Log("[AR] inirializing note success!");

            TextMeshProUGUI tmpText = note.GetComponentInChildren<TextMeshProUGUI>();
            if (tmpText != null)
            {
                tmpText.text = noteText;
            }

            notePlaced = true;

            Debug.Log("[AR] Test cube!");
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.transform.position = hitPose.position;
            cube.transform.localScale = new Vector3(0.1f, 0.05f, 0.01f);

        }
        else
        {
            Debug.Log("[AR] 222222");
            Debug.Log("[AR] no plane!!!!");
        }
    }
}

