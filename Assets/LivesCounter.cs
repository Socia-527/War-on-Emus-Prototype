using UnityEngine;

public class HealthCounter : MonoBehaviour
{
    // Height of each helmet sprite (this is what you use to show how many health there is
    // one helmet = 36f two helmets = 72f and so on
    [SerializeField]
    private float healthImageHeight = 36f;
    [SerializeField]
    private int maxHealth = 3;
    [SerializeField]
    private int currentHealth = 3;
    private RectTransform rect;

    // Shows the current health
    public int CurrentHealth
    {
        get { return currentHealth; }
        set
        {
            currentHealth = Mathf.Clamp(value, 0, maxHealth);
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, healthImageHeight * currentHealth);
            UpdateHealthDisplay();
        }
    }

    private void Awake()
    {
        rect = GetComponent<RectTransform>();
        currentHealth = maxHealth;
        UpdateHealthDisplay();

    }
    // Updates the display (the helmets)
    private void UpdateHealthDisplay()
    {
        rect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            healthImageHeight * currentHealth);
    }

    // Removes health
    public void RemoveHealth(int num = 1)
    {
               CurrentHealth -= num;
    }

}
