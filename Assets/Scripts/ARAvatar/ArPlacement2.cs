using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.AR;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ArPlacement2 : MonoBehaviour
{
    public GameObject avatarPrefab; 
    public string avatarUrl = ""; 
    private ARPlacementInteractable arPlacementInteractable;

    private void Awake()
    {
        arPlacementInteractable = GetComponent<ARPlacementInteractable>();
        if (arPlacementInteractable == null)
        {
            Debug.LogError("ARPlacementInteractable component missing!");
        }
    }

    private void OnEnable()
    {
        arPlacementInteractable.objectPlaced.AddListener(OnAvatarPlaced);
    }

    private void OnDisable()
    {
        arPlacementInteractable.objectPlaced.RemoveListener(OnAvatarPlaced);
    }

    private void OnAvatarPlaced(ARObjectPlacementEventArgs args)
    {
        if (string.IsNullOrEmpty(avatarUrl))
        {
            Debug.LogWarning("Avatar URL is empty!");
            return;
        }

        GameObject avatarInstance = Instantiate(avatarPrefab, args.placementObject.transform.position, args.placementObject.transform.rotation);

        var loader = avatarInstance.GetComponentInChildren<AvatarSDK.MetaPerson.Loader.MetaPersonLoader>();
        if (loader != null)
        {
            loader.LoadModel(avatarUrl);
            Debug.Log("Loading avatar at position: " + args.placementObject.transform.position);
        }
        else
        {
            Debug.LogError("MetaPersonLoader not found on avatarPrefab!");
        }
    }

    public void SetAvatarUrl(string url)
    {
        avatarUrl = url;
    }
}

