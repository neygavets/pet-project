using Game.Core;
using Game.Domain.GameStates;
using Game.Domain.Services;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Domain.UI.ViewControllers
{
    /// <summary>
    /// Контроллер главного меню в сцене меты
    /// </summary>
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private Button _continueGameButton;
        [SerializeField] private Button _newGameButton;
        [SerializeField] private TMP_Text _bestScoreText;

        [Inject] private GameStateMachine _gameStateMachine;
        [Inject] private IProfileService _profileService;
        [Inject] private ILocalizationService _localizationService;

        private void Start ()
        {
            var bestTime = _profileService
                .Profile
                .MetaGameData
                .BestTime;

            _bestScoreText.text = _localizationService.Get (
                "Best time: {0}",
                _localizationService.GetTime (bestTime));

            var coreData = _profileService
                .Profile
                .CoreGameData;

            _continueGameButton.interactable =
                coreData.SecondsPassed > 0 && !coreData.LevelComplete;

            _continueGameButton.onClick.AddListener (() =>
            {
                _gameStateMachine
                    .Enter<LoadCoreState> ();
            });

            _newGameButton.onClick.AddListener (() =>
            {
                _profileService
                    .Profile
                    .CoreGameData = new ();

                _gameStateMachine
                    .Enter<LoadCoreState> ();
            });
        }

        private void OnDestroy ()
        {
            _continueGameButton
                .onClick
                .RemoveAllListeners ();

            _newGameButton
                .onClick
                .RemoveAllListeners ();            
        }
    }
}