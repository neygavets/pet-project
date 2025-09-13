using Game.Domain.Services;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Zenject;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Система создания кораблей
    /// </summary>
    sealed class BoatSpawnSystem : IEcsInitSystem
    {
        [Inject] private readonly BoatFactory _boatFactory;
        [Inject] private readonly IGameConfigsService _gameDataService;
        [Inject] private readonly IProfileService _profileService;

        private readonly EcsCustomInject<LevelDataProvider> _levelDataProvider = default;
        private readonly EcsWorldInject _world = default;

        public void Init ( IEcsSystems systems )
        {
            var boatAsset = _gameDataService
                .GetCurrentCoreLevel()
                .Boats
                .FirstOrDefault ();

            var savedPosition = _profileService
                .Profile
                .CoreGameData
                .PlayerPosition;

            var defaultPosition = _levelDataProvider
                .Value
                .BoatSpawnPoint
                .position;

            var spawnPosition = savedPosition.Equals (float3.zero)
                ? defaultPosition
                : (Vector3)savedPosition;

            _boatFactory.Create (
                _world.Value,
                boatAsset,
                spawnPosition,
                Quaternion.identity,
                null);
        }
    }
}