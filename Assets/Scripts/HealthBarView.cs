using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class HealthBarView : MonoBehaviour
{
    private VisualElement oxygenTank;
    private PlayerHealth playerHealth;
    private float fullTankHeight;
    private int currentHealth;
    private int maximumHealth;
    private bool isOxygenTankInitialized;

    private void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        oxygenTank = uiDocument.rootVisualElement.Q<VisualElement>("TankOxygen");
        if (oxygenTank == null)
        {
            Debug.LogError("HealthBarView no encuentra el VisualElement TankOxygen.", this);
            return;
        }

        playerHealth = FindAnyObjectByType<PlayerHealth>();
        if (playerHealth == null)
        {
            Debug.LogError("HealthBarView no encuentra un PlayerHealth.", this);
            return;
        }

        playerHealth.HealthChanged += OnHealthChanged;
        OnHealthChanged(playerHealth.CurrentHealth, playerHealth.MaximumHealth);

        oxygenTank.RegisterCallback<GeometryChangedEvent>(OnOxygenTankGeometryChanged);
        InitializeOxygenTank(oxygenTank.layout.height);
    }

    private void OnDestroy()
    {
        if (oxygenTank != null)
        {
            oxygenTank.UnregisterCallback<GeometryChangedEvent>(OnOxygenTankGeometryChanged);
        }

        if (playerHealth != null)
        {
            playerHealth.HealthChanged -= OnHealthChanged;
        }
    }

    private void OnHealthChanged(int health, int maxHealth)
    {
        currentHealth = health;
        maximumHealth = maxHealth;
        UpdateHealthBar();
    }

    private void OnOxygenTankGeometryChanged(GeometryChangedEvent evt)
    {
        InitializeOxygenTank(evt.newRect.height);
    }

    private void InitializeOxygenTank(float height)
    {
        if (height <= 0f || float.IsNaN(height) || float.IsInfinity(height))
        {
            return;
        }

        fullTankHeight = height;
        isOxygenTankInitialized = true;
        oxygenTank.UnregisterCallback<GeometryChangedEvent>(OnOxygenTankGeometryChanged);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (oxygenTank == null || !isOxygenTankInitialized)
        {
            return;
        }

        float healthRatio = maximumHealth > 0 ? (float)currentHealth / maximumHealth : 0f;
        oxygenTank.style.height = new Length(fullTankHeight * Mathf.Clamp01(healthRatio), LengthUnit.Pixel);
    }
}
