using Game.Core;
using Game.Domain.Services;
using UnityEngine;
using Zenject;

namespace Game.Domain.UI.Views
{
    /// <summary>
    /// Корневой контейнер пользовательского интерфейса
    /// </summary>
    public class UIRootView : MonoBehaviour, IView
    {
        public Transform SceneRootUI => _sceneRoot;
        public Transform GlobalRootUI => _globalRoot;

        [SerializeField] private Transform _globalRoot;
        [SerializeField] private Transform _sceneRoot;
        [SerializeField] private LoadingView _loadingView;

        [Inject] private readonly IViewService _viewService;

        public void Setup ()
        {
            _viewService.TryAdd (_loadingView);
            _loadingView.Setup ();
        }

        public void Hide () { }        

        public void Show () { }

        private void OnDestroy ()
        {
            _viewService?.Remove (_loadingView);
            _viewService?.Remove (this);
        }
    }
}
