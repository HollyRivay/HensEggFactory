using System;
using Sirenix.OdinInspector;
using Sirenix.Utilities;
using TMPro;
using UnityEngine;

namespace Game
{
    public sealed class GameTimer : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private TextMeshProUGUI[] gameTimeAmountTexts;

        public float Timer { get; private set; }

        private void Start()
        {
            UpdateView();
        }

        private void Update()
        {
            Timer += Time.deltaTime;
            UpdateView();
        }

        private void UpdateView()
        {
            TimeSpan timeSpan = TimeSpan.FromSeconds(Timer);
            gameTimeAmountTexts.ForEach(t => t.text = timeSpan.ToString(@"mm\:ss"));
        }
    }
}