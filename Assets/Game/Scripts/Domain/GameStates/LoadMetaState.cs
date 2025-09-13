using Game.Core;
using Game.Domain.Services;
using Game.Domain.UI.Views;
using UnityEngine;

namespace Game.Domain.GameStates
{
    /// <summary>
    /// Состояние загрузки сцены и ресурсов, необходимых для меты
    /// </summary>
    public class LoadMetaState : IGameState
    {
        private readonly GameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly IViewService _viewService;
        private readonly ILocalizationService _localizationService;
        private readonly IGameConfigsService _gameDataService;

        private LoadingView _loadingView;

        public LoadMetaState ( 
            GameStateMachine gameSM,
            ISceneLoader sceneLoader,
            IViewService viewService,
            ILocalizationService localizationService,
            ISceneUIService uiService,
            IGameConfigsService gameDataService )
        {
            _gameStateMachine = gameSM;
            _sceneLoader = sceneLoader;
            _viewService = viewService;
            _localizationService = localizationService;
            _gameDataService = gameDataService;
        }

        public void Enter ()
        {
            Debug.Log ("|LoadMetaState| Enter");

            _loadingView = 
                _viewService.Get<LoadingView> ();

            _loadingView
                .WithBackground()
                .Show ();

            var sceneLoadHint = 
                _localizationService.Get ("Loading meta game scene");

            _loadingView
                .SetHint (sceneLoadHint);

            var sceneAsset = _gameDataService
                .Config
                .MetaGameScene;

            _sceneLoader.LoadScene (
                sceneAsset,
                () => _gameStateMachine.Enter<MetaState> ());
        }

        public void Exit ()
        {
            Debug.Log ("|LoadMetaState| Exit");
            _loadingView.Hide ();
        }

        public void Update ()
        {
            _loadingView
                .SetProgress (_sceneLoader.CurrentLoadProgress);
        }
    }
}