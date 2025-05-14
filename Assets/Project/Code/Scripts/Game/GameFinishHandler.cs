using System;
using Audio;
using Extensions;
using Game.Money;
using Game.Trays;
using Sirenix.OdinInspector;
using Storages.Level;
using TMPro;
using UnityEngine;
using Zenject;

namespace Game
{
    public sealed class GameFinishHandler : MonoBehaviour
    {
        public event Action OnFinish;
        
        public event Action OnWin;
        public event Action OnLose;
        
        [Title("References")]
        [SerializeField] private Transform loseScreen;
        [SerializeField] private ParticleSystem loseParticleSystem;
        [SerializeField] private Canvas canvas;
        [Space]
        [SerializeField] private Transform winScreen;
        [SerializeField] private TextMeshProUGUI collectedMoneyAmountText;
        
        private TrayFactory _trayFactory;
        private LevelData _levelData;
        private MoneyCoinsFactory _moneyCoinsFactory;
        private AudioSoundsHolder _audioSoundsHolder;

        private int _traysAmount;

        [Inject]
        private void Construct(TrayFactory trayFactory, LevelData levelData, 
            MoneyCoinsFactory moneyCoinsFactory, AudioSoundsHolder audioSoundsHolder)
        {
            _trayFactory = trayFactory;
            _levelData = levelData;
            _moneyCoinsFactory = moneyCoinsFactory;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private void Awake()
        {
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        }

        private void Start()
        {
            int traysAmountForWin = _levelData.SelectedLevelIndex + 1;
            
            _trayFactory.OnTrayIsEndMove += finishState =>
            {
                if (finishState)
                {
                    _traysAmount++;
                    
                    if (_traysAmount >= traysAmountForWin)
                    {
                        _audioSoundsHolder.PlaySound(_audioSoundsHolder.WinSound);
                        
                        Time.timeScale = 0;

                        collectedMoneyAmountText.text = _moneyCoinsFactory.CollectedMoneyAmount.ToString();
                        _levelData.SetCurrentLevelIndex(_levelData.CurrentLevelIndex + 1);
                        
                        winScreen.DoShowScreen();
                        
                        OnWin?.Invoke();
                        OnFinish?.Invoke();
                    }
                    else
                    {
                        _audioSoundsHolder.PlaySound(_audioSoundsHolder.TraySuccessSound);
                    }
                }
                else
                {
                    Time.timeScale = 1;
                    _trayFactory.enabled = false;

                    canvas.renderMode = RenderMode.ScreenSpaceCamera;
                    
                    loseScreen.DoShowScreen();
                    
                    loseParticleSystem.Play();
                    
                    OnLose?.Invoke();
                    OnFinish?.Invoke();
                    
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.EggsOnFireSound);
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.LoseSound);
                }
            };
        }
    }
}