using System.Collections;
using pixelook;
using UnityEngine;
using UnityEngine.Events;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private float laughDelay = 0.5f;
    
    private bool _isGameRunning;
    
    private void OnEnable()
    {
        EventManager.AddListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.AddListener(Events.LAUGH_SOUND_PLAYED, (UnityAction<float>) OnLaughSoundPlayed);
    }

    private void Update()
    {
        if (!_isGameRunning) return;
        
        IncreaseDuration();
        CheckLaughLevel();
    }

    private void OnDisable()
    {
        EventManager.RemoveListener(Events.GAME_STARTED, OnGameStarted);
        EventManager.RemoveListener(Events.LAUGH_SOUND_PLAYED, (UnityAction<float>) OnLaughSoundPlayed);
    } 
    
    private void OnGameStarted()
    {
        GameState.Duration = 0;
        
        _isGameRunning = true;
        
        StartCoroutine(WaitAndLaugh(0));
    }
    
    private void IncreaseDuration()
    {
        GameState.Duration += Time.deltaTime;
    }
    
    private void CheckLaughLevel()
    {
        if (GameState.LaughLevelPercent < 100) return;
        
        _isGameRunning = false;
        EventManager.TriggerEvent(Events.LEVEL_FINISHED);
    }
    
    private void OnLaughSoundPlayed(float duration)
    {
        if (!_isGameRunning) return;
        
        StartCoroutine(WaitAndLaugh(duration));
    }
    
    IEnumerator WaitAndLaugh(float laughDuration)
    {
        yield return new WaitForSeconds(laughDuration);
        yield return new WaitForSeconds(laughDelay);
        
        if (!_isGameRunning) yield break;

        if (GameState.LaughLevelPercent > 10)
        {
            EventManager.TriggerEvent(Events.LAUGH);
        }
        else
        {
            StartCoroutine(WaitAndLaugh(0));
        }
    }
}
