//////////using UnityEngine;
//////////using UnityEngine.UIElements.Experimental;

//////////public class CloudBehaviour : MonoBehaviour
//////////{
//////////    [Header("Cloud Stages")]
//////////    public float gatherDuration = 2f;
//////////    public float fadeDuration = 2f;

//////////    [Header("Hover Settings")]
//////////    public Vector3 gatherTargetOffset = new Vector3(0, 0.4f, 0);
//////////    public float floatAmount = 0.2f;
//////////    public float floatSpeed = 0.5f;

//////////    // Hover 漂浮参数
//////////    [Header("Hover Drift")]
//////////    public float hoverHorizontalRadius = 0.15f;
//////////    public float hoverHorizontalSpeed = 0.3f;

//////////    private Vector3 hoverAnchor;
//////////    private float hoverPhase;

//////////    private enum CloudState { Idle, Gathering, Hovering, Fading }
//////////    //private CloudState currentState = CloudState.Gathering;
//////////    private CloudState currentState = CloudState.Idle;

//////////    private Vector3[] gatherControlPoints; // p0, p1, p2, p3 for Catmull-Rom
//////////    private float timer = 0f;

//////////    private Material cloudMaterial;
//////////    private Color initialColor;
//////////    private float fadeTimer = 0f;
//////////    private Transform centerPoint;

//////////    [Header("Breathing Guide")]
//////////    public float breathsPerMinute = 6f;
//////////    [Range(0f, 1f)] public float radiusAmplitude = 0.5f;
//////////    [Range(0f, 1f)] public float scaleAmplitude = 0.15f;

//////////    private Vector3 baseScale;



//////////    void Start()
//////////    {
//////////        Renderer renderer = GetComponentInChildren<Renderer>();
//////////        if (renderer != null)
//////////        {
//////////            cloudMaterial = renderer.material;
//////////            initialColor = cloudMaterial.color;
//////////            initialColor.a = 1f;
//////////            cloudMaterial.color = initialColor;
//////////        }

//////////        baseScale = transform.localScale;
//////////        if (baseScale.sqrMagnitude < 1e-6f) baseScale = Vector3.one * 5; // 兜底，防止0缩放
//////////    }

//////////    public void StartCloudRoutine(Vector3 fromPosition, Transform avatarTransform)
//////////    {
//////////        transform.localScale = baseScale;
//////////        centerPoint = avatarTransform;
//////////        Vector3 target = avatarTransform.position + gatherTargetOffset;

//////////        // generate points for Catmull-Rom
//////////        gatherControlPoints = new Vector3[4];
//////////        gatherControlPoints[0] = fromPosition + new Vector3(0, -0.2f, 0);                       // p0
//////////        gatherControlPoints[1] = fromPosition;                                                  // p1
//////////        gatherControlPoints[2] = Vector3.Lerp(fromPosition, target, 0.5f) + new Vector3(0, 0.2f, 0.1f); // p2
//////////        gatherControlPoints[3] = target;                                                        // p3

//////////        currentState = CloudState.Gathering;
//////////        timer = 0f;
//////////        fadeTimer = 0f;

//////////        if (cloudMaterial != null)
//////////        {
//////////            Color c = initialColor;
//////////            c.a = 1f;
//////////            cloudMaterial.color = c;
//////////        }

//////////        gameObject.SetActive(true);
//////////    }

//////////    public void BeginFade()
//////////    {
//////////        currentState = CloudState.Fading;
//////////        fadeTimer = 0f;
//////////    }

//////////    void Update()
//////////    {
//////////        if (currentState == CloudState.Idle) return;
//////////        if ((gatherControlPoints == null && currentState == CloudState.Gathering))
//////////        {
//////////            Debug.Log("no vectors---------");
//////////            return;
//////////        }
//////////        timer += Time.deltaTime;

