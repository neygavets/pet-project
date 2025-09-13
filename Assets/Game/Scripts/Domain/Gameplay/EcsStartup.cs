using Game.Domain.Services;
using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;
using UnityEngine;
using Zenject;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Точка входа в ECS слой
    /// </summary>
    sealed class EcsStartup : MonoBehaviour
    {
        [SerializeField] private LevelDataProvider _levelDataProvider;

        [Inject] private readonly EscDiService _escDiService;
        [Inject] private readonly ICoreGameTimeService _coreGameTimeService;

        private EcsWorld _world;
        private IEcsSystems _systems;

        void Start ()
        {
            _world = new EcsWorld ();
            _systems = new EcsSystems (_world);
            _systems
                .Add (new PlayerInputSystem ())
                .Add (new MoveSystem ())
                .Add (new CameraFollowSystem ())
                .Add (new BoatSpawnSystem ())
                .Add (new ProgressSystem ())

#if UNITY_EDITOR
                .Add (new Leopotam.EcsLite.UnityEditor.EcsWorldDebugSystem ())
#endif
                .Inject (_levelDataProvider);

            _escDiService.Injection (_systems);

            _systems.Init ();
        }

        void Update ()
        {
            if (_coreGameTimeService.IsPaused)
            {
                return;
            }

            _systems?.Run ();
        }

        void OnDestroy ()
        {
            if (_systems != null)
            {
                _systems.Destroy ();
                _systems = null;
            }

            if (_world != null)
            {
                _world.Destroy ();
                _world = null;
            }
        }
    }
}