using Game.Domain.Data;
using Zenject;

namespace Game.Domain.Services
{
    public class ProfileService : IInitializable, IProfileService
    {
        public ProfileData Profile => _profileData;

        private readonly ISaveLoadService _saveLoadSystem;

        private ProfileData _profileData;

        public ProfileService ( ISaveLoadService saveLoadSystem )
        {
            _saveLoadSystem = saveLoadSystem;
        }

        public void Initialize ()
        {
            var profileData = _saveLoadSystem.LoadGame ();

            _profileData = profileData != null
                ? profileData
                : GetDefaultProfile ();
        }

        public void Save ()
        {
            _saveLoadSystem.SaveGame (_profileData);
        }

        private ProfileData GetDefaultProfile ()
        {
            var profileData = new ProfileData ()
            {
                CoreGameData = new (),
                MetaGameData = new ()
            };

            //TODO: заполнить поля дефолтного профиля согласно конфигам

            return profileData;
        }
    }
}
