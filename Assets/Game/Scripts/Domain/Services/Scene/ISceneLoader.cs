using System;
using UnityEngine.SceneManagement;

namespace Game.Domain.Services
{
    /// <summary>
    /// Загрузчик сцен
    /// </summary>
    public interface ISceneLoader
    {
        /// <summary>
        /// Прогресс текущей загрузки сцены
        /// </summary>
        float CurrentLoadProgress { get; }

        /// <summary>
        /// Загрузить сцену
        /// </summary>
        /// <param name="key">Ключ загрузки адресуемого ассета сцены. Может быть строкой или ссылкой на ассет.</param>
        /// <param name="onLoaded">Ивент, срабатываемый после полной загрузки сцены.</param>
        /// <param name="loadSceneMode">Режим загрузки сцены.</param>
        void LoadScene ( object key, Action onLoaded = null, LoadSceneMode loadSceneMode = LoadSceneMode.Single );
    }
}