using pixelook;
using UnityEngine;
using UnityEngine.UI;

public class GameOverPanel : MonoBehaviour
{
    [SerializeField] private Text durationText;
    [SerializeField] private Text messageText;
    
    [TextArea][SerializeField] private string[] messages;

    private void Start()
    {
        durationText.text = $"in {GameState.Duration:0.0}s";
        messageText.text = messages[Random.Range(0, messages.Length)];
    }

    private void Update()
    {
        if (Input.anyKeyDown)
        {
            EventManager.TriggerEvent(Events.RESTART_GAME);
        }
    }
}
