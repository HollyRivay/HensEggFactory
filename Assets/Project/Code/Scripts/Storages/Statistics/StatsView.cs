using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Storages.Statistics
{
    public sealed class StatsView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI totalEggsSortedAmountText;
        [SerializeField] private TextMeshProUGUI totalMistakesAmountText;
        [SerializeField] private TextMeshProUGUI totalTimeAmountText;
        [SerializeField] private TextMeshProUGUI totalCoinsAmountText;
        [Space]
        [SerializeField] private Button resetDataButton;
        
        private StatsData _statsData;

        [Inject]
        private void Construct(StatsData statsData)
        {
            _statsData = statsData;
        }
        
        private void Start()
        {
            _statsData.OnStatsChanged += UpdateView;
            
            UpdateView();
            
            resetDataButton.onClick.AddListener(() =>
            {
                _statsData.ResetData();
                UpdateView();
            });
        }

        private void UpdateView()
        {
            totalEggsSortedAmountText.text = _statsData.Data[StatsData.TotalEggsSorted].ToString();
            totalMistakesAmountText.text = _statsData.Data[StatsData.Mistakes].ToString();
            
            TimeSpan totalTime = TimeSpan.FromSeconds(_statsData.Data[StatsData.TotalTime]);
            totalTimeAmountText.text = $"{(int)totalTime.TotalMinutes}:{totalTime.Seconds:00} min";
            
            totalCoinsAmountText.text = _statsData.Data[StatsData.TotalCoins].ToString();
        }
    }
}