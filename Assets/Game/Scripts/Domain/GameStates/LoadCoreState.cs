using Game.Core;
using Game.Domain.Services;
using Game.Domain.UI.Views;
using UnityEngine;
using Zenject;

namespace Game.Domain.GameStates
{
    /// <summary>
    /// Состояние загрузки сцены и ресурсов, необходимых для кор геймплея
    /// </summary>
    public class LoadCoreState : IGameState
    {
        private readonly DiContainer _container;
        private readonly GameStateMachine _gameStateMachine;
        private readonly ISceneLoader _sceneLoader;
        private readonly IViewService _viewService;        
        private readonly ILocalizationService _localizationService;        
        private readonly IGameConfigsService _gameDataService;

        private LoadingView _loadingView;

        public LoadCoreState ( 
            DiContainer container,
            GameStateMachine gameSM,
            ISceneLoader sceneLoader,
            IViewService viewService,
            ILocalizationService localizationService,
            IGameConfigsService gameDataService )
        {
            _container = container;
            _gameStateMachine = gameSM;
            _sceneLoader = sceneLoader;
            _viewService = viewService;
            _localizationService = localizationService;
            _gameDataService = gameDataService;
        }

        public void Enter ()
        {
            Debug.Log ("|LoadCoreState| Enter");

            _loadingView =
                _viewService.Get<LoadingView> ();

            _loadingView
                .WithBackground ()
                .Show ();

            var sceneLoadHint =
                _localizationService.Get ("Loading core game scene");

            _loadingView.SetHint (sceneLoadHint);

            var sceneAsset = _gameDataService
                .GetCurrentCoreLevel ()
                .Level;

            _sceneLoader.LoadScene (
                sceneAsset,
                () => _gameStateMachine.Enter<CoreState> ());
        }

        public void Exit ()
        {
            Debug.Log ("|LoadCoreState| Exit");
            _loadingView.Hide ();
        }

        public void Update ()
        {
            _loadingView.SetProgress (_sceneLoader.CurrentLoadProgress);
        }
    }
}