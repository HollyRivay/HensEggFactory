using System;
using System.Collections.Generic;
using Extensions;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

namespace Storages.Statistics
{
    [UsedImplicitly]
    public sealed class StatsData
    {
        public event Action OnStatsChanged;
        
        public const string TotalEggsSorted = "TotalEggsSorted";
        public const string Mistakes = "Mistakes";
        public const string TotalTime = "TotalTime";
        public const string TotalCoins = "TotalCoins";

        public IReadOnlyDictionary<string, int> Data => _data;
        
        private readonly Dictionary<string, int> _data = new()
        {
            { TotalEggsSorted, 0 },
            { Mistakes, 0 },
            { TotalTime, 0 },
            { TotalCoins, 0 },
        };

        private const string StatsDataPrefsKey = "Stats";

        public StatsData()
        {
            _data = PlayerPrefsExtensions.GetDeserializedSavedValue(StatsDataPrefsKey, _data);
        }

        public void SetEggsSortedAmount(int amount)
        {
            _data[TotalEggsSorted] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetMistakesAmount(int amount)
        {
            _data[Mistakes] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetTotalTimeAmount(int amount)
        {
            _data[TotalTime] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetTotalCoinsAmount(int amount)
        {
            _data[TotalCoins] = amount;
            InvokeChangedEventAndSaveStats();
        }

        public void ResetData()
        {
            _data[TotalEggsSorted] = 0;
            _data[Mistakes] = 0;
            _data[TotalTime] = 0;
            _data[TotalCoins] = 0;

            InvokeChangedEventAndSaveStats();
        }

        private void InvokeChangedEventAndSaveStats()
        {
            OnStatsChanged?.Invoke();
            SaveStats();
        }

        private void SaveStats()
        {
            PlayerPrefs.SetString(StatsDataPrefsKey, JsonConvert.SerializeObject(_data));
        }
    }
}