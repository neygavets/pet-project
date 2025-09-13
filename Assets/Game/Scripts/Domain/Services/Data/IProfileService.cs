using Game.Domain.Data;

namespace Game.Domain.Services
{
    /// <summary>
    /// Доступ к сохраняемым данным профиля
    /// </summary>
    public interface IProfileService
    {
        /// <summary>
        /// Данные профиля
        /// </summary>
        ProfileData Profile { get; }

        /// <summary>
        /// Сохранить данные профиля
        /// </summary>
        void Save ();
    }
}