//////////        switch (currentState)
//////////        {
//////////            case CloudState.Gathering:
//////////                float gatherT = Mathf.Clamp01(timer / gatherDuration);
//////////                transform.position = CatmullRom(
//////////                    gatherControlPoints[0],
//////////                    gatherControlPoints[1],
//////////                    gatherControlPoints[2],
//////////                    gatherControlPoints[3],
//////////                    gatherT
//////////                );

//////////                if (gatherT >= 1f)
//////////                {
//////////                    //timer = 0f;
//////////                    //currentState = CloudState.Hovering;

//////////                    hoverAnchor = transform.position;

//////////                    hoverPhase = Random.Range(0f, Mathf.PI * 2f);

//////////                    timer = 0f;
//////////                    currentState = CloudState.Hovering;
//////////                }
//////////                break;

//////////            case CloudState.Hovering:
//////////                if (centerPoint != null)
//////////                {
//////////                    float time = Time.time;

//////////                    // breathing phase
//////////                    float cycle = 60f / Mathf.Max(0.01f, breathsPerMinute);
//////////                    float phase01 = (timer % cycle) / cycle;
//////////                    float breath = 0.5f * (1f + Mathf.Sin(2f * Mathf.PI * phase01 - Mathf.PI / 2f));
//////////                    float signed = breath * 2f - 1f;

//////////                    // Radius changes with breathing
//////////                    float radiusFactor = 1f + radiusAmplitude * signed;
//////////                    radiusFactor = Mathf.Max(0.2f, radiusFactor);
//////////                    float currentRadius = hoverHorizontalRadius * radiusFactor;

//////////                    // Horizontal circular drift (retains original random phase; y remains at 0 without vertical fluctuation)
//////////                    float xOffset = Mathf.Sin(time * hoverHorizontalSpeed + hoverPhase) * currentRadius;
//////////                    float zOffset = Mathf.Cos(time * hoverHorizontalSpeed + hoverPhase) * currentRadius;
//////////                    float yOffset = 0f;

//////////                    transform.position = hoverAnchor + new Vector3(xOffset, yOffset, zOffset);

//////////                    // Scaling changes with breathing
//////////                    float scaleFactor = 1f + scaleAmplitude * signed;
//////////                    scaleFactor = Mathf.Clamp(scaleFactor, 0.7f, 1.3f);
//////////                    transform.localScale = baseScale * scaleFactor;
//////////                }
//////////                break;

//////////            case CloudState.Fading:
//////////                if (cloudMaterial != null)
//////////                {
//////////                    fadeTimer += Time.deltaTime;
//////////                    float t = 1f - Mathf.Clamp01(fadeTimer / fadeDuration);

//////////                    Color c = initialColor;
//////////                    c.a = t;
//////////                    cloudMaterial.color = c;

//////////                    if (t <= 0f)
//////////                    {
//////////                        gameObject.SetActive(false);
//////////                    }
//////////                }
//////////                break;
//////////        }
//////////    }

//////////    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
//////////    {
//////////        float t2 = t * t;
//////////        float t3 = t2 * t;

//////////        return 0.5f * (
//////////            2f * p1 +
//////////            (-p0 + p2) * t +
//////////            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
//////////            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
//////////        );
//////////    }
//////////}


////////using UnityEngine;
////////using UnityEngine.UIElements.Experimental;

////////public class CloudBehaviour : MonoBehaviour
////////{
////////    [Header("Cloud Stages")]
////////    public float gatherDuration = 2f;
////////    public float fadeDuration = 2f;

////////    [Header("Enter/Exit Path")]
////////    public float exitDuration = 2f;                 // 退场飘出去的时长
////////    public float sideDistance = 1.2f;               // 退到头像左右侧的距离
////////    public float sideHeightOffset = 0.15f;          // 退场目标的高度微调

////////    [Header("Hover Settings")]
////////    public Vector3 gatherTargetOffset = new Vector3(0, 1.4f, 0);
////////    public float floatAmount = 0.2f;
////////    public float floatSpeed = 0.5f;

