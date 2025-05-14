using System.Collections;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace Game.Money
{
    public sealed class MoneyCoinsFactory : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private MoneyCoin moneyCoinPrefab;
        [Space]
        [SerializeField] private Transform coinsParent;
        [Space]
        [SerializeField] private Transform lowerHeightPoint;
        [SerializeField] private Transform higherHeightPoint;
        [SerializeField] private Transform endMovePoint;

        public int CollectedMoneyAmount { get; private set; }
        
        private DiContainer _diContainer;

        private const float MinMoveTime = 6;
        private const float MaxMoveTime = 13;
        
        private const float ScaleAnimationDuration = 0.2f;

        [Inject]
        private void Construct(DiContainer diContainer)
        {
            _diContainer = diContainer;
        }

        private IEnumerator Start()
        {
            while (true)
            {
                MoneyCoin coinInstance = _diContainer.InstantiatePrefabForComponent<MoneyCoin>(moneyCoinPrefab, coinsParent);
                
                GameObject coinObject = coinInstance.gameObject;
                Transform coinTransform = coinObject.transform;
                coinTransform.localScale = Vector3.one;
                coinTransform.SetSiblingIndex(0);

                Vector3 lowerPointPos = lowerHeightPoint.position;
                coinTransform.position = new Vector3(lowerPointPos.x, 
                    Random.Range(lowerPointPos.y, higherHeightPoint.position.y), lowerPointPos.z);
                
                Vector3 endPositionPos = endMovePoint.position;
                Vector3 destination = new(endPositionPos.x, coinTransform.position.y, endPositionPos.z);
                
                TweenerCore<Vector3, Vector3, VectorOptions> tween = coinTransform.DOMove(destination,
                    Random.Range(MinMoveTime, MaxMoveTime)).SetEase(Ease.Linear);
                
                bool tweenIsCompleted = false;
                tween.OnComplete(() => tweenIsCompleted = true);

                coinInstance.OnClicked += () =>
                {
                    CollectedMoneyAmount += MoneyCoin.MoneyAmount;
                    
                    coinTransform.DOScale(Vector3.zero, ScaleAnimationDuration).OnComplete(() =>
                    {
                        Destroy(coinObject);
                    });
                };
                
                while (!tweenIsCompleted)
                {
                    if (!coinObject)
                        break;
                    
                    tween.timeScale = Time.timeScale;
                    yield return null;
                }
                
                if (coinObject)
                    Destroy(coinObject);
            }
        }
    }
}