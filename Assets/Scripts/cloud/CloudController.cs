using UnityEngine;

public class CloudController : MonoBehaviour
{
    public Transform startPoint;
    public Transform endPoint;
    public float moveDuration = 10f;

    private float timer = 0f;
    private Material mat;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
        Renderer renderer = GetComponentInChildren<Renderer>();
        mat = renderer != null ? renderer.material : null;

        if (mat != null)
        {
            Color c = mat.color;
            c.a = 0f;
            mat.color = c;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float t = Mathf.Clamp01(timer / moveDuration);
        transform.position = Vector3.Lerp(startPos, endPoint.position, t);

        // Fade in Ç° 20%
        if (t < 0.2f && mat != null)
            SetAlpha(Mathf.Lerp(0f, 1f, t * 5f));

        // Fade out ºó 20%
        else if (t > 0.8f && mat != null)
            SetAlpha(Mathf.Lerp(1f, 0f, (t - 0.8f) * 5f));

        if (t >= 1f)
            Destroy(gameObject);
    }

    void SetAlpha(float alpha)
    {
        if (mat != null)
        {
            Color c = mat.color;
            c.a = alpha;
            mat.color = c;
        }
    }
}
