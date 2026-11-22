using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
[RequireComponent(typeof(RobotsCounter))]
public class RobotCounterView : MonoBehaviour
{
    private Label robotsLabel;
    private RobotsCounter robotsCounter;

    private void OnEnable()
    {
        UIDocument uiDocument = GetComponent<UIDocument>();
        robotsLabel = uiDocument.rootVisualElement.Q<Label>("CounterLabel");
        if (robotsLabel == null)
        {
            Debug.LogError("RobotCounterView no encuentra el Label CounterLabel.", this);
            return;
        }

        robotsCounter = GetComponent<RobotsCounter>();
        robotsCounter.CountChanged += UpdateLabel;
        UpdateLabel(robotsCounter.Count);
    }

    private void OnDisable()
    {
        if (robotsCounter != null)
        {
            robotsCounter.CountChanged -= UpdateLabel;
        }
    }

    private void UpdateLabel(int count)
    {
        if (robotsLabel != null)
        {
            robotsLabel.text = $"Robots: {count}";
        }
    }
}
