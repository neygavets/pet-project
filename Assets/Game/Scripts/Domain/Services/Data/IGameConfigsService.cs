using Game.Domain.Configs;

namespace Game.Domain.Services
{
    /// <summary>
    /// Доступ к конфигам игры
    /// </summary>
    public interface IGameConfigsService
    {
        /// <summary>
        /// Основной конфиг игры
        /// </summary>
        GameConfig Config { get; }

        /// <summary>
        /// Конфиг текущего уровня кор геймплея
        /// </summary>
        CoreGameplayLevelConfig GetCurrentCoreLevel ();
    }
}