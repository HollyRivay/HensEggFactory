using System;
using JetBrains.Annotations;
using UnityEngine;
using Zenject;

namespace Game
{
    [UsedImplicitly]
    public sealed class TimeController : IInitializable, IDisposable
    {
        private float _timeScale = 1;
        private float _abilityTimeScale = 1;
        
        void IInitializable.Initialize()
        {
            Time.timeScale = 1;
        }

        void IDisposable.Dispose()
        {
            Time.timeScale = 1;
        }

        public void SetTimeScale(float timeScale)
        {
            _timeScale = timeScale;
            UpdateTimeScale();
        }

        public void SetAbilityTimeScale(float timeScale)
        {
            _abilityTimeScale = timeScale;
            UpdateTimeScale();
        }

        private void UpdateTimeScale()
        {
            Time.timeScale = _timeScale * _abilityTimeScale;
        }
    }
}