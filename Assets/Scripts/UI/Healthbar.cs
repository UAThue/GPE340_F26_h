using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Healthbar : MonoBehaviour
{

    public Image healthBar;
    public TextMeshProUGUI healthText;
    public Health healthToTrack;

    // Update is called once per frame
    void Update()
    {
        if (healthToTrack != null)
        {
            UpdateHealthUI(healthToTrack.currentHealth, healthToTrack.maxHealth);
        }
    }

    public void UpdateHealthUI ( float currentHealth, float maxHealth )
    {
        float healthPercent = currentHealth / maxHealth;
        if (healthBar != null)
        {
            healthBar.fillAmount = healthPercent;
        }

        if (healthText != null)
        {
            healthText.text = currentHealth + " / " + maxHealth + " (" + healthPercent + "% )";
        }
    }
}
