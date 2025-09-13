using Leopotam.EcsLite;
using UnityEngine;

namespace Game.Core
{
    /// <summary>
    /// Представление ECS сущности на игровой сцене
    /// </summary>
    public class EntityView : MonoBehaviour
    {
        private int _entity = -1;
        private EcsWorld _world;

        /// <summary>
        /// Попытка связать сущность с представлением
        /// </summary>
        public bool TryBind ( int entity, EcsWorld world )
        {
            var pool = world.GetPool<EntityViewComponent> ();
            if (pool.Has (entity))
            {
                Debug.Log ($"|EntityView| {gameObject.name} binding failed. Another EntityView is already attached to the current entity.");
                return false;
            }

            ref var component = ref pool.Add (entity);
            component.Value = this;

            _entity = entity;
            _world = world;

            return true;
        }

        /// <summary>
        /// Отвязать представление от сущности
        /// </summary>
        public void Unbind ()
        {
            if (_world == null || !_world.IsAlive())
            {
                Debug.Log ($"|EntityView| unbind failed, ecs world is not found.");
                return;
            }

            if (_entity == -1)
            {
                Debug.Log ($"|EntityView| {gameObject.name} is not bound to any entity.");
                return;
            }

            _world
                .GetPool<EntityViewComponent> ()
                .Del (_entity);

            _entity = -1;
        }

        public void OnDestroy ()
        {
            Unbind ();
        }
    }
}
