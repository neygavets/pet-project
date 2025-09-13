using System;

namespace Game.Domain.Services
{
    /// <summary>
    /// Сервис локализации
    /// </summary>
    public interface ILocalizationService
    {
        /// <summary>
        /// Локализация загружена и готова к использованию
        /// </summary>
        event Action<string> OnLoaded;

        /// <summary>
        /// Установить текущий язык локализации
        /// </summary>
        /// <param name="code">Кодовое обозначение языка: ru,en,de,es,fr...</param>
        void SetLanguage ( string code );

        /// <summary>
        /// Получить локализованную строку
        /// </summary>
        /// <param name="key">Ключ локализации</param>
        /// <param name="args">Массив аргументов, используемых внутри локализуемой строки</param>
        string Get ( string key, params object[] args );

        /// <summary>
        /// Получить локализованную строку даты/времени
        /// </summary>
        string GetTime (TimeSpan timeSpan);

        /// <summary>
        /// Получить локализованную строку даты/времени из количества секунд
        /// </summary>
        string GetTime (float seconds);
    }
}
