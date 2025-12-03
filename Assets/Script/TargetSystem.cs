using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TargetSystem : MonoBehaviour
{
    [Header("Targeting Settings")]
    [SerializeField] private float maxTargetDistance = 20f;
    [SerializeField] private bool autoLockOnNearby = true; // Toggle auto-lock
    [SerializeField] private float autoLockRange = 10f; // Auto-lock when enemy this close
    
    [Header("Line of Sight")]
    [SerializeField] private bool requireLineOfSight = true; // Check for walls/obstacles
    [SerializeField] private LayerMask obstructionLayers; // What blocks targeting (walls, invisible barriers)
    
    private Enemy currentTarget;
    private List<Enemy> availableTargets = new List<Enemy>();
    
    private void Update()
    {
        // Refresh available targets
        RefreshTargetList();
        
        // Tab to cycle targets
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            CycleTarget();
        }
        
        // Escape to clear target
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ClearTarget();
        }
        
        // Auto-lock if enabled and no current target
        if (autoLockOnNearby && currentTarget == null && availableTargets.Count > 0)
        {
            AutoLockNearestEnemy();
        }
        
        // Validate current target (distance + line of sight)
        if (currentTarget != null)
        {
            if (!IsTargetValid(currentTarget))
            {
                ClearTarget();
            }
        }
    }
    
    private void RefreshTargetList()
    {
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        availableTargets.Clear();
        
        foreach (GameObject enemyObj in allEnemies)
        {
            Enemy enemy = enemyObj.GetComponent<Enemy>();
            if (enemy == null) continue;
            
            // Check if valid target (distance + line of sight)
            if (IsTargetValid(enemy))
            {
                availableTargets.Add(enemy);
            }
        }
        
        // Sort by distance (closest first)
        availableTargets = availableTargets
            .OrderBy(e => Vector3.Distance(transform.position, e.transform.position))
            .ToList();
    }
    
    private bool IsTargetValid(Enemy enemy)
    {
        if (enemy == null) return false;
        
        // Distance check
        float distance = Vector3.Distance(transform.position, enemy.transform.position);
        if (distance > maxTargetDistance) return false;
        
        // Line of sight check
        if (requireLineOfSight)
        {
            if (!HasLineOfSight(enemy.transform)) return false;
        }
        
        return true;
    }
    
    private bool HasLineOfSight(Transform target)
    {
        Vector3 directionToTarget = target.position - transform.position;
        float distanceToTarget = directionToTarget.magnitude;
        
        // Raycast from player to enemy
        // Start slightly above ground to avoid floor collision
        Vector3 rayStart = transform.position + Vector3.up * 0.5f;
        Vector3 rayEnd = target.position + Vector3.up * 0.5f;
        
        Vector3 rayDirection = (rayEnd - rayStart).normalized;
        float rayDistance = Vector3.Distance(rayStart, rayEnd);
        
        // Check if anything blocks the shot
        if (Physics.Raycast(rayStart, rayDirection, out RaycastHit hit, rayDistance, obstructionLayers))
        {
            // Something is blocking
            return false;
        }
        
        return true; // Clear line of sight
    }
    
    private void AutoLockNearestEnemy()
    {
        if (availableTargets.Count == 0) return;
        
        // Get closest enemy within auto-lock range
        Enemy nearest = availableTargets[0];
        float distance = Vector3.Distance(transform.position, nearest.transform.position);
        
        if (distance <= autoLockRange)
        {
            currentTarget = nearest;
            currentTarget.SetTargeted(true);
            Debug.Log($"Auto-locked: {currentTarget.name}");
        }
    }
    
    private void CycleTarget()
    {
        if (availableTargets.Count == 0)
        {
            Debug.Log("No targets in range");
            return;
        }
        
        // Clear current target indicator
        if (currentTarget != null)
        {
            currentTarget.SetTargeted(false);
        }
        
        // Find next target
        if (currentTarget == null)
        {
            currentTarget = availableTargets[0];
        }
        else
        {
            int currentIndex = availableTargets.IndexOf(currentTarget);
            
            // If current target not in list (lost LOS), start from beginning
            if (currentIndex == -1)
            {
                currentTarget = availableTargets[0];
            }
            else
            {
                int nextIndex = (currentIndex + 1) % availableTargets.Count;
                currentTarget = availableTargets[nextIndex];
            }
        }
        
        currentTarget.SetTargeted(true);
        Debug.Log($"Locked on: {currentTarget.name}");
    }
    
    private void ClearTarget()
    {
        if (currentTarget != null)
        {
            currentTarget.SetTargeted(false);
            currentTarget = null;
            Debug.Log("Target cleared");
        }
    }
    
    public Enemy GetCurrentTarget()
    {
        return currentTarget;
    }
    
    // Debug visualization
    private void OnDrawGizmos()
    {
        // Max targeting range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxTargetDistance);
        
        // Auto-lock range
        if (autoLockOnNearby)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, autoLockRange);
        }
        
        // Line to current target
        if (currentTarget != null)
        {
            Gizmos.color = Color.red;
            Vector3 start = transform.position + Vector3.up * 0.5f;
            Vector3 end = currentTarget.transform.position + Vector3.up * 0.5f;
            Gizmos.DrawLine(start, end);
        }
    }
}