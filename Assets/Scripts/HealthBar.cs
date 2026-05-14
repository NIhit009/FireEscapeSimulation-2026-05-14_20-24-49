
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField]
    private Image healthBarImage;

    public void UpdateImage(float maxHealth, float currentHealth)
    {
        float newAmount = currentHealth / maxHealth;
        Debug.Log(newAmount);
        healthBarImage.fillAmount = newAmount;
        Debug.Log(healthBarImage.fillAmount);
    }
}
