using Game.Core;
using Game.Domain.GameStates;
using Game.Domain.Services;
using Game.Domain.UI.Views;
using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace Game.Domain.UI.ViewControllers
{
    /// <summary>
    /// Контроллер HUD в сцене кор геймплея
    /// </summary>
    public class CoreHUD : MonoBehaviour
    {
        [SerializeField] private Button _goToMetaButton;
        [SerializeField] private TimerView _timer;

        [Inject] private readonly GameStateMachine _gameStateMachine;
        [Inject] private readonly IProfileService _profileService;

        private void Start ()
        {
            _goToMetaButton
                .onClick
                .AddListener (() =>
                {
                    _gameStateMachine
                        .Enter<LoadMetaState> ();
                });
        }

        private void Update ()
        {
            var sec = _profileService
                .Profile
                .CoreGameData
                .SecondsPassed;

            var timeText = TimeSpan
                .FromSeconds (sec)
                .ToString (@"hh\:mm\:ss");

            _timer.SetTime (timeText);
        }

        private void OnDestroy ()
        {
            _goToMetaButton
                .onClick
                .RemoveAllListeners ();
        }
    }
}