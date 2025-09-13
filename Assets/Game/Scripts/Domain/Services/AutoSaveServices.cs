using UnityEngine;
using Zenject;

namespace Game.Domain.Services
{
    /// <summary>
    /// Автосохранение состояния игры при вероятном завершении работы приложения
    /// </summary>
    public class AutoSaveServices : MonoBehaviour
    {
        [Inject] private readonly IProfileService _profileService;

        private const float MIN_AUTOSAVE_PERIOD = 10.0f;

        private float _cooldown;
        private bool _allowSave;

        private void Awake ()
        {
            DontDestroyOnLoad (gameObject);
            _allowSave = true;
            _cooldown = MIN_AUTOSAVE_PERIOD;
        }

#if !UNITY_EDITOR
        private void OnApplicationPause ( bool pauseStatus )
        {
            if (!pauseStatus || !_allowSave)
            {
                return;
            }                

            _profileService.Save ();
            ResetSaveCooldown ();
        }

        void OnApplicationFocus ( bool hasFocus )
        {
            if (hasFocus || !_allowSave)
            {
                return;
            }

            _profileService.Save ();
            ResetSaveCooldown ();
        }
#endif

        private void OnApplicationQuit ()
        {
            if (!_allowSave)
            {
                return;
            }

            _profileService.Save ();
        }

        private void Update ()
        {
            if (_allowSave)
            {
                return;
            }

            _cooldown += Time.deltaTime;

            if (_cooldown >= MIN_AUTOSAVE_PERIOD)
            {
                _allowSave = true;
            }
        }

        private void ResetSaveCooldown ()
        {
            _cooldown = 0.0f;
            _allowSave = false;
        }
    }
}