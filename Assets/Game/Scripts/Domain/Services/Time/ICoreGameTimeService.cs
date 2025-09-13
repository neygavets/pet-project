namespace Game.Domain.Services
{
    /// <summary>
    /// Управление игровым временем в кор геймплее
    /// </summary>
    public interface ICoreGameTimeService
    {
        /// <summary>
        /// Игра на паузе
        /// </summary>
        public bool IsPaused { get; set; }
    }
}
