using FCSplash.UI;
using FCSplash.UI.Navigation;
using FCSplash.UI.ViewControllers;
using Zenject;

namespace FCSplash.Installers;

internal class MenuInstaller : Installer
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<FcSplashMenuManager>().AsSingle();
        Container.BindInterfacesAndSelfTo<FcImageAudioViewController>().FromNewComponentAsViewController().AsSingle();
        Container.Bind<FcSplashSettingsViewController>().FromNewComponentAsViewController().AsSingle();
        Container.Bind<EmptyViewController>().FromNewComponentAsViewController().AsSingle();
        Container.Bind<FcSplashFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle().NonLazy();
    }
}