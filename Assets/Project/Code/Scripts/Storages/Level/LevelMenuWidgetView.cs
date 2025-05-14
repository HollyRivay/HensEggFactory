using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;
using Zenject;

namespace Storages.Level
{
    public sealed class LevelMenuWidgetView : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button button;
        [SerializeField] private TextMeshProUGUI levelNumberText;
        [Space]
        [SerializeField] private GameObject availableWidget;
        [SerializeField] private GameObject lockedWidget;
        
        private LevelData _levelData;
        private SceneLoader _sceneLoader;
        
        private const string GameSceneName = "Game";

        [Inject]
        private void Construct(LevelData levelData, SceneLoader sceneLoader)
        {
            _levelData = levelData;
            _sceneLoader = sceneLoader;
        }

        private void Start()
        {
            int currentIndex = transform.GetSiblingIndex();
            levelNumberText.text = (currentIndex + 1).ToString();

            bool isAvailable = currentIndex <= _levelData.CurrentLevelIndex;
            if (isAvailable)
            {
                availableWidget.SetActive(true);
                lockedWidget.SetActive(false);
                
                button.onClick.AddListener(() =>
                {
                    _levelData.SetSelectedLevelIndex(currentIndex);
                    _sceneLoader.LoadScene(GameSceneName);
                });
            }
            else
            {
                availableWidget.SetActive(false);
                lockedWidget.SetActive(true);

                levelNumberText.alpha = 0.5f;
            }
        }
    }
}