using UnityEngine;

namespace pixelook
{
    public static class GameState
    {
        private static float _laughLevel;
        private static int _kissesCount;
        private static int _enemyKilled;
        private static int _enemyEaten;
        
        private static float _laughLevelLeft;
        private static float _laughLevelRight;
        private static float _duration;

        public static bool IsGameRunning { get; set; }
        
        public static bool IsLevelReady { get; set; }
        
        public static bool IsGameOver { get; set; }

        public static float Duration
        {
            get => _duration;

            set
            {
                _duration = value;
                EventManager.TriggerEvent(Events.DURATION_CHANGED);
            }
        }
        
        public static float LaughLevelLeft
        {
            get => _laughLevelLeft;
            
            set
            {
                _laughLevelLeft = value;
                EventManager.TriggerEvent(Events.LAUGH_LEVEL_CHANGED);
            }
        }
        
        public static float LaughLevelRight
        {
            get => _laughLevelRight;
            
            set
            {
                _laughLevelRight = value;
                EventManager.TriggerEvent(Events.LAUGH_LEVEL_CHANGED);
            }
        }
        
        public static float LaughLevelPercent => Mathf.Min((_laughLevelLeft + _laughLevelRight) * 100, 100);
        
        public static void OnApplicationStarted()
        {
            LaughLevelLeft = 0;
            LaughLevelRight = 0;
            
            IsGameRunning = false;
            IsLevelReady = false;
            IsGameOver = false;
        }

        public static void OnGameStarted()
        {
            LaughLevelLeft = 0;
            LaughLevelRight = 0;
            Duration = 0;

            IsGameRunning = true;
            IsLevelReady = false;
            IsGameOver = false;
        }
    }
}