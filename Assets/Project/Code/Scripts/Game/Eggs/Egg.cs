using DG.Tweening;
using Game.Trays;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Zenject;

namespace Game.Eggs
{
    public sealed class Egg : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [Title("References")]
        [SerializeField] private Image image;

        public Sprite Sprite => image.sprite;
        
        public bool IsOccupied { get; private set; }

        private Transform _initialParent;
        
        private TrayFactory _trayFactory;

        private bool _isDown;

        private const float SnapDistanceThreshold = 90;
        
        private const float ScaleForTray = 0.5f;
        private const float ScaleAnimationDuration = 0.2f;

        [Inject]
        private void Construct(TrayFactory trayFactory)
        {
            _trayFactory = trayFactory;
        }

        private void Start()
        {
            _initialParent = transform.parent;

            transform.localScale = Vector3.zero;
            transform.DOScale(Vector3.one, ScaleAnimationDuration);
        }

        private void Update()
        {
            if (IsOccupied || !_isDown || Input.touchCount == 0)
                return;
            
            Touch touch = Input.GetTouch(0);
            transform.position = new Vector3(touch.position.x, touch.position.y, 0);
        }

        void IPointerDownHandler.OnPointerDown(PointerEventData eventData)
        {
            if (IsOccupied)
                return;
            
            transform.SetParent(_initialParent.parent, true);
            
            transform.DOKill();
            transform.DOScale(Vector3.one * ScaleForTray, ScaleAnimationDuration);
            
            _isDown = true;
        }

        void IPointerUpHandler.OnPointerUp(PointerEventData eventData)
        {
            if (IsOccupied)
                return;
            
            transform.SetParent(_initialParent, true);
            
            transform.localScale = Vector3.one;
            
            _isDown = false;

            if (!_trayFactory.CurrentTray || _trayFactory.CurrentTray.Slots == null)
                return;

            float minDistance = Mathf.Infinity;
            TraySlot minDistanceSlot = null;
            
            foreach (TraySlot traySlot in _trayFactory.CurrentTray.Slots)
            {
                float distance = (traySlot.transform.position - transform.position).magnitude;
                if (distance < minDistance && distance < SnapDistanceThreshold)
                {
                    minDistance = distance;
                    minDistanceSlot = traySlot;
                }
            }

            if (minDistanceSlot && minDistanceSlot.TrySet(this))
            {
                transform.SetParent(minDistanceSlot.transform, true);
                
                transform.localPosition = Vector3.zero;
                transform.localScale = Vector3.one * ScaleForTray;
                
                IsOccupied = true;
            }
        }

        public void SetSprite(Sprite sprite)
        {
            image.sprite = sprite;
        }

        public bool TrySnapToSlot(TraySlot traySlot)
        {
            if (!traySlot.TrySet(this))
                return false;
            
            transform.SetParent(traySlot.transform, true);
            
            transform.localPosition = Vector3.zero;
            transform.localScale = Vector3.one * ScaleForTray;
            
            IsOccupied = true;

            return true;
        }
    }
}