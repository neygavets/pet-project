using Game.Domain.Services;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Game.Editor
{
#if UNITY_EDITOR
    public class SaveManager : MonoBehaviour
    {
        [MenuItem ("Game/Save Manager/Open save folder")]
        private static void OpenProfileFolder ()
        {
            Process.Start (Application.persistentDataPath);
        }

        [MenuItem ("Game/Save Manager/Delete save")]
        private static void DeleteProfile ()
        {
            if (File.Exists (LocalSaveLoadService.SavePath))
            {
                File.Delete (LocalSaveLoadService.SavePath);
            }

            Debug.Log ("Save has been deleted.");
        }
    }
#endif
}
