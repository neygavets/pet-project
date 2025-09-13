using UnityEngine;

namespace Game.Domain.Services
{
    /// <summary>
    /// Сервис для доступа и управления камерами на текущей сцене
    /// </summary>
    public interface ICameraService
    {
        /// <summary>
        /// Активная камера
        /// </summary>
        public Camera Camera { get; }

        /// <summary>
        /// Возвращает позицию для камеры, в которой цель будет в середине экрана.
        /// Учитывает геометрические ограничения текущего уровня на сцене.
        /// </summary>
        Vector3 GetCameraPositionTo ( Vector3 target );

        /// <summary>
        /// Устанавливает камеру в позицию, в которой цель будет в середине экрана.
        /// Учитывает геометрические ограничения текущего уровня на сцене.
        /// </summary>
        void SetCameraPositionTo ( Vector3 target );
    }
}