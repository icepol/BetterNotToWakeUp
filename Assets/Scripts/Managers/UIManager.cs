using UnityEngine;

namespace pixelook
{
    public class UIManager : MonoBehaviour
    {
        [SerializeField] private GameObject mainPanel;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject gamePlayPanel;

        private void Awake()
        {
            DisableAll();

            EventManager.AddListener(Events.GAME_STARTED, OnGameStarted);
            EventManager.AddListener(Events.LEVEL_FINISHED, OnLevelFinished);
            EventManager.AddListener(Events.GAME_OVER, OnGameOver);
        }

        private void Start()
        {
            mainPanel.SetActive(true);
        }

        private void OnDisable()
        {
            EventManager.RemoveListener(Events.GAME_STARTED, OnGameStarted);
            EventManager.RemoveListener(Events.LEVEL_FINISHED, OnLevelFinished);
            EventManager.RemoveListener(Events.GAME_OVER, OnGameOver);
        }

        private void DisableAll()
        {
            mainPanel.SetActive(false);
            gameOverPanel.SetActive(false);
            gamePlayPanel.SetActive(false);
        }

        private void OnGameStarted()
        {
            DisableAll();

            gamePlayPanel.SetActive(true);
        }

        private void OnLevelFinished()
        {
            DisableAll();
        }

        private void OnGameOver()
        {
            DisableAll();

            gameOverPanel.SetActive(true);
        }
    }
}