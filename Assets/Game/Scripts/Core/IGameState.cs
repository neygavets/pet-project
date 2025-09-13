namespace Game.Core
{
    /// <summary>
    /// Базовый интерфейс состояния игры
    /// </summary>
    public interface IGameState
    {
        void Enter ();
        void Exit ();
        void Update ();
    }
}