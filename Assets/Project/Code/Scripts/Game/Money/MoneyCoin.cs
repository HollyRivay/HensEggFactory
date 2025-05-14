using System;
using Audio;
using Sirenix.OdinInspector;
using Storages.Money;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Money
{
    public sealed class MoneyCoin : MonoBehaviour
    {
        public event Action OnClicked;
        
        [Title("References")]
        [SerializeField] private Button button;

        private MoneyData _moneyData;
        private AudioSoundsHolder _audioSoundsHolder;

        private bool _isClicked;

        public const int MoneyAmount = 100;

        [Inject]
        private void Construct(MoneyData moneyData, AudioSoundsHolder audioSoundsHolder)
        {
            _moneyData = moneyData;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private void Start()
        {
            button.onClick.AddListener(() =>
            {
                if (_isClicked)
                    return;
                
                _moneyData.Take(MoneyAmount);
                _isClicked = true;
                
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.CoinSound);
                
                OnClicked?.Invoke();
            });
        }
    }
}