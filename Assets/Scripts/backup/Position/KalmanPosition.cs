using UnityEngine;

public class KalmanPosition1D
{
    private float q, r, x, p = 1f, k;
    private bool hasInit = false;

    public KalmanPosition1D(float processNoise = 0.01f, float measurementNoise = 0.1f)
    { q = processNoise; r = measurementNoise; }

    public float Update(float m)
    {
        if (!hasInit) { x = m; hasInit = true; return x; }
        p = p + q;               // predict cov
        k = p / (p + r);         // kalman gain
        x = x + k * (m - x);     // update state
        p = (1 - k) * p;         // update cov
        return x;
    }
}

public class KalmanPosition3D
{
    private readonly KalmanPosition1D kx, ky, kz;
    public KalmanPosition3D(float q = 0.01f, float r = 0.1f)
    { kx = new KalmanPosition1D(q, r); ky = new KalmanPosition1D(q, r); kz = new KalmanPosition1D(q, r); }

    public Vector3 Update(Vector3 m)
    { return new Vector3(kx.Update(m.x), ky.Update(m.y), kz.Update(m.z)); }
}
