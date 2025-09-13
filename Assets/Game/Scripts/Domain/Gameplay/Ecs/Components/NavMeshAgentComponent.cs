using System;
using UnityEngine.AI;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Компонент-ссылка на NavMeshAgent в игровом объекте
    /// </summary>
    [Serializable]
    public struct NavMeshAgentComponent
    {
        public NavMeshAgent Value;
    }    
}