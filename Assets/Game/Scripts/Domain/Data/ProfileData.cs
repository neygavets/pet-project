using System;

namespace Game.Domain.Data
{
    /// <summary>
    /// Профиль игрока, в котором хранятся все сохраняемые данные текущей игры
    /// </summary>
    [Serializable]
    public class ProfileData
    {
        public MetaGameData MetaGameData;
        public CoreGameData CoreGameData;
    }
}
