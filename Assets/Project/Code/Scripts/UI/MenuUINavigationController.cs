using Extensions;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class MenuUINavigationController : MonoBehaviour
    {
        [Title("References")]
        [SerializeField] private Button openLevelsScreenButton;
        [SerializeField] private Transform levelsScreen;
        [SerializeField] private Button closeLevelsScreenButton;
        [Space]
        [SerializeField] private Button openShopScreenButton;
        [SerializeField] private Transform shopScreen;
        [SerializeField] private Button closeShopScreenButton;
        [Space]
        [SerializeField] private Button openSettingsScreenButton;
        [SerializeField] private Transform settingsScreen;
        [SerializeField] private Button closeSettingsScreenButton;
        [Space]
        [SerializeField] private Button openStatsScreenButton;
        [SerializeField] private Transform statsScreen;
        [SerializeField] private Button closeStatsScreenButton;
        [Space]
        [SerializeField] private Button openInfoScreenButton;
        [SerializeField] private Transform infoScreen;
        [SerializeField] private Button closeInfoScreenButton;
        [Space]
        [SerializeField] private Button openPrivacyPolicyButton;
        [SerializeField] private Transform privacyPolicy;
        [SerializeField] private Button closePrivacyPolicyButton;
        [Space]
        [SerializeField] private Button openTermsOfUseButton;
        [SerializeField] private Transform termsOfUse;
        [SerializeField] private Button closeTermsOfUseButton;

        private void Start()
        {
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openLevelsScreenButton, 
                levelsScreen, closeLevelsScreenButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openShopScreenButton, 
                shopScreen, closeShopScreenButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openSettingsScreenButton, 
                settingsScreen, closeSettingsScreenButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openStatsScreenButton, 
                statsScreen, closeStatsScreenButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openInfoScreenButton, 
                infoScreen, closeInfoScreenButton);
            
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openPrivacyPolicyButton, 
                privacyPolicy, closePrivacyPolicyButton);
            UIExtensions.HandleButtonClickForOpenAndCloseScreen(openTermsOfUseButton, 
                termsOfUse, closeTermsOfUseButton);
        }
    }
}