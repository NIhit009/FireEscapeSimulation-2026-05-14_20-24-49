using UnityEngine;

public class FireDamage : MonoBehaviour
{
    [SerializeField]
    private float damage = 5f;
    [SerializeField]
    private Player player;
    [SerializeField]
    private HealthBar healthBar;

    [SerializeField] private GameObject gameOver;

    void OnTriggerStay(Collider other)
    {
        Debug.Log(other.name);
        if (other.gameObject.CompareTag("Player"))
        {
            player.currentHealth -= damage * Time.deltaTime;
            Debug.Log(player.maxHealth);
            healthBar.UpdateImage(player.maxHealth, player.currentHealth);
            Debug.Log(player.currentHealth);
            if(player.currentHealth <= 0)
            {
                gameOver.SetActive(true);
                // Destroy(other.gameObject);
                other.gameObject.SetActive(false);
            }
        }
    }
}
