using System;
using UnityEngine;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Компонент-ссылка на Transform в игровом объекте
    /// </summary>
    [Serializable]
    public struct TransformComponent
    {
        public Transform Value;
    }
}