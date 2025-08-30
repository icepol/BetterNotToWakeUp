namespace pixelook
{
    public static class Events
    {
        // level progression events
        public const string RESTART_GAME = "RestartGame";
        public const string PRE_GAME_STARTED = "PreGameStarted";
        public const string GAME_STARTED = "GameStarted";
        public const string POST_GAME_STARTED = "PostGameStarted";
        public const string LEVEL_FINISHED = "LevelFinished";
        public const string GAME_OVER = "GameOver";
        
        public const string LAUGH = "Laugh";
        public const string KICK = "Kick";
        public const string LAUGH_SOUND_PLAYED = "LaughSoundPlayed";
        public const string LAUGH_LEVEL_CHANGED = "LaughLevelChanged";
        public const string DURATION_CHANGED = "DurationChanged";

        // settings events
        public const string MUSIC_SETTINGS_CHANGED = "MusicSettingsChanged";
    }
}