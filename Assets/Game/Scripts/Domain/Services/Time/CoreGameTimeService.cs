using UnityEngine;
using Zenject;

namespace Game.Domain.Services
{
    public class CoreGameTimeService : IInitializable, ITickable, ICoreGameTimeService
    {
        public bool IsPaused { get; set; }

        private readonly IGameConfigsService _gameDataService;
        private readonly IProfileService _profileService;

        private float _timeScale;

        public CoreGameTimeService (
            IGameConfigsService gameDataService,
            IProfileService profileService )
        {
            _gameDataService = gameDataService;
            _profileService = profileService;
        }

        public void Initialize ()
        {
            _timeScale = _gameDataService
                .Config
                .CoreGameTimeScale;

            IsPaused = false;
        }

        public void Tick ()
        {
            if (IsPaused)
            {
                return;
            }

            var gameDeltaTime = Time.deltaTime * _timeScale;

            _profileService
                .Profile
                .CoreGameData
                .SecondsPassed += gameDeltaTime;
        }
    }
}
