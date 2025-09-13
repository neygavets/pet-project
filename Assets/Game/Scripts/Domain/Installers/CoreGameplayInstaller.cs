using Game.Domain.Gameplay;
using Game.Domain.Services;
using Zenject;

public class CoreGameplayInstaller : MonoInstaller
{
    public override void InstallBindings ()
    {
        Container
            .BindInterfacesAndSelfTo<CoreGameTimeService> ()
            .AsSingle ()
            .NonLazy ();

        Container
            .BindInterfacesAndSelfTo<BoatFactory> ()
            .AsSingle ()
            .NonLazy ();

        Container
            .BindInterfacesAndSelfTo<CameraService> ()
            .FromComponentInHierarchy ()
            .AsSingle ();
    }
}