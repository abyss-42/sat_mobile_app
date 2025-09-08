using System.Collections;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using AvatarSDK.MetaPerson.Loader;
using UnityEngine.SceneManagement;
using AvatarSDK.MetaPerson.MobileIntegrationSample;

using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class TestAvatarLoaderMedtiation : MonoBehaviour
{
    [Header("Loader & UI")]
    [SerializeField] private MetaPersonLoader metaPersonLoader;
    [SerializeField] private Button testLoadButton;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private GameObject importControls;
    [SerializeField] private GameObject dropdowns;

    [SerializeField] private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
    [SerializeField] private ARAnchorManager anchorManager;     

    public Button saveButton;
    private string currentAvatarUrl;
    public AvatarSaveManager avatarSaveManager;
    public TMP_Text saveText;

    public AvatarPopup avatarPopup;

    private readonly string testModelUrl = AvatarStateManager.CurrentAvatarURL;

    public AudioSource audioSource;

    public MeditationManager meditationManager;

    public GameObject cloudPrefab1; 
    public GameObject cloudPrefab2; 
    public GameObject cloudPrefab3; 

    public GameObject chairPrefab;

    private float meditationDuration;
    public void SetMeditationDuration(float seconds)
    {
        Debug.Log("Received meditation duration: " + seconds);

        meditationDuration = seconds;
    }

    private void Start()
    {
        AvatarStateManager.Load();

        if (testLoadButton != null)
            testLoadButton.onClick.AddListener(OnTestLoadAvatar);

    }

    private async void OnTestLoadAvatar()
    {
        if (!audioSource.isPlaying)
        {
            audioSource.Play();
            Debug.Log("Meditation music started.");
        }

        Debug.LogWarningFormat("Start avatar loading from url: {0}", testModelUrl);

        testLoadButton.interactable = false;
        progressText.text = "Downloading demo Avatar...";

        bool isLoaded = await metaPersonLoader.LoadModelAsync(testModelUrl, p =>
        {
            progressText.text = $"Downloading avatar: {(int)(p * 100)}%";
        });

        currentAvatarUrl = testModelUrl;

        // Notify the AR system of this URL
        var arPlacer = FindObjectOfType<ArPlacement2>();
        if (arPlacer != null)
        {
            arPlacer.SetAvatarUrl(currentAvatarUrl);
            Debug.Log("The avatar URL has been passed to the AR placement system: " + currentAvatarUrl);
        }

        MobileUnitySampleHandler.Instance.SetCurrentAvatarUrl(testModelUrl);


        if (isLoaded)
        {
            progressText.text = string.Empty;
            importControls.SetActive(false);
            //dropdowns.SetActive(true);
            //saveButton.gameObject.SetActive(true);
            //avatarPopup.ShowPopup();

            meditationManager.OnStartMeditation();


            // Retrieve the loaded Avatar GameObject
            if (metaPersonLoader.transform.childCount > 0)
            {
                GameObject avatar = metaPersonLoader.transform.GetChild(0).gameObject;
                // avatar.SetActive(false);
                // Add Collider (only if not already added)
                if (avatar.GetComponent<Collider>() == null)
                {
                    BoxCollider collider = avatar.AddComponent<BoxCollider>();
                    collider.center = Vector3.zero;
                    collider.size = new Vector3(0.6f, 1.8f, 0.6f); 
                }

                StartCoroutine(WaitUntilPlaneFoundThenPlaceAvatar(metaPersonLoader.transform));


                // Add click-response script and synchronize duration
                if (avatar.TryGetComponent(out AvatarClickHandlerMeditation clickHandler) == false)
                    clickHandler = avatar.AddComponent<AvatarClickHandlerMeditation>();

                clickHandler.meditationDuration = meditationDuration;
                clickHandler.chairPrefab = chairPrefab;
                clickHandler.cloudPrefab2 = cloudPrefab2;
                clickHandler.cloudPrefab1 = cloudPrefab1;
                clickHandler.cloudPrefab3 = cloudPrefab3;

                Debug.Log("MetaPerson positioned at: " + metaPersonLoader.transform.position);

                // Acquire the Animator component
                Animator animator = avatar.GetComponent<Animator>();
                FindObjectOfType<AnimationManager>().BindAnimationSwitcher(animator.avatar);
                FacialSwitcher facialSwitcher = FindObjectOfType<FacialSwitcher>();
                facialSwitcher.Avatar = avatar;

                clickHandler.facialSwitcher = facialSwitcher;

            }
        }
        else
        {
            testLoadButton.interactable = true;
            progressText.text = "Unable to load the model";
            importControls.SetActive(true);
        }
    }

    public void OnSaveButtonClick()
    {
        string code = avatarSaveManager.SaveAvatarUrl(currentAvatarUrl);
        saveText.gameObject.SetActive(true);
        saveText.text = $"Avatar saved! Your code: {code}";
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
