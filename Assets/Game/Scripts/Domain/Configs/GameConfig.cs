using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Game.Domain.Configs
{
    /// <summary>
    /// Основной конфиг игры
    /// </summary>
    [CreateAssetMenu (fileName = "GameConfig", menuName = "Game/Configs/Game")]
    public class GameConfig : ScriptableObject
    {
        [Header ("Ресурсы")]
        public AssetReference MetaGameScene;
        public List<AssetReference> CoreGameplayLevels;

        [Header ("Параметры игры")]
        [Tooltip("Модификатор скорости времени в кор геймлее")]
        public float CoreGameTimeScale = 1;
    }
}