////////    // Hover 漂浮参数
////////    [Header("Hover Drift")]
////////    public float hoverHorizontalRadius = 0.15f;
////////    public float hoverHorizontalSpeed = 0.3f;
////////    [Tooltip("悬停时相对头像向左右侧偏移，避免一直在正顶上")]
////////    public float hoverSideBias = 0.25f;
////////    [Tooltip("悬停时相对头像向后方偏一点，避免挡脸")]
////////    public float hoverBackBias = 0.10f;

////////    private Vector3 hoverAnchor;
////////    private float hoverPhase;

////////    private enum CloudState { Idle, Gathering, Hovering, Exiting, Fading }
////////    private CloudState currentState = CloudState.Idle;

////////    private Vector3[] gatherControlPoints; // p0, p1, p2, p3 for Catmull-Rom
////////    private Vector3[] exitControlPoints;   // 退场的 Catmull-Rom

////////    private float timer = 0f;

////////    private Material cloudMaterial;
////////    private Color initialColor;
////////    private float fadeTimer = 0f;
////////    private Transform centerPoint;

////////    [Header("Breathing Guide")]
////////    public float breathsPerMinute = 6f;
////////    [Range(0f, 1f)] public float radiusAmplitude = 0.5f;
////////    [Range(0f, 1f)] public float scaleAmplitude = 0.15f;

////////    private Vector3 baseScale;

////////    // 记录是从哪一侧进入，用于确定退到对侧
////////    private bool enteredFromLeft = true;

////////    void Start()
////////    {
////////        Renderer renderer = GetComponentInChildren<Renderer>();
////////        if (renderer != null)
////////        {
////////            cloudMaterial = renderer.material;
////////            initialColor = cloudMaterial.color;
////////            initialColor.a = 1f;
////////            cloudMaterial.color = initialColor;
////////        }

////////        baseScale = transform.localScale;
////////        if (baseScale.sqrMagnitude < 1e-6f) baseScale = Vector3.one * 5; // 兜底，防止0缩放
////////    }

////////    public void StartCloudRoutine(Vector3 fromPosition, Transform avatarTransform)
////////    {
////////        transform.localScale = baseScale;
////////        centerPoint = avatarTransform;

////////        Vector3 headTarget = avatarTransform.position + gatherTargetOffset;

////////        // 判断进入侧：from 在头像右向的哪一侧（<0 在左侧，>0 在右侧）
////////        float sideDot = Vector3.Dot(fromPosition - headTarget, avatarTransform.right);
////////        //enteredFromLeft = sideDot < 0f;
////////        enteredFromLeft = true;

////////        // generate points for Catmull-Rom (进入路径)
////////        gatherControlPoints = new Vector3[4];
////////        gatherControlPoints[0] = fromPosition + new Vector3(0, -0.2f, 0);                       // p0
////////        gatherControlPoints[1] = fromPosition;                                                  // p1
////////        gatherControlPoints[2] = Vector3.Lerp(fromPosition, headTarget, 0.5f)
////////                               + new Vector3(0, 0.2f, 0.1f);                                    // p2
////////        gatherControlPoints[3] = headTarget;                                                    // p3

////////        currentState = CloudState.Gathering;
////////        timer = 0f;
////////        fadeTimer = 0f;

////////        if (cloudMaterial != null)
////////        {
////////            Color c = initialColor;
////////            c.a = 1f;
////////            cloudMaterial.color = c;
////////        }

////////        gameObject.SetActive(true);
////////    }

////////    // 现在 BeginFade() 会先退场飘到对侧，然后再做淡出
////////    public void BeginFade()
////////    {
////////        // 如果还在进入阶段，先把进入走完
////////        if (currentState == CloudState.Gathering)
////////        {
////////            // 强行切到悬停点，再开始退场
////////            transform.position = gatherControlPoints != null ? gatherControlPoints[3] : transform.position;
////////            currentState = CloudState.Hovering;
////////            timer = 0f;
////////        }

////////        // 计算退到对侧的 Catmull-Rom
////////        if (centerPoint != null)
////////        {
////////            Vector3 head = centerPoint.position + gatherTargetOffset;
////////            Vector3 right = centerPoint.right.normalized;
////////            Vector3 exitEnd = head
////////                            + right * (enteredFromLeft ? +sideDistance : -sideDistance)
////////                            + Vector3.up * sideHeightOffset;

