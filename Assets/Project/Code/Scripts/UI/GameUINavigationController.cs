using Extensions;
using Game;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace UI
{
    public sealed class GameUINavigationController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button openPauseScreenButton;
        [SerializeField] private Transform pauseScreen;
        [SerializeField] private Button[] closePauseScreenButtons;
        
        private TimeController _timeController;

        [Inject]
        private void Construct(TimeController timeController)
        {
            _timeController = timeController;
        }
        
        private void Start()
        {
            UIExtensions.HandleButtonsClickForOpenAndCloseScreen(new [] { openPauseScreenButton }, 
                pauseScreen, closePauseScreenButtons, 
                () => _timeController.SetTimeScale(0), () => _timeController.SetTimeScale(1));
        }
    }
}