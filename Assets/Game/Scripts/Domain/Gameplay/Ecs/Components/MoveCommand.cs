using Unity.Mathematics;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Команда двигаться в заданную точку
    /// </summary>
    public struct MoveCommand
    {
        public float3 Target;
    }
}