////////            Vector3 exitStart = transform.position;
////////            Vector3 dir = (exitEnd - exitStart).normalized;

////////            exitControlPoints = new Vector3[4];
////////            exitControlPoints[1] = exitStart;                         // p1
////////            exitControlPoints[3] = exitEnd;                           // p3
////////            exitControlPoints[2] = Vector3.Lerp(exitStart, exitEnd, 0.6f)
////////                                 + Vector3.up * 0.2f
////////                                 + Vector3.Cross(dir, Vector3.up) * 0.05f; // p2：带点弧度更自然
////////            exitControlPoints[0] = exitStart - dir * 0.6f;            // p0：外推一段

////////            currentState = CloudState.Exiting;
////////            timer = 0f;
////////            fadeTimer = 0f;
////////        }
////////        else
////////        {
////////            // 没有 centerPoint 就直接进入淡出
////////            currentState = CloudState.Fading;
////////            fadeTimer = 0f;
////////        }
////////    }

////////    void Update()
////////    {
////////        if (currentState == CloudState.Idle) return;

////////        if ((currentState == CloudState.Gathering && gatherControlPoints == null) ||
////////            (currentState == CloudState.Exiting && exitControlPoints == null))
////////        {
////////            Debug.Log("no vectors---------");
////////            return;
////////        }

////////        timer += Time.deltaTime;

////////        switch (currentState)
////////        {
////////            case CloudState.Gathering:
////////                {
////////                    float gatherT = Mathf.Clamp01(timer / gatherDuration);
////////                    transform.position = CatmullRom(
////////                        gatherControlPoints[0],
////////                        gatherControlPoints[1],
////////                        gatherControlPoints[2],
////////                        gatherControlPoints[3],
////////                        gatherT
////////                    );

////////                    if (gatherT >= 1f)
////////                    {
////////                        // 悬停锚点：相对头像偏到侧后方，避免一直正顶上
////////                        if (centerPoint != null)
////////                        {
////////                            Vector3 head = centerPoint.position + gatherTargetOffset;
////////                            Vector3 side = centerPoint.right * (enteredFromLeft ? +hoverSideBias : -hoverSideBias);
////////                            Vector3 back = -centerPoint.forward * hoverBackBias;
////////                            hoverAnchor = head + side + back;
////////                        }
////////                        else
////////                        {
////////                            hoverAnchor = transform.position;
////////                        }

////////                        hoverPhase = Random.Range(0f, Mathf.PI * 2f);
////////                        timer = 0f;
////////                        currentState = CloudState.Hovering;
////////                    }
////////                    break;
////////                }

////////            case CloudState.Hovering:
////////                {
////////                    if (centerPoint != null)
////////                    {
////////                        float time = Time.time;

////////                        // breathing phase
////////                        float cycle = 60f / Mathf.Max(0.01f, breathsPerMinute);
////////                        float phase01 = (timer % cycle) / cycle;
////////                        float breath = 0.5f * (1f + Mathf.Sin(2f * Mathf.PI * phase01 - Mathf.PI / 2f));
////////                        float signed = breath * 2f - 1f;

////////                        // 半径随呼吸变化
////////                        float radiusFactor = 1f + radiusAmplitude * signed;
////////                        radiusFactor = Mathf.Max(0.2f, radiusFactor);
////////                        float currentRadius = hoverHorizontalRadius * radiusFactor;

////////                        // 水平小圆漂移（y 不变化）
////////                        float xOffset = Mathf.Sin(time * hoverHorizontalSpeed + hoverPhase) * currentRadius;
////////                        float zOffset = Mathf.Cos(time * hoverHorizontalSpeed + hoverPhase) * currentRadius;
////////                        float yOffset = 0f;

////////                        transform.position = hoverAnchor + new Vector3(xOffset, yOffset, zOffset);

