using UnityEngine;

namespace pixelook
{
    public class SoundsManager : MonoBehaviour
    {
        [SerializeField] private Transform targetTransform;
        
        [SerializeField] private AudioClip[] kickSounds;
        [SerializeField] private AudioClip[] laughSounds;
        [SerializeField] private AudioClip[] laugh20Sounds;
        [SerializeField] private AudioClip[] laugh40Sounds;
        [SerializeField] private AudioClip[] laugh60Sounds;
        [SerializeField] private AudioClip[] laugh80Sounds;
        
        private AudioSource _audioSource;

        private void Awake()
        {
            _audioSource = GetComponent<AudioSource>();
            _audioSource.spatialBlend = 0;
            _audioSource.bypassListenerEffects = true;
        }
        
        private void OnEnable()
        {
            EventManager.AddListener(Events.LAUGH, OnLaugh);
            EventManager.AddListener(Events.KICK, OnKick);
        }

        private void OnDisable()
        {
            EventManager.RemoveListener(Events.LAUGH, OnLaugh);
            EventManager.RemoveListener(Events.KICK, OnKick);
        }

        private void OnLaugh()
        {
            var laughLevel = GameState.LaughLevelPercent;

            var sounds = laughLevel switch
            {
                < 20 => laughSounds,
                < 40 => laugh20Sounds,
                < 60 => laugh40Sounds,
                < 80 => laugh60Sounds,
                _ => laugh80Sounds
            };

            var duration = PlayRandomSound(sounds);
            
            EventManager.TriggerEvent(Events.LAUGH_SOUND_PLAYED, duration);
        }

        private void OnKick()
        {
            PlayRandomSound(kickSounds);
        }

        private float PlaySound(AudioClip clip)
        {
            if (!clip || !Settings.IsSfxEnabled) return 0;
            
            _audioSource.PlayOneShot(clip);
            return clip.length;
        }
        
        private float PlayRandomSound(AudioClip[] clips)
        {
            if (!Settings.IsSfxEnabled || clips.Length == 0) return 0;

            var randomIndex = Random.Range(0, clips.Length);
            var clip = clips[randomIndex];

            _audioSource.PlayOneShot(clip);
            return clip.length;
        }
    }
}