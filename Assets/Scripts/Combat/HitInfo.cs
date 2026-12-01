using UnityEngine;

public struct HitInfo
{
    public Vector3 Point;
    public Vector3 Direction;
    public Vector3 Normal;
    public int Damage;
    public Actor Attacker;
    public float ImpactScale;

    public HitInfo(Vector3 point, Vector3 direction, Vector3 normal, int damage, Actor attacker, float impactScale = 1f)
    {
        Point = point;
        Direction = direction;
        Normal = normal;
        Damage = damage;
        Attacker = attacker;
        ImpactScale = impactScale;
    }
}
