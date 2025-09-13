using Game.Domain.Data;
using System;
using System.IO;
using System.Text;
using UnityEngine;
using Zenject;

namespace Game.Domain.Services
{
    public class LocalSaveLoadService : ISaveLoadService, IInitializable
    {
        public bool HasSave => _hasSave;

        private bool _hasSave;

        public static string SavePath =>
            Path.Combine (
                Application.persistentDataPath,
                "profile.bin");

        public ProfileData LoadGame ()
        {
            if (!_hasSave)
            {
                return null;
            }

            var text = Encoding.UTF8.GetString (File.ReadAllBytes (SavePath));
            try
            {
                var prifileData = JsonUtility.FromJson<ProfileData> (text);
                Debug.Log ("|LocalSaveLoadSystem| Profile is loaded.");
                return prifileData;
            }
            catch (ArgumentNullException e)
            {
                Debug.LogError ($"|LocalSaveLoadSystem| ArgumentNullException: {e.Message}");
                return null;
            }
            catch (ArgumentException e)
            {
                Debug.LogError ($"|LocalSaveLoadSystem| ArgumentException: {e.Message}");
                return null;
            }
        }

        public void SaveGame ( ProfileData profileData )
        {
            if (profileData == null)
            {
                Debug.LogError ("|LocalSaveLoadSystem| Saving failed, Profile is null.");
                return;
            }

            var save = JsonUtility.ToJson (profileData);

            File.WriteAllBytes (
                SavePath,
                Encoding.UTF8.GetBytes (save));

            Debug.Log ($"|LocalSaveLoadSystem| Game is saved. Path = {SavePath}");
        }

        public void Initialize ()
        {
            _hasSave = File.Exists (SavePath);
        }
    }
}
