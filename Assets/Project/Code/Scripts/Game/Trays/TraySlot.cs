using System;
using Game.Eggs;
using UnityEngine;

namespace Game.Trays
{
    public sealed class TraySlot : MonoBehaviour
    {
        public event Action<Egg> OnSetEgg;
        
        public bool IsOccupied { get; private set; }
        public Sprite AcceptedSprite { get; set; }
        
        public bool TrySet(Egg egg)
        {
            if (IsOccupied)
                return false;
            if (AcceptedSprite && AcceptedSprite != egg.Sprite)
                return false;

            IsOccupied = true;
            AcceptedSprite = egg.Sprite;
            
            OnSetEgg?.Invoke(egg);
            
            return true;
        }
    }
}