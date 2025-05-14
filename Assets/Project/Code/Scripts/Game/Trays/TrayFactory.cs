using System;
using System.Collections;
using Audio;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.OdinInspector;
using Storages.Level;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Game.Trays
{
    public sealed class TrayFactory : MonoBehaviour
    {
        public event Action OnSlotOccupied;
        public event Action<bool> OnTrayIsEndMove;
        
        [Title("References")]
        [SerializeField] private Tray trayPrefab;
        [SerializeField] private Sprite[] traySprites;
        [Space]
        [SerializeField] private Transform trayParent;
        [SerializeField] private Transform trayStartMovePoint;
        [SerializeField] private Transform trayEndMovePoint;

        [Title("Settings")]
        [SerializeField] private AnimationCurve moveDurationByLevelIndex;
        
        public Tray CurrentTray { get; private set; }
        
        private DiContainer _diContainer;
        private LevelData _levelData;
        private AudioSoundsHolder _audioSoundsHolder;

        [Inject]
        private void Construct(DiContainer diContainer, LevelData levelData, AudioSoundsHolder audioSoundsHolder)
        {
            _diContainer = diContainer;
            _levelData = levelData;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private IEnumerator Start()
        {
            float moveDuration = moveDurationByLevelIndex.Evaluate(_levelData.SelectedLevelIndex);
            
            while (true)
            {
                if (!enabled)
                    break;
                
                CurrentTray = _diContainer.InstantiatePrefabForComponent<Tray>(trayPrefab, 
                    trayStartMovePoint.position, trayPrefab.transform.rotation, trayParent);
                CurrentTray.transform.localScale = Vector3.one;
                CurrentTray.SetSprite(traySprites[Random.Range(0, traySprites.Length)]);

                CurrentTray.OnSlotOccupied += () =>
                {
                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.EggPlaceSound);
                    OnSlotOccupied?.Invoke();
                };

                TweenerCore<Vector3, Vector3, VectorOptions> tween = CurrentTray.transform.DOMove
                    (trayEndMovePoint.position, moveDuration).SetEase(Ease.Linear);
                tween.timeScale = Time.timeScale;
                bool tweenIsCompleted = false;
                tween.OnComplete(() => tweenIsCompleted = true);
                
                while (!tweenIsCompleted)
                {
                    tween.timeScale = Time.timeScale;
                    yield return null;
                }

                OnTrayIsEndMove?.Invoke(CurrentTray.IsOccupied);
                
                Destroy(CurrentTray.gameObject);
            }
        }
    }
}