using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float attackDamage = 20f;
    [SerializeField] private float attackRange = 3f; // Melee range
    [SerializeField] private float attackCooldown = 1f; // Attacks per second
    
    private TargetSystem targetSystem;
    private float lastAttackTime;
    
    private void Awake()
    {
        targetSystem = GetComponent<TargetSystem>();
    }
    
    private void Update()
    {
        // Attack input (Left Mouse Button or Key)
        if (Input.GetKeyDown(KeyCode.Mouse0) || Input.GetKeyDown(KeyCode.Q))
        {
            TryAttack();
        }
    }
    
    private void TryAttack()
    {
        // Check cooldown
        if (Time.time < lastAttackTime + attackCooldown)
        {
            Debug.Log("Attack on cooldown!");
            return;
        }
        
        // Get current target
        Enemy target = targetSystem.GetCurrentTarget();
        
        if (target == null)
        {
            Debug.Log("No target selected!");
            return;
        }
        
        // Check if in range
        float distanceToTarget = Vector3.Distance(transform.position, target.transform.position);
        
        if (distanceToTarget > attackRange)
        {
            Debug.Log($"Target too far! Distance: {distanceToTarget:F1}m (Range: {attackRange}m)");
            return;
        }
        
        // ATTACK!
        PerformAttack(target);
    }
    
    private void PerformAttack(Enemy target)
    {
        lastAttackTime = Time.time;
        
        // Deal damage
        target.TakeDamage(attackDamage);
        
        Debug.Log($"Hit {target.name} for {attackDamage} damage!");
        
        // Later: Attack animation trigger
        // animator.SetTrigger("Attack");
    }
    
    // Debug visualization
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}