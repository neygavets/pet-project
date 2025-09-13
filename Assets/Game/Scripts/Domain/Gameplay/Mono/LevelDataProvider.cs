using UnityEngine;

namespace Game.Domain.Gameplay
{
    /// <summary>
    /// Предоставляет ссылки и данные из сцены уровня
    /// </summary>
    public class LevelDataProvider : MonoBehaviour
    {
        public Transform BoatSpawnPoint;
        public Transform BoatLeavePoint;

        void Start()
        {
        
        }
    }
}
