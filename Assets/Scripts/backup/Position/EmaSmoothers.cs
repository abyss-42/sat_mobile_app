using UnityEngine;

public class EmaPositionSmoother
{
    private readonly float alpha;
    private bool hasInit = false;
    private Vector3 s;
    public EmaPositionSmoother(float alpha = 0.2f) { this.alpha = Mathf.Clamp01(alpha); }
    public Vector3 Update(Vector3 m) { if (!hasInit) { s = m; hasInit = true; return s; } s = alpha * m + (1 - alpha) * s; return s; }
}

public class EmaRotationSmoother
{
    private readonly float alpha;
    private bool hasInit = false;
    private Quaternion s;
    public EmaRotationSmoother(float alpha = 0.2f) { this.alpha = Mathf.Clamp01(alpha); }
    public Quaternion Update(Quaternion m) { if (!hasInit) { s = m; hasInit = true; return s; } s = Quaternion.Slerp(s, m, alpha); return s; }
}

