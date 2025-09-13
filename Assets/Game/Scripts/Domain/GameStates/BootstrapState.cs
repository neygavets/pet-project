using Cysharp.Threading.Tasks;
using Game.Core;
using Game.Domain.Services;
using Game.Domain.UI.Views;
using Game.Utility;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Domain.GameStates
{
    /// <summary>
    /// Состояние инициализации игры
    /// </summary>
    public class BootstrapState : IGameState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly IViewService _viewService;        
        private readonly ILocalizationService _localizationService;
        private readonly ISceneUIService _uiService;
        private readonly AssetReference _sceneUI;

        private LoadingView _loadingView;

        public BootstrapState (
            GameStateMachine gameSM,
            IViewService viewService,
            ILocalizationService localizationService,
            ISceneUIService uiService,
            AssetReference sceneUI )
        {
            _gameStateMachine = gameSM;
            _viewService = viewService;
            _localizationService = localizationService;
            _uiService = uiService;
            _sceneUI = sceneUI;
        }

        public void Enter ()
        {
            using var loadOp = new AssetLoadOperation<GameObject> ()
                .Load (_sceneUI);

            _uiService
                .Instantiate (loadOp.Result);

            _loadingView = _viewService.Get<LoadingView> ();
            _loadingView.Show ();

            //TODO: Загрузка удаленных ресурсов
            EmulateAssetLoad ()
                .ContinueWith (() =>
                {
                    // сейчас просто грузим мету, потом нужно будет проверять первый запуск и запускать FTUE
                    _gameStateMachine.Enter<LoadMetaState> ();
                })
                .Forget();
        }

        public void Exit ()
        {
            _loadingView.Hide ();
        }

        public void Update ()
        {
        }

        private async UniTask EmulateAssetLoad ()
        {
            try
            {
                for (int i = 0; i <= 10; i++)
                {
                    _loadingView.SetProgress (0.1f * i);
                    var hint = _localizationService.Get ("Load {0} asset..", i+1);
                    _loadingView.SetHint (hint);
                    await UniTask.Delay (100);
                }
            }
            catch (OperationCanceledException)
            {
                Debug.LogWarning ("|BootstrapState| LoadScene cancelled");
            }
        }
    }
}