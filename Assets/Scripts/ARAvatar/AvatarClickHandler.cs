using UnityEngine;

using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class AvatarClickHandler : MonoBehaviour
{
    private AnimationManager animationManager;
    private bool isMeditating = false;

    public float meditationDuration = 30f;

    public GameObject chairPrefab;           
    public float chairOffsetBackward = 0.15f; 
    public float chairSeatHeight = 0.5f;    

    private GameObject chairInstance;

    public float seatYOffset = -0.1f;

    public GameObject cloudPrefab1;
    public GameObject cloudPrefab2;
    public float cloudFadeDuration = 3f;

    private List<CloudBehaviour> clouds = new();


    void Start()
    {
        animationManager = FindObjectOfType<AnimationManager>();
    }

    void OnMouseDown()
    {
        Debug.Log("Avatar clicked!");

        if (animationManager != null)
        {
            animationManager.Happy();
        }
    }
}
