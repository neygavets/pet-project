using Game.Domain.Services;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;
using Zenject;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Система обработки ввода игрока
    /// </summary>
    sealed class PlayerInputSystem : IEcsInitSystem, IEcsRunSystem, IEcsPostDestroySystem
    {        
        [Inject] private readonly ICameraService _cameraService;

        private readonly EcsPoolInject<MoveCommand> _moveCommands = default;
        private readonly EcsFilterInject<Inc<NavMeshAgentComponent>> _navMeshAgentsFilter = default;

        private PlayerInput _input;

        public void Init ( IEcsSystems systems )
        {
            _input = new PlayerInput ();
            _input.Enable ();            
        }

        public void PostDestroy ( IEcsSystems systems )
        {
            _input.Player.Disable ();
        }

        public void Run ( IEcsSystems systems )
        {
            // inProgress для того, что бы можно было вести мышкой, не отжимая кнопки
            // Что бы срабатывало только 1 раз, при нажатии, заменить на Click.triggered
            if (_input.Player.Click.inProgress)
            {                
                var clickPoint = _input
                    .Player
                    .Click
                    .ReadValue<Vector2> ();

                var ray = _cameraService
                    .Camera
                    .ScreenPointToRay (clickPoint);

                if (!Physics.Raycast (ray, out var hit))
                {
                    return;
                }

                foreach (int entity in _navMeshAgentsFilter.Value)
                {
                    if (_moveCommands.Value.Has (entity))
                    {
                        _moveCommands
                            .Value
                            .Get (entity)
                            .Target = hit.point;
                    }
                    else
                    {
                        _moveCommands
                            .Value
                            .Add (entity)
                            .Target = hit.point;
                    }
                }                
            }
        }
    }
}