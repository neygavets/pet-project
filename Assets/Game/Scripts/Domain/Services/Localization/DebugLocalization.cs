using System;
using Zenject;

namespace Game.Domain.Services
{
    /// <summary>
    /// Заглушка локализации
    /// </summary>
    public class DebugLocalization : ILocalizationService, IInitializable
    {
        public event Action<string> OnLoaded;

        public void Initialize ()
        {
            OnLoaded?.Invoke ("EN");
        }

        /// <summary>
        /// В дебаг-версии возвращяет ту же переданную строку
        /// </summary>
        public string Get ( string key, params object[] args )
        {
            return string.Format (key, args);
        }

        public void SetLanguage ( string code )
        {

        }

        public string GetTime ( TimeSpan timeSpan )
        {
            var time = $"{timeSpan.Seconds}s";

            if (timeSpan.Minutes > 0)
            {
                time = $"{timeSpan.Minutes}m, " + time;
            }

            if (timeSpan.Hours > 0)
            {
                time = $"{timeSpan.Hours}h, " + time;
            }

            if (timeSpan.Days > 0)
            {
                time = $"{timeSpan.Days}d, " + time;
            }

            return time;
        }

        public string GetTime ( float seconds )
        {
            var timespan = TimeSpan
                .FromSeconds (seconds);

            return GetTime (timespan);
        }
    }
}
