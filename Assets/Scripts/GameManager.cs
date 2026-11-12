using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class GameManager : MonoBehaviour
{
    private VisualElement oxygenTank;
    private int maximumHealth;
    private float fullTankHeight;

    private void Start()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        oxygenTank = uiDocument.rootVisualElement.Q<VisualElement>("TankOxygen");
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
        fullTankHeight = oxygenTank.resolvedStyle.height;
        ActualizarIndicadorVida(player.health);
    }

    public void ActualizarIndicadorVida(int health)
    {
        if (oxygenTank == null)
        {
            return;
        }

        float healthRatio = maximumHealth > 0 ? (float)health / maximumHealth : 0f;
        oxygenTank.style.height = new Length(fullTankHeight * Mathf.Clamp01(healthRatio), LengthUnit.Pixel);
    }
}
