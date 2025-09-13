using Game.Core;
using Game.Domain.GameStates;
using Game.Domain.Services;
using Game.Domain.UI.Views;
using UnityEngine;
using Zenject;

namespace Game.Domain.UI.ViewControllers
{
    /// <summary>
    /// Контроллер и контейнер для всех попапов, относящихся к кор геймплею
    /// </summary>
    public class CorePopups : MonoBehaviour
    {
        [SerializeField] private Transform _root;

        [Inject] private readonly GameStateMachine _gameStateMachine;
        [Inject] private readonly IViewService _viewService;        
        [Inject] private readonly ILocalizationService _localizationService;

        private void Start()
        {
            _viewService
                .GetOrCreate<FinishLevelView> (_root)
                .Setup(
                    _localizationService.Get ("You win!"),
                    _localizationService.Get ("Ok"),
                    () =>
                    {
                        _gameStateMachine.Enter<LoadMetaState> ();
                    });        
        }
    }
}
