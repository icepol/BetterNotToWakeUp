using pixelook;
using UnityEngine;
using UnityEngine.UI;

public class GamePlayPanel : MonoBehaviour
{
    [SerializeField] private Text intensityText;
    [SerializeField] private Text durationText;

    private void OnEnable()
    {
        EventManager.AddListener(Events.LAUGH_LEVEL_CHANGED, OnLughLevelChanged);
        EventManager.AddListener(Events.DURATION_CHANGED, OnDurationChanged);
    }

    private void OnDisable()
    {
        EventManager.RemoveListener(Events.LAUGH_LEVEL_CHANGED, OnLughLevelChanged);
        EventManager.RemoveListener(Events.DURATION_CHANGED, OnDurationChanged);
    }

    private void OnLughLevelChanged()
    {
        intensityText.text = $"{GameState.LaughLevelPercent:F1}%";
    }
    
    private void OnDurationChanged()
    {
        durationText.text = GameState.Duration.ToString("0.0s");
    }
}
