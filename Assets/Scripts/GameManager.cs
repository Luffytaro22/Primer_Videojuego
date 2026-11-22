using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameManager : MonoBehaviour
{
    private VisualElement oxygenTank;
    private int maximumHealth;
    private int currentHealth;
    private float fullTankHeight;
    private bool isOxygenTankInitialized;
    private Label robotsLabel;
    private int robotsCounter;

    private void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        oxygenTank = uiDocument.rootVisualElement.Q<VisualElement>("TankOxygen");
        robotsLabel = uiDocument.rootVisualElement.Q<Label>("CounterLabel");
        robotsCounter = 0;
        updateCounterLabel();
        if (oxygenTank == null)
        {
            Debug.LogError("GameManager no encuentra el VisualElement TankOxygen.", this);
            return;
        }

        Player player = FindAnyObjectByType<Player>();
        if (player == null)
        {
            Debug.LogError("GameManager no encuentra un Player para inicializar el indicador de vida.", this);
            return;
        }

        maximumHealth = player.health;
        currentHealth = player.health;
        oxygenTank.RegisterCallback<GeometryChangedEvent>(OnOxygenTankGeometryChanged);
    }

    private void OnOxygenTankGeometryChanged(GeometryChangedEvent evt)
    {
        float height = evt.newRect.height;
        if (height <= 0f || float.IsNaN(height) || float.IsInfinity(height))
        {
            return;
        }

        fullTankHeight = height;
        isOxygenTankInitialized = true;
        oxygenTank.UnregisterCallback<GeometryChangedEvent>(OnOxygenTankGeometryChanged);
        ActualizarIndicadorVida(currentHealth);
    }

    private void OnDestroy()
    {
        if (oxygenTank != null)
        {
            oxygenTank.UnregisterCallback<GeometryChangedEvent>(OnOxygenTankGeometryChanged);
        }
    }

    public void ActualizarIndicadorVida(int health)
    {
        if (oxygenTank == null)
        {
            return;
        }

        currentHealth = health;
        if (!isOxygenTankInitialized)
        {
            return;
        }

        float healthRatio = maximumHealth > 0 ? (float)health / maximumHealth : 0f;
        oxygenTank.style.height = new Length(fullTankHeight * Mathf.Clamp01(healthRatio), LengthUnit.Pixel);
    }

    public void updateCounter()
    {
        robotsCounter++;
        updateCounterLabel();
    }

    public void updateCounterLabel()
    {
        robotsLabel.text = $"Robots: {robotsCounter}";
    }
}
