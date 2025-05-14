using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using Zenject;

namespace Storages.Abilities
{
    public sealed class AbilitiesGameView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI magneticAmountText;
        [SerializeField] private TextMeshProUGUI timeAmountText;
        [SerializeField] private TextMeshProUGUI clearAmountText;
        
        private AbilitiesData _abilitiesData;

        [Inject]
        private void Construct(AbilitiesData abilitiesData)
        {
            _abilitiesData = abilitiesData;
        }

        private void Start()
        {
            UpdateView();
            
            _abilitiesData.OnAbilitiesAmountChanged += UpdateView;
        }

        private void UpdateView()
        {
            magneticAmountText.text = $"x{_abilitiesData.Data[AbilitiesData.Magnetic]}";
            timeAmountText.text = $"x{_abilitiesData.Data[AbilitiesData.Time]}";
            clearAmountText.text = $"x{_abilitiesData.Data[AbilitiesData.Clear]}";
        }
    }
}