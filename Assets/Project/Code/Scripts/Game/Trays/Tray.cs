using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Trays
{
    public sealed class Tray : MonoBehaviour
    {
        public event Action OnSlotOccupied;
        
        [Title("References")]
        [SerializeField] private Image image;
        
        public bool IsOccupied { get; private set; }
        public Sprite AcceptedSprite { get; private set; }
        
        public TraySlot[] Slots { get; private set; }
        
        private void Start()
        {
            Slots = GetComponentsInChildren<TraySlot>();

            foreach (TraySlot slot in Slots)
            {
                slot.OnSetEgg += egg =>
                {
                    IsOccupied = true;
                    AcceptedSprite = egg.Sprite;
                    
                    foreach (TraySlot traySlot in Slots)
                    {
                        traySlot.AcceptedSprite = AcceptedSprite;
                        if (!traySlot.IsOccupied)
                            IsOccupied = false;
                    }
                    
                    OnSlotOccupied?.Invoke();
                };
            }
        }

        public void SetSprite(Sprite sprite)
        {
            image.sprite = sprite;
        }

        public int GetEmptyAmount()
        {
            int emptyAmount = 0;
            foreach (TraySlot slot in Slots)
            {
                if (!slot.IsOccupied)
                    emptyAmount++;
            }
            
            return emptyAmount;
        }

        public List<TraySlot> GetEmptySlots()
        {
            List<TraySlot> emptySlots = new();
            foreach (TraySlot slot in Slots)
            {
                if (!slot.IsOccupied)
                    emptySlots.Add(slot);
            }
            
            return emptySlots;
        }
    }
}