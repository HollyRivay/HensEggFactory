using System.Collections;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace UI
{
    public sealed class LoadingTextAnimationController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Transform loadingTextWidget;
        [Space]
        [SerializeField] private Transform startMovePoint;
        [SerializeField] private Transform endMovePoint;

        private const float AnimationDuration = 10;
        
        private IEnumerator Start()
        {
            loadingTextWidget.position = startMovePoint.position;
            
            while (true)
            {
                yield return loadingTextWidget.DOMove(endMovePoint.position, 
                    AnimationDuration).SetEase(Ease.Linear).WaitForCompletion();
                
                loadingTextWidget.position = startMovePoint.position;
            }
        }
    }
}