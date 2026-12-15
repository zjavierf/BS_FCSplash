using FCSplash.Managers;
using Zenject;

namespace FCSplash.Installers;

internal class GameInstaller : Installer
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<FcTrackerManager>().AsSingle();
    }
}