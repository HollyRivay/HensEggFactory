using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Audio
{
    public sealed class AudioView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button switchSoundStateButton;
        [SerializeField] private GameObject soundOnWidget;
        [SerializeField] private GameObject soundOffWidget;
        [Space]
        [SerializeField] private Button switchMusicStateButton;
        [SerializeField] private GameObject musicOnWidget;
        [SerializeField] private GameObject musicOffWidget;
        
        private AudioData _audioData;

        [Inject]
        private void Construct(AudioData audioData)
        {
            _audioData = audioData;
        }
        
        private void Start()
        {
            switchSoundStateButton.onClick.AddListener(() =>
            {
                _audioData.SoundSetActive(!_audioData.SoundIsActive);
            });
            switchMusicStateButton.onClick.AddListener(() =>
            {
                _audioData.MusicSetActive(!_audioData.MusicIsActive);
            });
            
            UpdateView();
            
            _audioData.OnSoundStateChanged += UpdateView;
            _audioData.OnMusicStateChanged += UpdateView;
        }

        private void UpdateView()
        {
            soundOnWidget.SetActive(_audioData.SoundIsActive);
            soundOffWidget.SetActive(!_audioData.SoundIsActive);
            
            musicOnWidget.SetActive(_audioData.MusicIsActive);
            musicOffWidget.SetActive(!_audioData.MusicIsActive);
        }
    }
}