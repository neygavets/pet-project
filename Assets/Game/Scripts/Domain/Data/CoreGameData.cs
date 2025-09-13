using System;
using Unity.Mathematics;

namespace Game.Domain.Data
{
    /// <summary>
    /// Все сохраняемые данные, которые относятся к текущему уровню в кор-геймплее
    /// </summary>
    [Serializable]
    public class CoreGameData
    {
        public int Level = 1;
        public float SecondsPassed = 0;
        public float3 PlayerPosition = float3.zero;
        public bool LevelComplete = false;
    }
}
