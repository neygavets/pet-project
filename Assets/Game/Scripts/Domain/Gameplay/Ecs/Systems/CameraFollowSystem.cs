using Game.Domain.Services;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using Zenject;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Система, двигающая камеру за игроком
    /// </summary>
    sealed class CameraFollowSystem : IEcsRunSystem
    {
        [Inject] private readonly ICameraService _cameraService;

        private readonly EcsPoolInject<TransformComponent> _transformPool = default;
        private readonly EcsFilterInject<Inc<BoatTag, TransformComponent>> _boatFilter = default;

        public void Run ( IEcsSystems systems )
        {
            foreach (int entity in _boatFilter.Value)
            {
                ref var transform = ref _transformPool.Value.Get (entity);

                _cameraService.SetCameraPositionTo (transform.Value.position);
            }
        }
    }
}