/* Copyright (C) Itseez3D, Inc. - All Rights Reserved
* You may not use this file except in compliance with an authorized license
* Unauthorized copying of this file, via any medium is strictly prohibited
* Proprietary and confidential
* UNLESS REQUIRED BY APPLICABLE LAW OR AGREED BY ITSEEZ3D, INC. IN WRITING, SOFTWARE DISTRIBUTED UNDER THE LICENSE IS DISTRIBUTED ON AN "AS IS" BASIS, WITHOUT WARRANTIES OR
* CONDITIONS OF ANY KIND, EITHER EXPRESS OR IMPLIED
* See the License for the specific language governing permissions and limitations under the License.
* Written by Itseez3D, Inc. <support@avatarsdk.com>, October 2023
*/

using AvatarSDK.MetaPerson.Loader;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

namespace AvatarSDK.MetaPerson.MobileIntegrationSample
{
	public class MobileUnitySampleHandler : MonoBehaviour
	{
        public static MobileUnitySampleHandler Instance { get; private set; }
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this.gameObject); // 避免多个实例
                return;
            }
            Instance = this;
        }

        public AccountCredentials credentials;

		public MetaPersonLoader metaPersonLoader;

		public GameObject uniWebViewGameObject;

		public GameObject importControls;

		public Button getAvatarButton;

		public TMP_Text progressText;

        [SerializeField] public GameObject dropdowns;

        public Button saveButton; // 保存按钮
        private string currentAvatarUrl;
        public AvatarSaveManager avatarSaveManager;
        public TMP_Text saveText;

        public AvatarPopup avatarPopup;

        [SerializeField] private ARRaycastManager raycastManager;
        private static List<ARRaycastHit> raycastHits = new List<ARRaycastHit>();
        [SerializeField] private ARAnchorManager anchorManager;     // 把 XR Origin (XR Rig) 上的 ARAnchorManager 拖到这里


        private void Start()
		{
			if (credentials.IsEmpty())
			{
				progressText.text = "Account credentials are not provided!";
				getAvatarButton.interactable = false;
			}
		}

        public void SetCurrentAvatarUrl(string url)
        {
            currentAvatarUrl = url;
            Debug.Log($"Avatar URL set externally: {url}");
        }

        public void OnGetAvatarButtonClick()
		{
			UniWebView uniWebView = uniWebViewGameObject.GetComponent<UniWebView>();
			if (uniWebView == null)
			{
				uniWebView = uniWebViewGameObject.AddComponent<UniWebView>();
				uniWebView.EmbeddedToolbar.Hide();
				uniWebView.Frame = new Rect(0, 0, Screen.width, Screen.height);
			}

			uniWebView.OnPageFinished += OnPageFinished;
			uniWebView.OnMessageReceived += OnMessageReceived;
			uniWebView.Load("https://mobile.metaperson.avatarsdk.com/generator");
			uniWebView.Show();
		}

		private void OnPageFinished(UniWebView webView, int statusCode, string url)
		{
			string javaScriptCode = @"
					{
						function sendConfigurationParams() {
							console.log('sendConfigurationParams - called');

							const CLIENT_ID = '" + credentials.clientId + @"';
							const CLIENT_SECRET = '" + credentials.clientSecret + @"';

							let authenticationMessage = {
								'eventName': 'authenticate',
								'clientId': CLIENT_ID,
								'clientSecret': CLIENT_SECRET
							};
							window.postMessage(authenticationMessage, '*');

							let exportParametersMessage = {
								'eventName': 'set_export_parameters',
								'format': 'glb',
								'lod': 2,
								'textureProfile': '1K.jpg'
							};
							window.postMessage(exportParametersMessage, '*');

							let uiParametersMessage = {
								'eventName': 'set_ui_parameters',
								'isExportButtonVisible' : true,
								'isLoginButtonVisible': true
							};
							window.postMessage(uiParametersMessage, '*');
						}

						function onWindowMessage(evt) {
							if (evt.type === 'message') {
								if (evt.data?.source === 'metaperson_creator') {
									let data = evt.data;
									let evtName = data?.eventName;
									if (evtName === 'unity_loaded' ||
										evtName === 'mobile_loaded') {
										console.log('got mobile_loaded event');
										sendConfigurationParams();
									} else if (evtName === 'model_exported') {
										console.log('got model_exported event');
										const params = new URLSearchParams();
										params.append('url', data.url);
										params.append('gender', data.gender);
										params.append('avatarCode', data.avatarCode);
										window.location.href = 'uniwebview://model_exported?' + params.toString();
									}
								}
							}
						}
						window.addEventListener('message', onWindowMessage);

						sendConfigurationParams();
					}
				";

			webView.AddJavaScript(javaScriptCode, payload => Debug.LogWarningFormat("JS exection result: {0}", payload.resultCode));
		}

        //private async void OnMessageReceived(UniWebView webView, UniWebViewMessage message)
        //{
        //          Debug.Log($"[Load] id={GetInstanceID()} url={currentAvatarUrl}");
        //          if (message.Path == "model_exported")
        //	{
        //		Debug.LogWarningFormat("Start avatar loading from url: {0}", message.Args["url"]);
        //              currentAvatarUrl = message.Args["url"];
        //              Debug.LogWarningFormat("url save: {0}", currentAvatarUrl);

        //              webView.Hide();
        //		getAvatarButton.interactable = false;

        //		bool isLoaded = await metaPersonLoader.LoadModelAsync(message.Args["url"], p => progressText.text = string.Format("Downloading avatar: {0}%", (int)(p * 100)));
        //              if (isLoaded)
        //		{
        //			progressText.text = string.Empty;
        //			importControls.SetActive(false);
        //                  dropdowns.SetActive(true);
        //                  saveButton.gameObject.SetActive(true);

        //                  Debug.LogWarningFormat("url save222222: {0}", currentAvatarUrl);

        //                  if (metaPersonLoader.transform.childCount > 0)
        //                  {
        //                      GameObject avatar = metaPersonLoader.transform.GetChild(0).gameObject;

        //                      // 获取 Animator 组件
        //                      Animator animator = avatar.GetComponent<Animator>();

        //                      // 找到场景中的 AnimationManager，并绑定 Avatar 的骨骼
        //                      FindObjectOfType<AnimationManager>().BindAnimationSwitcher(animator.avatar);
        //                  }
        //              }
        //		else
        //		{
        //			getAvatarButton.interactable = true;
        //			progressText.text = "Unable to load the model";
        //			importControls.SetActive(true);                   
        //              }

        //	}
        //}


        private async void OnMessageReceived(UniWebView webView, UniWebViewMessage message)
        {
            Debug.Log($"[Load] id={GetInstanceID()} url={currentAvatarUrl}");
            if (message.Path == "model_exported")
            {
                Debug.LogWarningFormat("Start avatar loading from url: {0}", message.Args["url"]);
                currentAvatarUrl = message.Args["url"];
                Debug.LogWarningFormat("url save: {0}", currentAvatarUrl);

                // 通知 AR 系统这个 URL（不管是不是 AR 场景）
                var arPlacer = FindObjectOfType<ArPlacement2>();
                if (arPlacer != null)
                {
                    arPlacer.SetAvatarUrl(currentAvatarUrl);
                    Debug.Log("Already put avatar url into AR placement: " + currentAvatarUrl);
                }

                webView.Hide();
                getAvatarButton.interactable = false;

                // 非 AR 模式下，直接加载到场景中
                bool isLoaded = await metaPersonLoader.LoadModelAsync(
                    message.Args["url"],
                    p => progressText.text = string.Format("Downloading avatar: {0}%", (int)(p * 100))
                );

                if (isLoaded)
                {
                    progressText.text = string.Empty;
                    importControls.SetActive(false);
                    dropdowns.SetActive(true);
                    saveButton.gameObject.SetActive(true);

                    avatarPopup.ShowPopup();

                    Debug.LogWarningFormat("url save222222: {0}", currentAvatarUrl);

                    if (metaPersonLoader.transform.childCount > 0)
                    {
                        GameObject avatar = metaPersonLoader.transform.GetChild(0).gameObject;

                        // 添加 Collider（仅在未添加的情况下）
                        if (avatar.GetComponent<Collider>() == null)
                        {
                            BoxCollider collider = avatar.AddComponent<BoxCollider>();
                            collider.center = Vector3.zero;
                            collider.size = new Vector3(0.6f, 1.8f, 0.6f); // 你可以根据实际人物大小调整
                        }

                        StartCoroutine(WaitUntilPlaneFoundThenPlaceAvatar(metaPersonLoader.transform));

                        // 添加点击响应脚本
                        if (avatar.GetComponent<AvatarClickHandler>() == null)
                        {
                            avatar.AddComponent<AvatarClickHandler>();
                        }

                        //// 直接设置 Loader 自身的位置
                        //Transform cam = Camera.main.transform;
                        //Vector3 spawnPos = cam.position + cam.forward * 1.5f;
                        //metaPersonLoader.transform.position = spawnPos;
                        ////metaPersonLoader.transform.rotation = Quaternion.LookRotation(metaPersonLoader.transform.position - cam.position);
                        //metaPersonLoader.transform.Rotate(0, 180f, 0);

                        //metaPersonLoader.transform.localScale = Vector3.one * 0.6f;

                        Debug.Log("MetaPerson positioned at: " + metaPersonLoader.transform.position);

                        // 获取 Animator 组件
                        Animator animator = avatar.GetComponent<Animator>();

                        // 找到场景中的 AnimationManager，并绑定 Avatar 的骨骼
                        FindObjectOfType<AnimationManager>().BindAnimationSwitcher(animator.avatar);

                        // 假设 avatar 是你刚加载的 Avatar GameObject
                        FacialSwitcher facialSwitcher = FindObjectOfType<FacialSwitcher>();
                        facialSwitcher.Avatar = avatar;
                    }
                }
            }
        }

        public void OnSaveButtonClick()
        {
            Debug.Log($"[Save] {gameObject.name} id={GetInstanceID()} url={currentAvatarUrl}");

            if (string.IsNullOrEmpty(currentAvatarUrl))
            {
                saveText.text = "No avatar URL to save.";
                Debug.LogWarning("Tried to save but currentAvatarUrl is null.");
                return;
            }

            string code = avatarSaveManager.SaveAvatarUrl(currentAvatarUrl);
            saveText.gameObject.SetActive(true);
            saveText.text = $"Avatar saved! Your code: {code}";
        }

        private IEnumerator WaitUntilPlaneFoundThenPlaceAvatar(Transform avatarTransform)
        {
            // 1) 在放置前隐藏 Avatar（避免出现在(0,0,0)）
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

                    // 2) 尽量绑 Anchor，提升稳定性
                    ARAnchor anchor = null;
                    var plane = hit.trackable as ARPlane;
                    if (anchorManager != null && plane != null)
                    {
                        try { anchor = anchorManager.AttachAnchor(plane, hitPose); } catch { }
                    }

                    // 3) 真实放置
                    avatarTransform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                    avatarTransform.Rotate(0, 180f, 0);
                    avatarTransform.localScale = Vector3.one * 0.6f;

                    if (anchor) avatarTransform.SetParent(anchor.transform, true);

                    // 4) 放置成功后再显示 Avatar
                    avatarRoot.SetActive(true);

                    // 5) 关闭平面“可视化”（保留或关闭检测可按需选择）
                    HideAllPlaneVisuals();                 // 只隐藏可视化
                                                           //StopPlaneVisualizationAndDetection(); // 若想放置后连检测都停掉，用这行替换上一行

                    Debug.Log("Avatar placed and plane visuals hidden.");
                    yield break;
                }

                yield return new WaitForSeconds(0.3f);
                t += 0.3f;
            }

            // 超时兜底：恢复原可见性状态（可选）
            avatarRoot.SetActive(origActive);
            Debug.LogWarning("Plane not found within timeout; avatar not placed.");
        }

        private void HideAllPlaneVisuals()
        {
            // 不改动检测，只把可视化组件关掉
            var planeManager = FindObjectOfType<ARPlaneManager>();
            if (!planeManager) return;

            // 确保后续也不再生成“带可视化的 Prefab”
            planeManager.planePrefab = null;

            foreach (var plane in planeManager.trackables)
            {
                // 常见的可视化组件
                var vis = plane.GetComponent<ARPlaneMeshVisualizer>();
                if (vis) vis.enabled = false;

                var mr = plane.GetComponent<MeshRenderer>();
                if (mr) mr.enabled = false;

                var lr = plane.GetComponent<LineRenderer>();
                if (lr) lr.enabled = false;

                // 一些项目会自定义“PlaneOutline/FeatheredPlaneMeshVisualizer”之类的脚本
                var customOutline = plane.GetComponent("ARFeatheredPlaneMeshVisualizer");
                if (customOutline) ((Behaviour)customOutline).enabled = false;
            }
        }

        private void StopPlaneVisualizationAndDetection()
        {
            // 放置后直接关掉检测（最干净）
            var planeManager = FindObjectOfType<ARPlaneManager>();
            if (!planeManager) return;

            // 关可视化
            HideAllPlaneVisuals();

            // 停止后续检测（AF 5+）
            try { planeManager.requestedDetectionMode = UnityEngine.XR.ARSubsystems.PlaneDetectionMode.None; } catch { }

            // 直接禁用组件也行
            planeManager.enabled = false;

            // 可选：删除已有 plane 实例
            foreach (var plane in planeManager.trackables)
            {
                if (plane) Destroy(plane.gameObject);
            }
        }




    }
}
