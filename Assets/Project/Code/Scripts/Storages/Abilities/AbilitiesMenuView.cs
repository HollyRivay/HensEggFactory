using Audio;
using Extensions;
using Sirenix.OdinInspector;
using Storages.Money;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Storages.Abilities
{
    public sealed class AbilitiesMenuView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button buyMagneticButton;
        [SerializeField] private CanvasGroup magneticButtonCanvasGroup;
        [Space]
        [SerializeField] private Button buyTimeButton;
        [SerializeField] private CanvasGroup timeButtonCanvasGroup;
        [Space]
        [SerializeField] private Button buyClearButton;
        [SerializeField] private CanvasGroup clearButtonCanvasGroup;
        
        private AbilitiesData _abilitiesData;
        private MoneyData _moneyData;
        private AudioSoundsHolder _audioSoundsHolder;

        private const int AbilitiesCost = 1000;

        [Inject]
        private void Construct(AbilitiesData abilitiesData, MoneyData moneyData, AudioSoundsHolder audioSoundsHolder)
        {
            _abilitiesData = abilitiesData;
            _moneyData = moneyData;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private void Start()
        {
            UpdateView();
            
            buyMagneticButton.onClick.AddListener(() =>
            {
                if (_moneyData.TrySpend(AbilitiesCost))
                {
                    _abilitiesData.SetMagneticAmount(_abilitiesData.Data[AbilitiesData.Magnetic] + 1);
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.BuySound);
                    UpdateView();
                }
            });
            buyTimeButton.onClick.AddListener(() =>
            {
                if (_moneyData.TrySpend(AbilitiesCost))
                {
                    _abilitiesData.SetTimeAmount(_abilitiesData.Data[AbilitiesData.Time] + 1);
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.BuySound);
                    UpdateView();
                }
            });
            buyClearButton.onClick.AddListener(() =>
            {
                if (_moneyData.TrySpend(AbilitiesCost))
                {
                    _abilitiesData.SetClearAmount(_abilitiesData.Data[AbilitiesData.Clear] + 1);
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.BuySound);
                    UpdateView();
                }
            });
        }

        private void UpdateView()
        {
            if (_moneyData.Amount >= AbilitiesCost)
                return;
            
            const float lockedAlpha = 0.7f;
                
            magneticButtonCanvasGroup.Lock(lockedAlpha);
            timeButtonCanvasGroup.Lock(lockedAlpha);
            clearButtonCanvasGroup.Lock(lockedAlpha);
        }
    }
}