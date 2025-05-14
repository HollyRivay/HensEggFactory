using System;
using System.Collections.Generic;
using Extensions;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

namespace Storages.Abilities
{
    [UsedImplicitly]
    public sealed class AbilitiesData
    {
        public event Action OnAbilitiesAmountChanged;
        
        public const string Magnetic = "Magnetic";
        public const string Time = "Time";
        public const string Clear = "Clear";

        public IReadOnlyDictionary<string, int> Data => _data;
        
        private readonly Dictionary<string, int> _data = new()
        {
            { Magnetic, 5 },
            { Time, 5 },
            { Clear, 5 }
        };

        private const string AbilitiesDataPrefsKey = "Abilities";

        public AbilitiesData()
        {
            _data = PlayerPrefsExtensions.GetDeserializedSavedValue(AbilitiesDataPrefsKey, _data);
        }

        public void SetMagneticAmount(int amount)
        {
            _data[Magnetic] = amount < 0 ? 0 : amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetTimeAmount(int amount)
        {
            _data[Time] = amount < 0 ? 0 : amount;
            InvokeChangedEventAndSaveStats();
        }

        public void SetClearAmount(int amount)
        {
            _data[Clear] = amount < 0 ? 0 : amount;
            InvokeChangedEventAndSaveStats();
        }

        private void InvokeChangedEventAndSaveStats()
        {
            OnAbilitiesAmountChanged?.Invoke();
            SaveStats();
        }

        private void SaveStats()
        {
            PlayerPrefs.SetString(AbilitiesDataPrefsKey, JsonConvert.SerializeObject(_data));
        }
    }
}