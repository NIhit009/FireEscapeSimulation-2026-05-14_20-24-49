using UnityEngine;

public class Player : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    [SerializeField]
    private HealthBar healthBar;

    void Start()
    {
        healthBar.UpdateImage(maxHealth, currentHealth);
    }
}
