using Leopotam.EcsLite;
using Leopotam.EcsLite.Di;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Система управления движением NavMesh агентов
    /// </summary>
    sealed class MoveSystem : IEcsRunSystem
    {
        private readonly EcsPoolInject<NavMeshAgentComponent> _navMeshAgents = default;
        private readonly EcsPoolInject<MoveCommand> _moveCommands = default;

        private readonly EcsFilterInject<Inc<NavMeshAgentComponent, MoveCommand>> _moveAgentsFilter = default;

        public void Run ( IEcsSystems systems )
        {
            foreach (int entity in _moveAgentsFilter.Value)
            {
                ref var agent = ref _navMeshAgents.Value.Get (entity);
                ref var command = ref _moveCommands.Value.Get (entity);

                agent.Value.SetDestination (command.Target);

                _moveCommands.Value.Del (entity);
            }
        }
    }
}