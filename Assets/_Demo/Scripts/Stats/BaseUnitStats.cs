using UnityEngine;
using UnityEditor;



[CreateAssetMenu(fileName = "BaseUnitStats", menuName = "ScriptableObjects/BaseUnitStats", order = 1)]
public class BaseUnitStats : ScriptableObject
{
    // HP
    // public float hp = 100f;
    public float maxHp = 100f;
    public float hpRecoverStageFinish = 0.1f;
    public float hpRecoverLevelUp = 0f;

    // ATTACK
    public float attackRange = 100f;
    public float attack = 2f;

    //CRITICAL
    public float critical = 0.05f;

    // JUMP
    public float jumpForce = 10.3f;
    public byte jumpStep = 2;

    // MOVE
    public float moveSpeed = 3.5f;
    public float moveForce = 2.5f;

    // DEFENSE
    public float blockDamage;
    public float evasion = 0f;

    // BUFF
    public float bulletSpeed;
    public float fireRate;

    public float accuracy;

}