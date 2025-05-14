using DG.Tweening;
using Extensions;
using Game.Trays;
using Sirenix.OdinInspector;
using Storages.Level;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Tutorial
{
    public sealed class GameTutorialController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button spawnEggButton;
        [Space]
        [SerializeField] private Transform tutorialScreen;
        [Space]
        [SerializeField] private GameObject firstStepWidget;
        [SerializeField] private GameObject secondStepWidget;
        [SerializeField] private GameObject thirdStepWidget;
        [Space]
        [SerializeField] private Transform handWidget;
        [SerializeField] private Transform handStartPoint;
        
        private LevelData _levelData;
        private TrayFactory _trayFactory;

        private bool _firstStepIsFinished;

        private const float HandAnimationDuration = 1.2f;

        [Inject]
        private void Construct(LevelData levelData, TrayFactory trayFactory)
        {
            _trayFactory = trayFactory;
            _levelData = levelData;
        }

        private void Start()
        {
            if (_levelData.SelectedLevelIndex != 0)
            {
                handWidget.gameObject.SetActive(false);
                return;
            }
            
            handWidget.gameObject.SetActive(true);
            tutorialScreen.gameObject.SetActive(true);
            
            spawnEggButton.onClick.AddListener(() =>
            {
                if (_firstStepIsFinished)
                {
                    secondStepWidget.SetActive(false);
                    thirdStepWidget.SetActive(true);
                    
                    handWidget.gameObject.SetActive(true);
                    handWidget.position = handStartPoint.position;

                    Transform lastSlot = _trayFactory.CurrentTray.Slots[^1].transform;
                    handWidget.DOMove(lastSlot.position, HandAnimationDuration).OnComplete(HideHandWidget);
                    
                    foreach (TraySlot slot in _trayFactory.CurrentTray.Slots)
                    {
                        slot.OnSetEgg += _ =>
                        {
                            if (!enabled)
                                return;
                            
                            tutorialScreen.DoHideScreen();
                            HideHandWidget();
                            enabled = false;
                        };
                    }
                }
                else
                {
                    firstStepWidget.SetActive(false);
                    secondStepWidget.SetActive(true);
                }

                _firstStepIsFinished = true;
            });
        }

        private void HideHandWidget()
        {
            handWidget.DOKill();
            handWidget.DOScale(Vector3.zero, 0.2f).
                OnComplete(() => handWidget.gameObject.SetActive(false));
        }
    }
}