////////                        // 呼吸缩放
////////                        float scaleFactor = 1f + scaleAmplitude * signed;
////////                        scaleFactor = Mathf.Clamp(scaleFactor, 0.7f, 1.3f);
////////                        transform.localScale = baseScale * scaleFactor;
////////                    }
////////                    break;
////////                }

////////            case CloudState.Exiting:
////////                {
////////                    float t = Mathf.Clamp01(timer / exitDuration);
////////                    transform.position = CatmullRom(
////////                        exitControlPoints[0],
////////                        exitControlPoints[1],
////////                        exitControlPoints[2],
////////                        exitControlPoints[3],
////////                        t
////////                    );

////////                    if (t >= 1f)
////////                    {
////////                        // 到了对侧再开始淡出
////////                        currentState = CloudState.Fading;
////////                        fadeTimer = 0f;
////////                    }
////////                    break;
////////                }

////////            case CloudState.Fading:
////////                {
////////                    if (cloudMaterial != null)
////////                    {
////////                        fadeTimer += Time.deltaTime;
////////                        float a = 1f - Mathf.Clamp01(fadeTimer / fadeDuration);

////////                        Color c = initialColor;
////////                        c.a = a;
////////                        cloudMaterial.color = c;

////////                        if (a <= 0f)
////////                        {
////////                            gameObject.SetActive(false);
////////                            currentState = CloudState.Idle;
////////                        }
////////                    }
////////                    break;
////////                }
////////        }
////////    }

////////    private Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
////////    {
////////        float t2 = t * t;
////////        float t3 = t2 * t;

////////        return 0.5f * (
////////            2f * p1 +
////////            (-p0 + p2) * t +
////////            (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
////////            (-p0 + 3f * p1 - 3f * p2 + p3) * t3
////////        );
////////    }
////////}


using UnityEngine;

public class CloudBehaviour : MonoBehaviour
{
    
    private enum CloudState { Idle, Entering, Hovering, Exiting, Fading }
    private CloudState state = CloudState.Idle;

    
    private const float gatherDuration = 4f;               
    private const float exitDuration = 4f; 
    private const float fadeDuration = 2f; 
    private static readonly Vector3 gatherTargetOffset = new Vector3(0.1f, 1f, 0f); 
    private const float sideDistance = 1.2f;             
    private const float sideHeightOffset = 0.15f;           

    
    private const float hoverHorizontalRadius = 0.15f;
    private const float hoverHorizontalSpeed = 0.3f;
    private const float hoverSideBias = 0.25f;
    private const float hoverBackBias = 0.10f;

    
    private const float breathsPerMinute = 6f;
    private const float radiusAmplitude = 0.5f;
    private const float scaleAmplitude = 0.15f;

  
    private const bool DEBUG = true;
    private void Log(string msg) { if (DEBUG) Debug.Log($"[Cloud] {gameObject.name} | {msg}"); }

    private Vector3 enterStart, headTarget;
    private Vector3 exitStart, exitEnd;
    private Vector3 hoverAnchor;
    private float hoverPhase;

