using Game.Core;
using Game.Domain.Services;
using Game.Utility;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Game.Domain.GameStates
{
    /// <summary>
    /// Состояние активного мета геймплея
    /// </summary>
    public class MetaState : IGameState
    {
        private readonly ISceneUIService _uiService;
        private readonly AssetReference _sceneRootUI;

        private DiContainer _container;

        public MetaState (
            DiContainer container,
            ISceneUIService uiService,
            AssetReference sceneRootUI )
        {
            _container = container;
            _uiService = uiService;
            _sceneRootUI = sceneRootUI;
        }

        public void Enter ()
        {
            Debug.Log ("|MetaState| Enter");

            using var loadOp = new AssetLoadOperation<GameObject> ()
                .Load (_sceneRootUI);

            var sceneUIPrefab = loadOp.Result;

            var sceneUI = _container
                .InstantiatePrefab (sceneUIPrefab);

            _uiService.Clean ();
            _uiService.Attach (sceneUI.transform);
        }

        public void Exit ()
        {
            Debug.Log ("|MetaState| Exit");
        }

        public void Update ()
        {
        }
    }
}