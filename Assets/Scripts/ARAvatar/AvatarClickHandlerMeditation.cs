using UnityEngine;

using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class AvatarClickHandlerMeditation : MonoBehaviour
{
    private AnimationManager animationManager;
    private bool isMeditating = false;

    public float meditationDuration = 30f;

    public GameObject chairPrefab;           
    public float chairOffsetBackward = 0.2f;  
    public float chairSeatHeight = 0.5f;   
    private GameObject chairInstance;

    public float seatYOffset = -0.1f;

    public GameObject cloudPrefab1;
    public GameObject cloudPrefab2;
    public GameObject cloudPrefab3;
    public float cloudFadeDuration = 3f;

    private List<CloudBehaviour> clouds = new();

    public FacialSwitcher facialSwitcher;


    void Start()
    {
        animationManager = FindObjectOfType<AnimationManager>();
    }


    void OnMouseDown()
    {
        Debug.Log("Avatar clicked!");

        if (animationManager != null)
        {
            StartCoroutine(MeditationSequence());
        }
    }

    private IEnumerator MeditationSequence()
    {
        //isMeditating = true;

        //Vector3 cloudPos1 = transform.position;
        //GameObject cloud1 = Instantiate(cloudPrefab1, cloudPos1, Quaternion.LookRotation(-Camera.main.transform.forward));
        //cloud1.transform.localScale = Vector3.one * 5f;

        //var cb1 = cloud1.GetComponent<CloudBehaviour>();

        //Vector3 from1 = transform.position + new Vector3(-0.7f, 1.3f, -0.5f);
        //cb1.StartCloudRoutine(from1, transform);
        ////cb1.StartCloudRoutine(transform, enterFromLeft: true);
        //clouds.Add(cb1);


        //Vector3 cloudPos2 = transform.position;
        //GameObject cloud2 = Instantiate(cloudPrefab2, cloudPos2, Quaternion.LookRotation(-Camera.main.transform.forward));
        //cloud2.transform.localScale = Vector3.one * 5f;

        //var cb2 = cloud2.GetComponent<CloudBehaviour>();

        //Vector3 from2 = transform.position + new Vector3(0.6f, 1.2f, 0.6f);
        //cb2.StartCloudRoutine(from2, transform);
        ////cb2.StartCloudRoutine(transform, enterFromLeft: true);
        //clouds.Add(cb2);


        //Vector3 cloudPos3 = transform.position;
        //GameObject cloud3 = Instantiate(cloudPrefab3, cloudPos3, Quaternion.LookRotation(-Camera.main.transform.forward));
        //cloud3.transform.localScale = Vector3.one * 5f;

        //var cb3 = cloud3.GetComponent<CloudBehaviour>();

        //Vector3 from3 = transform.position + new Vector3(0.2f, 1.2f, -0.8f);
        //cb3.StartCloudRoutine(from3, transform);
        ////cb3.StartCloudRoutine(transform, enterFromLeft: true);
        //clouds.Add(cb3);

        isMeditating = true;

        // 1
        Vector3 from1 = transform.position + new Vector3(1.7f, 1.3f, -0.5f);
        //Vector3 from1 = transform.position;
        GameObject cloud1 = Instantiate(cloudPrefab1, from1, Quaternion.LookRotation(-Camera.main.transform.forward));
        cloud1.transform.localScale = Vector3.one * 5f;
        var cb1 = cloud1.GetComponent<CloudBehaviour>();
        cb1.StartCloudRoutine(from1, transform);
        clouds.Add(cb1);

        // 2
        Vector3 from2 = transform.position + new Vector3(1.6f, 1.2f, 0.6f);
        //Vector3 from2 = transform.position;
        GameObject cloud2 = Instantiate(cloudPrefab2, from2, Quaternion.LookRotation(-Camera.main.transform.forward));
        cloud2.transform.localScale = Vector3.one * 5f;
        var cb2 = cloud2.GetComponent<CloudBehaviour>();
        cb2.StartCloudRoutine(from2, transform);
        clouds.Add(cb2);

        // 3
        Vector3 from3 = transform.position + new Vector3(1.5f, 1.2f, -0.8f);
        //Vector3 from3 = transform.position;
        GameObject cloud3 = Instantiate(cloudPrefab3, from3, Quaternion.LookRotation(-Camera.main.transform.forward));
        cloud3.transform.localScale = Vector3.one * 5f;
        var cb3 = cloud3.GetComponent<CloudBehaviour>();
        cb3.StartCloudRoutine(from3, transform);
        clouds.Add(cb3);



        Vector3 seatPos = transform.position
                        - transform.forward * chairOffsetBackward;
        seatPos.y = transform.position.y + seatYOffset; 

        // activate chair
        if (chairInstance == null)
            chairInstance = Instantiate(chairPrefab, seatPos, Quaternion.identity);
        else
            chairInstance.SetActive(true);

        chairInstance.transform.localScale = Vector3.one * 0.6f;

        chairInstance.transform.Rotate(0f, 180f, 0f, Space.Self);

        // stand to sit
        animationManager.Stand_to_sit();
        facialSwitcher.SetMeditate();
        yield return new WaitForSeconds(2.2f); 
        MeditationManager meditationManager = FindObjectOfType<MeditationManager>();
        meditationManager.StartmeditationProcess(meditationDuration);

        // meditate
        animationManager.Sitting_Idle(); 
        yield return new WaitForSeconds(meditationDuration);
        Debug.Log("Meditation ended");
        facialSwitcher.SetIdle();

        // sit to stand
        animationManager.Sit_to_stand();
        yield return new WaitForSeconds(2.3f);
        animationManager.SetIdle();

        chairInstance.SetActive(false);

        foreach (var c in clouds)
        {
            c.BeginFade();
            //c.BeginExit();
            Debug.Log("fade------");
        }

        isMeditating = false;
    }
}
