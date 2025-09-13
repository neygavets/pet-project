using Game.Domain.Services;
using Game.Domain.UI.Views;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Zenject;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Система, отслеживающая прогресс прохождения уровня
    /// </summary>
    sealed class ProgressSystem : IEcsRunSystem
    {
        [Inject] private readonly IViewService _viewService;
        [Inject] private readonly ICoreGameTimeService _coreGameTimeService;
        [Inject] private readonly IProfileService _profileService;
        [Inject] private readonly ILocalizationService _localizationService;

        private readonly EcsCustomInject<LevelDataProvider> _levelDataProvider = default;
        private readonly EcsPoolInject<TransformComponent> _transformPool = default;
        private readonly EcsFilterInject<Inc<BoatTag, TransformComponent>> _boatFilter = default;

        // Квадрат радиуса области финиша
        private const float FINISH_RANGE_SQR = 36.0f;

        public void Run ( IEcsSystems systems )
        {
            foreach (int entity in _boatFilter.Value)
            {
                ref var transform = ref _transformPool.Value.Get (entity);
                ref var coreData = ref _profileService.Profile.CoreGameData;

                var boatPosition = transform.Value.position;

                coreData.PlayerPosition = boatPosition;

                var distance =
                    (boatPosition - _levelDataProvider.Value.BoatLeavePoint.position)
                    .sqrMagnitude;

                // Когда корабль оказывается в радиусе действия зоны финиша, уровень считается пройденным
                if (distance <= FINISH_RANGE_SQR)
                {
                    _coreGameTimeService.IsPaused = true;

                    var time = coreData.SecondsPassed;

                    ref var bestTime = ref _profileService
                        .Profile
                        .MetaGameData
                        .BestTime;

                    if (bestTime == 0 || bestTime > time)
                    {
                        bestTime = time;
                    }

                    coreData.LevelComplete = true;

                    var resultText = _localizationService.Get (
                        "The level was completed in {0}.",
                        _localizationService.GetTime(time));

                    _viewService
                        .Get<FinishLevelView> ()
                        .SetResult(resultText)
                        .Show ();
                }
            }
        }
    }
}