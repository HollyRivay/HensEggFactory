using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Audio
{
    public sealed class AudioSoundsHolder : MonoBehaviour
    {
        [field: Title("References")]
        [field: SerializeField] public AudioClip BuySound { get; private set; }
        [field: SerializeField] public AudioClip ClearSound { get; private set; }
        [field: SerializeField] public AudioClip CoinSound { get; private set; }
        [field: SerializeField] public AudioClip EggPlaceSound { get; private set; }
        [field: SerializeField] public AudioClip EggsOnFireSound { get; private set; }
        [field: SerializeField] public AudioClip LoseSound { get; private set; }
        [field: SerializeField] public AudioClip MagnetSound { get; private set; }
        [field: SerializeField] public AudioClip SpawnEggSound { get; private set; }
        [field: SerializeField] public AudioClip TimeSound { get; private set; }
        [field: SerializeField] public AudioClip TraySuccessSound { get; private set; }
        [field: SerializeField] public AudioClip UISound { get; private set; }
        [field: SerializeField] public AudioClip WinSound { get; private set; }
        
        private AudioData _audioData;

        [Inject]
        private void Construct(AudioData audioData)
        {
            _audioData = audioData;
        }
        
        public void PlaySound(AudioClip clip, float volume = 1)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main!.transform.position, 
                _audioData.SoundIsActive ? volume : 0);
        }
    }
}