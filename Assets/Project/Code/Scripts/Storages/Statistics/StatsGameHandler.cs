using Game;
using Game.Money;
using Game.Trays;
using JetBrains.Annotations;
using UnityEngine;
using Zenject;

namespace Storages.Statistics
{
    [UsedImplicitly]
    public sealed class StatsGameHandler : IInitializable
    {
        private readonly StatsData _statsData;
        private readonly TrayFactory _trayFactory;
        private readonly GameFinishHandler _gameFinishHandler;
        private readonly GameTimer _gameTimer;
        private readonly MoneyCoinsFactory _moneyCoinsFactory;

        public StatsGameHandler(StatsData statsData, TrayFactory trayFactory, 
            GameFinishHandler gameFinishHandler, GameTimer gameTimer, MoneyCoinsFactory moneyCoinsFactory)
        {
            _statsData = statsData;
            _trayFactory = trayFactory;
            _gameFinishHandler = gameFinishHandler;
            _gameTimer = gameTimer;
            _moneyCoinsFactory = moneyCoinsFactory;
        }
        
        void IInitializable.Initialize()
        {
            _trayFactory.OnSlotOccupied += () =>
            {
                _statsData.SetEggsSortedAmount(_statsData.Data[StatsData.TotalEggsSorted] + 1);
            };
            _gameFinishHandler.OnLose += () =>
            {
                _statsData.SetMistakesAmount(_statsData.Data[StatsData.Mistakes] + 1);
            };
            _gameFinishHandler.OnFinish += () =>
            {
                _statsData.SetTotalTimeAmount(_statsData.Data[StatsData.TotalTime] 
                                              + Mathf.RoundToInt(_gameTimer.Timer));
                _statsData.SetTotalCoinsAmount(_statsData.Data[StatsData.TotalCoins] 
                                               + _moneyCoinsFactory.CollectedMoneyAmount);
            };
        }
    }
}