using Game.Domain.Data;

namespace Game.Domain.Services
{
    /// <summary>
    /// Сервис сохранения и загрузки игровых данных
    /// </summary>
    public interface ISaveLoadService
    {
        /// <summary>
        /// Существют ли сделанные ранее сохранения
        /// </summary>
        public bool HasSave { get; }

        /// <summary>
        /// Сохранить данные профиля
        /// </summary>
        public void SaveGame ( ProfileData profileData );

        /// <summary>
        /// Загрузить данные профиля
        /// </summary>
        public ProfileData LoadGame ();
    }
}
