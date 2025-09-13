using Game.Core;
using Game.Extensions;
using Game.Utility;
using Leopotam.EcsLite;
using UnityEngine;
using UnityEngine.AI;
using Zenject;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Фабрика для кораблей, создает ecs сущность и её представление
    /// </summary>
    public class BoatFactory
    {
        private readonly DiContainer _container;

        public BoatFactory ( DiContainer container )
        {
            _container = container;
        }

        /// <summary>
        /// Создает сущность и её представление с дефолтными параметрами
        /// </summary>
        public EntityView Create ( EcsWorld world, object assetKey )
        {
            return Create (world, assetKey, Vector3.zero, Quaternion.identity, null);
        }

        /// <summary>
        /// Создает сущность и её представление
        /// </summary>
        public EntityView Create ( EcsWorld world, object assetKey, Vector3 position, Quaternion quaternion, Transform parentTransform )
        {
            using var loadOp = new AssetLoadOperation<GameObject> ()
                .Load (assetKey);

            var entityView = _container
                .InstantiatePrefab (loadOp.Result, position, quaternion, parentTransform)
                .TryGetOrAddComponent<EntityView> ();

            var entity = world.NewEntity ();

            entityView.TryBind (entity, world);

            world.GetPool<BoatTag> ()
                .Add (entity);

            ref var transformComponent = ref world
                    .GetPool<TransformComponent> ()
                    .Add (entity);

            transformComponent.Value = entityView.transform;

            if (entityView.gameObject.TryGetComponent<NavMeshAgent> (out var agent))
            {
                ref var agentComponent = ref world
                    .GetPool<NavMeshAgentComponent> ()
                    .Add (entity);

                agentComponent.Value = agent;
            }

            return entityView;
        }
    }
}
