using UnityEngine;

public class CombatUnitController : MonoBehaviour
{
    [Header("Combat Data")]
    [SerializeField] private CombatUnitData unitData;

    private float attackTimer;

    private UnitMovement movement;

    private EnemyController currentTarget;

    private CombatState currentState;

    public EnemyController CurrentTarget => currentTarget;

    public float AttackRange => unitData.AttackRange;

    private void Awake()
    {
        if (unitData == null)
        {
            Debug.LogError("CombatUnitData is missing!", this);
            enabled = false;
            return;
        }

        movement = GetComponent<UnitMovement>();

        if (movement == null)
        {
            Debug.LogError("UnitMovement is missing!", this);
            enabled = false;
            return;
        }

        ChangeState(new CombatIdleState(this));
    }

    public void ChangeState(CombatState newState)
    {
        if (currentState != null)
        {
            currentState.Exit();
        }

        currentState = newState;

        currentState.Enter();
    }

    public void StopMovement()
    {
        movement.Stop();
    }

    public void MoveToTarget()
    {
        if (currentTarget == null)
        {
            return;
        }

        movement.MoveTo(currentTarget.transform.position);
    }

    public void ResetAttackTimer()
    {
        attackTimer = 0f;
    }

    public void FindTarget()
    {
        EnemyController[] enemies = FindObjectsOfType<EnemyController>();

        float closestDistance = Mathf.Infinity;

        EnemyController closestEnemy = null;

        foreach (EnemyController enemy in enemies)
        {
            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < closestDistance && distance <= unitData.DetectionRange)
            {
                closestDistance = distance;
                closestEnemy = enemy;
            }
        }

        if (closestEnemy != null)
        {
            currentTarget = closestEnemy;

            Debug.Log($"Target Found: {currentTarget.name}");
        }
    }

    public void Attack()
    {
        if (currentTarget == null)
        {
            return;
        }

        attackTimer += Time.deltaTime;

        if (attackTimer >= unitData.AttackCooldown)
        {
            attackTimer = 0f;

            Health targetHealth = currentTarget.GetComponent<Health>();

            if (targetHealth != null)
            {
                targetHealth.TakeDamage(unitData.Damage);
                Debug.Log("Combat Unit Attacked Enemy");
            }

            if (currentTarget == null)
            {
                return;
            }
        }
    }

    private void Update()
    {
        currentState.Update();
    }

}