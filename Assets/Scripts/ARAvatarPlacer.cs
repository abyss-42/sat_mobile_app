using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using AvatarSDK.MetaPerson.Loader;

public class ARAvatarPlacer : MonoBehaviour
{
    [Header("AR Foundation Components")]
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private MetaPersonLoader metaPersonLoader;

    private List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private GameObject loadedAvatar; 

    private bool isAvatarLoaded = false;

    private async void Start()
    {
        if (!string.IsNullOrEmpty(AvatarLinkHolder.avatarUrl))
        {
            Debug.Log($"[ARAvatarPlacer] Start loading avatar from: {AvatarLinkHolder.avatarUrl}");

            bool isLoaded = await metaPersonLoader.LoadModelAsync(AvatarLinkHolder.avatarUrl, progress =>
            {
                Debug.Log($"[ARAvatarPlacer] Loading... {(int)(progress * 100)}%");
            });

            if (isLoaded && metaPersonLoader.transform.childCount > 0)
            {
                loadedAvatar = metaPersonLoader.transform.GetChild(0).gameObject;
                //loadedAvatar.SetActive(false);

                loadedAvatar.SetActive(true);
                Pose hitPose = hits[0].pose;
                loadedAvatar.transform.position = hitPose.position;

                Vector3 cameraPosition = Camera.main.transform.position;
                Vector3 lookDirection = cameraPosition - hitPose.position;
                lookDirection.y = 0; 
                loadedAvatar.transform.rotation = Quaternion.LookRotation(lookDirection);
 
                loadedAvatar.transform.localScale = Vector3.one * 1f;

                isAvatarLoaded = true;
                Debug.Log("[ARAvatarPlacer] Avatar loaded successfully.");
            }
            else
            {
                Debug.LogError("[ARAvatarPlacer] Avatar failed to load.");
            }
        }
        else
        {
            Debug.LogWarning("[ARAvatarPlacer] No avatar URL provided.");
        }
    }

   
}
