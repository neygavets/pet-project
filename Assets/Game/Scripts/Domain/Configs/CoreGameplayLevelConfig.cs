using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Domain.Configs
{
    /// <summary>
    /// Конфигурация уровня для кор-геймплея
    /// </summary>
    [CreateAssetMenu (fileName = "CoreGameplayLevel", menuName = "Game/Configs/CoreGameplayLevel")]
    public class CoreGameplayLevelConfig : ScriptableObject
    {
        [Tooltip ("Идентификатор уровня")]
        public int Id;

        [Tooltip("Ассет сцены")]
        public AssetReference Level;

        [Tooltip ("Ассеты кораблей, которые могут использоваться")]
        public List<AssetReference> Boats;

        [Tooltip ("Количество кораблей на старте игры")]
        public int StartingBoatsAmount;
    }
}
