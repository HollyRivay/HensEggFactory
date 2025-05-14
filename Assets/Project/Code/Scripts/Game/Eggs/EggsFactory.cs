using System.Collections.Generic;
using Audio;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using Random = UnityEngine.Random;

namespace Game.Eggs
{
    public sealed class EggsFactory : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button spawnEggButton;
        [Space]
        [SerializeField] private Egg eggPrefab;
        [SerializeField] private Sprite[] eggSprites;
        [SerializeField] private Transform[] eggParents;

        private DiContainer _diContainer;
        private AudioSoundsHolder _audioSoundsHolder;

        private readonly Sprite[] _randomEggSprites = new Sprite[RandomEggsSprites];

        private const int RandomEggsSprites = 2;
        private const int MaxEggsPerContainerAmount = 6;

        [Inject]
        private void Construct(DiContainer diContainer, AudioSoundsHolder audioSoundsHolder)
        {
            _diContainer = diContainer;
            _audioSoundsHolder = audioSoundsHolder;
        }

        private void Start()
        {
            List<Sprite> eggsSprites = new();
            foreach (Sprite eggSprite in eggSprites)
            {
                eggsSprites.Add(eggSprite);
            }

            for (int i = 0; i < RandomEggsSprites; i++)
            {
                int randomIndex = Random.Range(0, eggsSprites.Count);
                _randomEggSprites[i] = eggsSprites[randomIndex];
                
                eggsSprites.RemoveAt(randomIndex);
            }
            
            spawnEggButton.onClick.AddListener(() =>
            {
                for (int i = 0; i < eggParents.Length; i++)
                {
                    if (eggParents[i].childCount >= MaxEggsPerContainerAmount)
                        continue;
                    
                    Egg egg = _diContainer.InstantiatePrefabForComponent<Egg>(eggPrefab, eggParents[i]);
                    egg.transform.localScale = Vector3.one;
                    egg.SetSprite(_randomEggSprites[Random.Range(0, _randomEggSprites.Length)]);

                    _audioSoundsHolder.PlaySound(_audioSoundsHolder.SpawnEggSound);
                    break;
                }
            });
        }
    }
}