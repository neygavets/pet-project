using Game.Domain.Configs;
using Game.Utility;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Game.Domain.Services
{
    public class GameConfigsService : IInitializable, IGameConfigsService
    {
        public GameConfig Config => _gameConfig;

        private readonly IProfileService _profileService;
        private readonly AssetReference _gameConfigAsset;

        private GameConfig _gameConfig;
        private List<CoreGameplayLevelConfig> _coreLevelConfigs;

        public GameConfigsService (
            IProfileService profileService,
            AssetReference gameConfigAsset )
        {
            _profileService = profileService;
            _gameConfigAsset = gameConfigAsset;
        }

        public void Initialize ()
        {
            using var loadOp = new AssetLoadOperation<GameConfig> ()
                .Load (_gameConfigAsset);

            _gameConfig = loadOp.Result;

            _coreLevelConfigs = new ();
            foreach (var assetRef in _gameConfig.CoreGameplayLevels)
            {
                using var loadAssetOp = new AssetLoadOperation<CoreGameplayLevelConfig> ()
                    .Load (assetRef);

                _coreLevelConfigs.Add (loadAssetOp.Result);
            }
        }

        public CoreGameplayLevelConfig GetCurrentCoreLevel ()
        {
            var id = _profileService
                .Profile
                .CoreGameData
                .Level;

            var config = _coreLevelConfigs
                .FirstOrDefault (x => x.Id == id);

            if (config == null)
            {
                Debug.LogError ($"|GameConfigsService| Level with id {id} has not been found! The default level will be loaded.");
                return _coreLevelConfigs[0];
            }

            return config;
        }
    }
}