    private Transform centerPoint;
    private float timer = 0f;
    private bool enteredFromLeft = true;
    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
        if (baseScale.sqrMagnitude < 1e-6f) baseScale = Vector3.one * 5f;
        Log("Start() initialized (no material control).");
    }

    public void StartCloudRoutine(Vector3 fromPosition, Transform avatarTransform)
    {
        centerPoint = avatarTransform;
        //transform.localScale = baseScale;

        enterStart = fromPosition;                             
        transform.position = enterStart;                         
        headTarget = centerPoint.position + gatherTargetOffset;  

        // 判定左右（<0 左，>0 右）
        float sideDot = Vector3.Dot(enterStart - headTarget, centerPoint.right);
        enteredFromLeft = sideDot < 0f;

        state = CloudState.Entering;
        timer = 0f;

        //Log($"StartCloudRoutine() enterStart={enterStart}, headTarget={headTarget}, sideDot={sideDot:F3}, enteredFromLeft={enteredFromLeft}");
        //Log($"Durations: gather={gatherDuration}s, exit={exitDuration}s, fade={fadeDuration}s");
    }

    public void BeginFade()
    {
        Log($"BeginFade() called at state={state}");

        if (state == CloudState.Entering)
        {
            transform.position = headTarget;
            state = CloudState.Hovering;
            timer = 0f;
            Log("BeginFade() during Entering → snapped to headTarget & switched to Hovering.");
        }

        if (centerPoint != null)
        {
            headTarget = centerPoint.position + gatherTargetOffset;
            Vector3 right = centerPoint.right.normalized;

            bool toRight = enteredFromLeft; 
            exitStart = transform.position;
            exitEnd = headTarget + right * (toRight ? +sideDistance : -sideDistance)
                                   + Vector3.up * sideHeightOffset;

            state = CloudState.Exiting;
            timer = 0f;

            Log($"Exiting setup: exitStart={exitStart}, exitEnd={exitEnd}, toRight={toRight}");
        }
        else
        {
            state = CloudState.Fading;
            timer = 0f;
            Log("No centerPoint, jump to Fading.");
        }
    }

    void Update()
    {
        if (state == CloudState.Idle) return;

        timer += Time.deltaTime;

        switch (state)
        {
            case CloudState.Entering:
                {
                    float t = timer / gatherDuration; 
                    transform.position = Vector3.Lerp(enterStart, headTarget, t);

                    if (DEBUG) Log($"Entering: t={t:F3}, timer={timer:F3}, pos={transform.position}");

                    if (timer >= gatherDuration)
                    {
                        transform.position = headTarget; 
                                                       
                        if (centerPoint != null)
                        {
                            Vector3 head = centerPoint.position + gatherTargetOffset;
                            Vector3 side = centerPoint.right * (enteredFromLeft ? +hoverSideBias : -hoverSideBias);
                            Vector3 back = -centerPoint.forward * hoverBackBias;
                            hoverAnchor = head + side + back;
                        }
                        else hoverAnchor = transform.position;

                        hoverPhase = Random.Range(0f, Mathf.PI * 2f);
                        state = CloudState.Hovering;
                        timer = 0f;
                        Log($"Entering complete → Hovering. hoverAnchor={hoverAnchor}");
                    }
                    break;
                }

            case CloudState.Hovering:
                {
                    if (centerPoint != null)
                    {
                        float time = Time.time;

                        float cycle = 60f / breathsPerMinute;
                        float phase01 = (timer % cycle) / cycle;
                        float breath = 0.5f * (1f + Mathf.Sin(2f * Mathf.PI * phase01 - Mathf.PI / 2f));
                        float signed = breath * 2f - 1f;

                        float radiusFactor = Mathf.Max(0.2f, 1f + radiusAmplitude * signed);
                        float r = hoverHorizontalRadius * radiusFactor;

                        float x = Mathf.Sin(time * hoverHorizontalSpeed + hoverPhase) * r;
                        float z = Mathf.Cos(time * hoverHorizontalSpeed + hoverPhase) * r;

                        transform.position = hoverAnchor + new Vector3(x, 0f, z);

                        float scale = Mathf.Clamp(1f + scaleAmplitude * signed, 0.7f, 1.3f);
                        transform.localScale = baseScale * scale;
                    }
                    break;
                }

            case CloudState.Exiting:
                {
                    float t = timer / exitDuration; 
                    transform.position = Vector3.Lerp(exitStart, exitEnd, t);

                    if (DEBUG) Log($"Exiting: t={t:F3}, timer={timer:F3}, pos={transform.position}");

                    if (timer >= exitDuration)
                    {
                        state = CloudState.Fading;
                        timer = 0f;
                        Log("Exiting complete");
                    }
                    break;
                }

            case CloudState.Fading:
                {
                    if (timer >= fadeDuration)
                    {
                        gameObject.SetActive(false);
                        state = CloudState.Idle;
                        Log("Fading complete");
                    }
                    break;
                }
        }
    }
}

