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

public class TestAvatarLoader : MonoBehaviour
{
    [Header("Loader & UI")]
    [SerializeField] private MetaPersonLoader metaPersonLoader;
    [SerializeField] private Button testLoadButton;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private GameObject importControls;
    [SerializeField] private GameObject dropdowns;

    public Button saveButton; // 保存按钮
    private string currentAvatarUrl;
    public AvatarSaveManager avatarSaveManager;
    public TMP_Text saveText;

    public AvatarPopup avatarPopup;

    //private readonly string testModelUrl = "https://metaperson.avatarsdk.com/avatars/c458d7cf-0a98-4dbb-9519-74c367ff2fcd/model.glb";
    private readonly string testModelUrl = "https://metaperson.avatarsdk.com/avatars/c458d7cf-0a98-4dbb-9519-74c367ff2fcd/model.glb";

    [SerializeField] private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
    [SerializeField] private ARAnchorManager anchorManager;    
    private void Start()
    {
        if (testLoadButton != null)
            testLoadButton.onClick.AddListener(OnTestLoadAvatar);
        //OnTestLoadAvatar();
    }

    private async void OnTestLoadAvatar()
    {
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
            Debug.Log("The avatar URL has been passed to the AR placement system:" + currentAvatarUrl);
        }

        MobileUnitySampleHandler.Instance.SetCurrentAvatarUrl(testModelUrl);


        if (isLoaded)
        {
            progressText.text = string.Empty;
            importControls.SetActive(false);
            dropdowns.SetActive(true);
            saveButton.gameObject.SetActive(true);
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

    //private IEnumerator WaitUntilPlaneFoundThenPlaceAvatar(Transform avatarTransform)
    //{
    //    // 1) 在放置前隐藏 Avatar（避免出现在(0,0,0)）
    //    var avatarRoot = avatarTransform.gameObject;
    //    bool origActive = avatarRoot.activeSelf;
    //    avatarRoot.SetActive(false);

    //    Vector2 screenCenter = new Vector2(Screen.width / 2f, Screen.height / 2f);
    //    float timeout = 12f, t = 0f;

    //    while (enabled && t < timeout)
    //    {
    //        if (raycastManager != null &&
    //            raycastManager.Raycast(screenCenter, raycastHits, TrackableType.PlaneWithinPolygon))
    //        {
    //            var hit = raycastHits[0];
    //            Pose hitPose = hit.pose;

    //            // 2) 尽量绑 Anchor，提升稳定性
    //            ARAnchor anchor = null;
    //            var plane = hit.trackable as ARPlane;
    //            if (anchorManager != null && plane != null)
    //            {
    //                try { anchor = anchorManager.AttachAnchor(plane, hitPose); } catch { }
    //            }

    //            // 3) 真实放置
    //            avatarTransform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
    //            avatarTransform.Rotate(0, 180f, 0);
    //            avatarTransform.localScale = Vector3.one * 0.6f;

    //            if (anchor) avatarTransform.SetParent(anchor.transform, true);

    //            // 4) 放置成功后再显示 Avatar
    //            avatarRoot.SetActive(true);

    //            // 5) 关闭平面“可视化”（保留或关闭检测可按需选择）
    //            HideAllPlaneVisuals();                 // 只隐藏可视化
    //                                                   //StopPlaneVisualizationAndDetection(); // 若想放置后连检测都停掉，用这行替换上一行

    //            Debug.Log("Avatar placed and plane visuals hidden.");
    //            yield break;
    //        }

    //        yield return new WaitForSeconds(0.3f);
    //        t += 0.3f;
    //    }

    //    // 超时兜底：恢复原可见性状态（可选）
    //    avatarRoot.SetActive(origActive);
    //    Debug.LogWarning("Plane not found within timeout; avatar not placed.");
    //}

    //private void HideAllPlaneVisuals()
    //{
    //    // 不改动检测，只把可视化组件关掉
    //    var planeManager = FindObjectOfType<ARPlaneManager>();
    //    if (!planeManager) return;

    //    // 确保后续也不再生成“带可视化的 Prefab”
    //    planeManager.planePrefab = null;

    //    foreach (var plane in planeManager.trackables)
    //    {
    //        // 常见的可视化组件
    //        var vis = plane.GetComponent<ARPlaneMeshVisualizer>();
    //        if (vis) vis.enabled = false;

    //        var mr = plane.GetComponent<MeshRenderer>();
    //        if (mr) mr.enabled = false;

    //        var lr = plane.GetComponent<LineRenderer>();
    //        if (lr) lr.enabled = false;

    //        // 一些项目会自定义“PlaneOutline/FeatheredPlaneMeshVisualizer”之类的脚本
    //        var customOutline = plane.GetComponent("ARFeatheredPlaneMeshVisualizer");
    //        if (customOutline) ((Behaviour)customOutline).enabled = false;
    //    }
    //}

    //private void StopPlaneVisualizationAndDetection()
    //{
    //    // 放置后直接关掉检测（最干净）
    //    var planeManager = FindObjectOfType<ARPlaneManager>();
    //    if (!planeManager) return;

    //    // 关可视化
    //    HideAllPlaneVisuals();

    //    // 停止后续检测（AF 5+）
    //    try { planeManager.requestedDetectionMode = UnityEngine.XR.ARSubsystems.PlaneDetectionMode.None; } catch { }

    //    // 直接禁用组件也行
    //    planeManager.enabled = false;

    //    // 可选：删除已有 plane 实例
    //    foreach (var plane in planeManager.trackables)
    //    {
    //        if (plane) Destroy(plane.gameObject);
    //    }
    //}

}
