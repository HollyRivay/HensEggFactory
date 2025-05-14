using System.Collections;
using System.Collections.Generic;
using Audio;
using Game.Eggs;
using Game.Trays;
using Sirenix.OdinInspector;
using Storages.Abilities;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Abilities
{
    public sealed class AbilitiesHandler : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button magneticButton;
        [SerializeField] private Button timeButton;
        [SerializeField] private Button clearButton;
        
        private AbilitiesData _abilitiesData;
        private TrayFactory _trayFactory;
        private TimeController _timeController;
        private AudioSoundsHolder _audioSoundsHolder;

        private Coroutine _abilityTimeRoutine;

        private const float AbilityTimeTimeScale = 0.25f;
        private const float AbilityTimeDuration = 6;

        [Inject]
        private void Construct(AbilitiesData abilitiesData, TrayFactory trayFactory, 
            TimeController timeController, AudioSoundsHolder audioSoundsHolder)
        {
            _abilitiesData = abilitiesData;
            _trayFactory = trayFactory;
            _timeController = timeController;
            _audioSoundsHolder = audioSoundsHolder;
        }
        
        private void Start()
        {
            magneticButton.onClick.AddListener(() =>
            {
                if (_abilitiesData.Data[AbilitiesData.Magnetic] <= 0)
                    return;

                Tray tray = _trayFactory.CurrentTray;
                if (!tray || !tray.AcceptedSprite || tray.IsOccupied)
                    return;

                Sprite acceptedSprite = tray.AcceptedSprite;
                List<Egg> sameEggs = new();

                Egg[] allEggs = FindObjectsByType<Egg>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (Egg egg in allEggs)
                {
                    if (egg.Sprite == acceptedSprite && !egg.IsOccupied)
                        sameEggs.Add(egg);
                }

                if (sameEggs.Count == 0)
                    return;

                bool noOneNotSnapped = true;
                
                List<TraySlot> emptySlots = tray.GetEmptySlots();
                int emptyAmount = tray.GetEmptyAmount();
                
                for (int i = 0; i < emptyAmount; i++)
                {
                    if (i < sameEggs.Count)
                    {
                        if (sameEggs[i].TrySnapToSlot(emptySlots[i]))
                            noOneNotSnapped = false;
                    }
                }

                if (noOneNotSnapped)
                {
                    return;
                }
                
                _abilitiesData.SetMagneticAmount(_abilitiesData.Data[AbilitiesData.Magnetic] - 1);
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.MagnetSound);
            });
            
            timeButton.onClick.AddListener(() =>
            {
                if (_abilitiesData.Data[AbilitiesData.Time] <= 0 || _abilityTimeRoutine != null)
                    return;

                _abilityTimeRoutine = StartCoroutine(ApplyAbilityTimeRoutine());
                _abilitiesData.SetTimeAmount(_abilitiesData.Data[AbilitiesData.Time] - 1);
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.TimeSound);
            });
            
            clearButton.onClick.AddListener(() =>
            {
                if (_abilitiesData.Data[AbilitiesData.Clear] <= 0)
                    return;
                
                Egg[] allEggs = FindObjectsByType<Egg>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
                foreach (Egg egg in allEggs)
                {
                    if (!egg.IsOccupied)
                        Destroy(egg.gameObject);
                }
                
                _abilitiesData.SetClearAmount(_abilitiesData.Data[AbilitiesData.Clear] - 1);
                _audioSoundsHolder.PlaySound(_audioSoundsHolder.ClearSound);
            });
        }

        private IEnumerator ApplyAbilityTimeRoutine()
        {
            _timeController.SetAbilityTimeScale(AbilityTimeTimeScale);
            yield return new WaitForSecondsRealtime(AbilityTimeDuration);
            _timeController.SetAbilityTimeScale(1);

            _abilityTimeRoutine = null;
        }
    }
}