using BeatSaberMarkupLanguage;
using FCSplash.UI.Preview;
using FCSplash.UI.ViewControllers;
using HMUI;
using Zenject;

namespace FCSplash.UI.Navigation;

public class FcSplashFlowCoordinator : FlowCoordinator
{
    private FcSplashSettingsViewController _settingsViewController = null!;
    private FcImageAudioViewController _fcImageAudioViewController = null!;
    private EmptyViewController _emptyViewController = null!;

    [Inject]
    public void Construct(
        FcSplashSettingsViewController settingsViewController,
        FcImageAudioViewController imageAudioViewController,
        EmptyViewController emptyViewController)
    {
        _settingsViewController = settingsViewController;
        _fcImageAudioViewController = imageAudioViewController;
        _emptyViewController = emptyViewController;
    }

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        if (firstActivation)
        {
            showBackButton = false;
            ProvideInitialViewControllers(_emptyViewController, _settingsViewController, _fcImageAudioViewController);
        }
    }

    public void DismissSelf()
    {
        Plugin.AudioManager?.StopActiveAudio();
        AudioPreviewPlayer.Stop();
        BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);
    }

    protected override void BackButtonWasPressed(ViewController _) => DismissSelf();
}