using System;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using Zenject;

namespace FCSplash.UI.Navigation;

public class FcSplashMenuManager : IInitializable, IDisposable
{
    [Inject] private readonly FcSplashFlowCoordinator _splashFlowCoordinator = null!;
    private MenuButton? _menuButton;

    public void Initialize()
    {
        _menuButton = new MenuButton("FCSplash", "Configure your splash screen settings", ShowFlowCoordinator);
        MenuButtons.Instance.RegisterButton(_menuButton);
    }

    public void Dispose()
    {
        if (_menuButton != null && MenuButtons.Instance != null)
        {
            MenuButtons.Instance.UnregisterButton(_menuButton);
        }
    }

    private void ShowFlowCoordinator()
    {
        if (_splashFlowCoordinator == null || BeatSaberUI.MainFlowCoordinator == null) return;
        BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(_splashFlowCoordinator);
    }
}