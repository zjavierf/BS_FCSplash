using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;

namespace FCSplash.UI.ViewControllers;

[HotReload(RelativePathToLayout = @"./BSML/EmptyViewController.bsml")]
[ViewDefinition("FCSplash.UI.BSML.EmptyViewController.bsml")]
public class EmptyViewController : BSMLAutomaticViewController
{
}