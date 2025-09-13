using Game.Domain.UI.Views;
using UnityEngine;
using Zenject;

namespace Game.Domain.Services
{
    public class SceneUIService : ISceneUIService, IInitializable
    {
        private readonly DiContainer _container;
        private readonly IViewService _viewService;

        private Transform _sceneRootUI;

        public SceneUIService ( DiContainer container, IViewService viewService )
        {
            _container = container;
            _viewService = viewService;
        }

        public void Initialize ()
        {
            var uiRootView = _viewService
                .GetOrCreate<UIRootView> (null);

            Object.DontDestroyOnLoad (uiRootView);
            uiRootView.Setup ();

            _sceneRootUI = uiRootView.SceneRootUI;
        }

        public void Clean ()
        {
            for (int i = 0; i < _sceneRootUI.childCount; i++)
            {
                var child = _sceneRootUI
                    .GetChild (i)
                    .gameObject;

                Object.Destroy (child);
            }
        }

        public void Instantiate ( GameObject prefab )
        {
            _container
                .InstantiatePrefab (prefab, _sceneRootUI);
        }

        public void Attach ( Transform transform )
        {
            transform
                .SetParent (_sceneRootUI, true);
        }
    }
}
