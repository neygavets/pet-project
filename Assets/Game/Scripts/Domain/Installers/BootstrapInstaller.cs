using Game.Core;
using Game.Domain.GameStates;
using Game.Domain.Services;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Zenject;

namespace Game.Domain.Installers
{
    public class BootstrapInstaller : MonoInstaller, IInitializable
    {
        [SerializeField] private AssetReference _bootstrapSeneRootUI;
        [SerializeField] private AssetReference _metaSeneRootUI;
        [SerializeField] private AssetReference _coreSeneRootUI;

        [SerializeField] private AssetReference _gameConfig;

        public override void InstallBindings ()
        {
            Container
                .BindInterfacesAndSelfTo<LocalSaveLoadService> ()
                .AsSingle ()
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<SceneLoader> ()
                .AsSingle ()
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<DebugLocalization> ()
                .AsSingle ()
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<ProfileService> ()
                .AsSingle ()
                .NonLazy ();            

            Container
                .BindInterfacesAndSelfTo<GameConfigsService> ()
                .AsSingle ()
                .WithArguments(_gameConfig)
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<ViewService> ()
                .AsSingle ()
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<SceneUIService> ()
                .AsSingle ()
                .NonLazy ();

            #region Game States

            Container
                .BindInterfacesAndSelfTo<GameStateMachine> ()
                .AsSingle ()
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<BootstrapState> ()
                .AsSingle ()
                .WithArguments (_bootstrapSeneRootUI)
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<LoadMetaState> ()
                .AsSingle ()                
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<MetaState> ()
                .AsSingle ()
                .WithArguments (_metaSeneRootUI)
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<LoadCoreState> ()
                .AsSingle ()                
                .NonLazy ();

            Container
                .BindInterfacesAndSelfTo<CoreState> ()
                .AsSingle ()
                .WithArguments (_coreSeneRootUI)
                .NonLazy ();

            #endregion

            Container
                .BindInterfacesTo<BootstrapInstaller> ()
                .FromInstance (this)
                .AsSingle ()
                .NonLazy ();

            Container
                .Bind<EscDiService> ()
                .AsSingle ()
                .CopyIntoDirectSubContainers ()
                .NonLazy ();
        }

        public void Initialize ()
        {
            Container
                .Resolve<GameStateMachine> ()
                .Enter<BootstrapState> ();

            Container
                .InstantiateComponentOnNewGameObject<AutoSaveServices> ("AutoSaveServices")
                .transform.SetParent(null, true);
        }
    }
}