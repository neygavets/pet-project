using Game.Extensions;
using Leopotam.EcsLite;
using Zenject;

namespace Game.Domain.Services
{
    /// <summary>
    /// Внедрение зависимостей из Zenject в системы Ecs
    /// </summary>
    public class EscDiService
    {
        private readonly DiContainer _container;

        public EscDiService ( DiContainer container )
        {
            _container = container;
        }

        public void Injection ( IEcsSystems systems )
        {
            systems.GetAllSystems ().Each (s => _container.Inject (s));
        }
    }
}
