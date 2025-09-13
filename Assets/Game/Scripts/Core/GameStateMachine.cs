using Zenject;

namespace Game.Core
{
    /// <summary>
    /// Автомат для управления основными состояниями игры.
    /// </summary>
    public class GameStateMachine : ITickable
    {
        private readonly DiContainer _container;
        private IGameState _currentState;

        public GameStateMachine ( DiContainer container )
        {
            _container = container;
        }

        public void Tick ()
        {
            _currentState.Update ();
        }

        public void Enter<T> () where T : IGameState
        {
            _currentState?.Exit ();
            _currentState = _container.Resolve<T> ();
            _currentState.Enter ();
        }
    }
}