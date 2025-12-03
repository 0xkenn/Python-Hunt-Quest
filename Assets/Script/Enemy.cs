using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Visuals")]
    [SerializeField] private GameObject targetIndicator;
    
    [Header("Health")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private Image healthBarFill; // The green bar that drains
    [SerializeField] private Canvas healthBarCanvas;
    
    private float currentHealth;
    
    private void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
    }
    
    private void LateUpdate()
    {
        // Keep health bar facing camera
        if (healthBarCanvas != null)
        {
            healthBarCanvas.transform.rotation = Camera.main.transform.rotation;
        }
    }
    
    public void SetTargeted(bool isTargeted)
    {
        if (targetIndicator != null)
        {
            targetIndicator.SetActive(isTargeted);
        }
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        
        UpdateHealthBar();
        
        Debug.Log($"{name} took {damage} damage. Health: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
  private void UpdateHealthBar()
{
    if (healthBarFill != null)
    {
        float t = currentHealth / maxHealth;
        healthBarFill.rectTransform.localScale = new Vector3(t, 1f, 1f);
    }
}

    
    private void Die()
    {
        Debug.Log($"{name} died!");
        
        // Use pooling instead of Destroy
        gameObject.SetActive(false);
        
        // Later: return to pool for respawn
        // EnemySpawnManager.Instance.ReturnToPool(this);
    }
    
    // For object pooling - respawn method
    public void Respawn(Vector3 position)
    {
        transform.position = position;
        currentHealth = maxHealth;
        gameObject.SetActive(true);
        UpdateHealthBar();
    }
    
    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
}