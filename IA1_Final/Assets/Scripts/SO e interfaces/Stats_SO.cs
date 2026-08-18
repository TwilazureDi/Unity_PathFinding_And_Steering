using UnityEngine;


[CreateAssetMenu(fileName = "DataDefault", menuName = "ScriptableObjects/Data/Stats")]
public class Stats_SO : ScriptableObject
{
    public float maxLife;
    public float damage;
    public float attackCooldown;
}
