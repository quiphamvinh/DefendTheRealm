using UnityEngine;

[CreateAssetMenu(fileName = "New Combat Unit Data", menuName = "Game/Combat Unit Data")]
public class CombatUnitData : ScriptableObject
{
    [Header("Detection Settings")]
    [SerializeField] private float detectionRange = 5f;

    [Header("Attack Settings")]
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackRange = 1.5f;
    [SerializeField] private float attackCooldown = 1f;

    public float DetectionRange => detectionRange;
    public int Damage => damage;
    public float AttackRange => attackRange;
    public float AttackCooldown => attackCooldown;
}
