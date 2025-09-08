using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using AvatarSDK.MetaPerson.Loader;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class LoadAvatarPanelManager : MonoBehaviour
{
    [Header("UI References")]
    public GameObject loadAvatarPanel;           
    public TMP_InputField codeInputField;       
    public Button confirmLoadButton;          

    [Header("Avatar Dependencies")]
    public AvatarSaveManager avatarSaveManager; 
    public MetaPersonLoader metaPersonLoader; 
    public TMP_Text progressText;         

    [SerializeField] private GameObject importControls;
    [SerializeField] private GameObject dropdowns;

    public AvatarPopup avatarPopup;

    [SerializeField] private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
    [SerializeField] private ARAnchorManager anchorManager;

    private void Start()
    {
        loadAvatarPanel.SetActive(false); 
        confirmLoadButton.onClick.AddListener(OnConfirmLoadClick);
    }

    public void OpenPanel()
    {
        codeInputField.text = "";
        loadAvatarPanel.SetActive(true);
    }

    private void OnConfirmLoadClick()
    {
        string code = codeInputField.text.Trim().ToUpper();
        string url = avatarSaveManager.GetAvatarUrlByCode(code);

        if (!string.IsNullOrEmpty(url))
        {
            LoadAvatar(url);
            loadAvatarPanel.SetActive(false);
        }
        else
        {
            progressText.text = "Code not found!";
            loadAvatarPanel.SetActive(false);
        }
    }

    private async void LoadAvatar(string url)
    {
        progressText.text = "Loading avatar...";

        bool isLoaded = await metaPersonLoader.LoadModelAsync(url, p => progressText.text = string.Format("Downloading avatar: {0}%", (int)(p * 100)));
        if (isLoaded)
        {
            progressText.text = string.Empty;
            importControls.SetActive(false);
            dropdowns.SetActive(true);

            avatarPopup.ShowPopup();

            if (metaPersonLoader.transform.childCount > 0)
            {
                GameObject avatar = metaPersonLoader.transform.GetChild(0).gameObject;

                if (avatar.GetComponent<Collider>() == null)
                {
                    BoxCollider collider = avatar.AddComponent<BoxCollider>();
                    collider.center = Vector3.zero;
                    collider.size = new Vector3(0.6f, 1.8f, 0.6f); 
                }

                StartCoroutine(WaitUntilPlaneFoundThenPlaceAvatar(metaPersonLoader.transform));

                if (avatar.GetComponent<AvatarClickHandler>() == null)
                {
                    avatar.AddComponent<AvatarClickHandler>();
                }

                //Transform cam = Camera.main.transform;
                //Vector3 spawnPos = cam.position + cam.forward * 1.5f;
                //metaPersonLoader.transform.position = spawnPos;
                //metaPersonLoader.transform.Rotate(0, 180f, 0);

                

                Debug.Log("MetaPerson positioned at: " + metaPersonLoader.transform.position);

                // Acquire the Animator component
                Animator animator = avatar.GetComponent<Animator>();
                FindObjectOfType<AnimationManager>().BindAnimationSwitcher(animator.avatar);

                FacialSwitcher facialSwitcher = FindObjectOfType<FacialSwitcher>();
                facialSwitcher.Avatar = avatar;
            }
        }
        else
        {
            confirmLoadButton.interactable = true;
            progressText.text = "Unable to load the model";
            importControls.SetActive(true);
        }


        progressText.text = "Avatar loaded!";
    }

    private IEnumerator WaitUntilPlaneFoundThenPlaceAvatar(Transform avatarTransform)
    {
        // Hide the Avatar before placement (to prevent it from appearing at (0,0,0))
        var avatarRoot = avatarTransform.gameObject;
        bool origActive = avatarRoot.activeSelf;
        avatarRoot.SetActive(false);

        Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
        float timeout = 12f, t = 0f;

        while (enabled && t < timeout)
        {
            if (raycastManager != null &&
                raycastManager.Raycast(screenCenter, raycastHits, TrackableType.PlaneWithinPolygon))
            {
                var hit = raycastHits[0];
                Pose hitPose = hit.pose;

                // Anchor binding to enhance stability
                ARAnchor anchor = null;
                var plane = hit.trackable as ARPlane;
                if (anchorManager != null && plane != null)
                {
                    try { anchor = anchorManager.AttachAnchor(plane, hitPose); } catch { }
                }

                avatarTransform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                avatarTransform.Rotate(0, 180f, 0);
                avatarTransform.localScale = Vector3.one * 0.6f;

                if (anchor) avatarTransform.SetParent(anchor.transform, true);

                // Display the avatar only after successful placement
                avatarRoot.SetActive(true);

                // disable the visualization component.
                HideAllPlaneVisuals();

                Debug.Log("Avatar placed and plane visuals hidden.");
                yield break;
            }

            yield return new WaitForSeconds(0.3f);
            t += 0.3f;
        }

        avatarRoot.SetActive(origActive);
        Debug.LogWarning("Plane not found within timeout; avatar not placed.");
    }

    private void HideAllPlaneVisuals()
    {
        // disable the visualization component.
        var planeManager = FindObjectOfType<ARPlaneManager>();
        if (!planeManager) return;

        planeManager.planePrefab = null;

        foreach (var plane in planeManager.trackables)
        {
            // Common visualization components
            var vis = plane.GetComponent<ARPlaneMeshVisualizer>();
            if (vis) vis.enabled = false;

            var mr = plane.GetComponent<MeshRenderer>();
            if (mr) mr.enabled = false;

            var lr = plane.GetComponent<LineRenderer>();
            if (lr) lr.enabled = false;

            var customOutline = plane.GetComponent("ARFeatheredPlaneMeshVisualizer");
            if (customOutline) ((Behaviour)customOutline).enabled = false;
        }
    }

    private void StopPlaneVisualizationAndDetection()
    {
        var planeManager = FindObjectOfType<ARPlaneManager>();
        if (!planeManager) return;

        HideAllPlaneVisuals();

        try { planeManager.requestedDetectionMode = UnityEngine.XR.ARSubsystems.PlaneDetectionMode.None; } catch { }

        planeManager.enabled = false;

        foreach (var plane in planeManager.trackables)
        {
            if (plane) Destroy(plane.gameObject);
        }
    }
}
