using UnityEngine;

namespace Game.Domain.Services
{
    /// <summary>
    /// Управление интерфейсом сцены
    /// </summary>
    public interface ISceneUIService
    {
        /// <summary>
        /// Создать экземпляр элемента интерфейса из префаба
        /// </summary>
        void Instantiate ( GameObject prefab );

        /// <summary>
        /// Присоединить Transform к корневому объекту интерфейса сцены
        /// </summary>
        void Attach ( Transform transform );

        /// <summary>
        /// Очистить корневой объект интерфейса сцены от всех дочерних объектов
        /// </summary>
        void Clean ();
    }
}
