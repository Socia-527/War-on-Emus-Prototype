using UnityEngine;

public class HealthCounter : MonoBehaviour
{
    [SerializeField]
    private float healthImageHeight = 36f;
    [SerializeField]
    private int maxHealth = 3;
    [SerializeField]
    private int currentHealth = 3;
    private RectTransform rect;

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

    private void UpdateHealthDisplay()
    {
        rect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Vertical,
            healthImageHeight * currentHealth);
    }


    public void RemoveHealth(int num = 1)
    {
               CurrentHealth -= num;
    }

}
