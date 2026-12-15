#pragma warning disable CS0649
using System;
using System.Collections.Generic;
using System.IO;
using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.Components;
using BeatSaberMarkupLanguage.ViewControllers;
using FCSplash.Configuration;
using FCSplash.UI.MediaBrowser;
using FCSplash.UI.Navigation;
using FCSplash.UI.Preview;
using HMUI;
using IPA.Utilities;
using UnityEngine;
using Zenject;

namespace FCSplash.UI.ViewControllers;

[HotReload(RelativePathToLayout = @"./BSML/FcImageAudioViewController.bsml")]
[ViewDefinition("FCSplash.UI.BSML.FcImageAudioViewController.bsml")]
public class FcImageAudioViewController : BSMLAutomaticViewController
{
    private static readonly string ModFolderPath = Path.Combine(UnityGame.UserDataPath, "FCSplash");
    private static readonly string ImagesPath = Path.Combine(ModFolderPath, "Images & Gifs");
    private static readonly string AudioPath = Path.Combine(ModFolderPath, "Sounds");
    private static readonly string AssetsFolderPath = Path.Combine(ModFolderPath, "Assets");
    private static readonly string FallbackIconPath = Path.Combine(AssetsFolderPath, "pixel.png");

    private readonly MediaAssetCatalog _catalog = new(ImagesPath, AudioPath, FallbackIconPath);
    private readonly MediaAssetFileService _fileService = new(FallbackIconPath);
    private readonly MediaBrowserRefreshService _refreshService = new();

    [UIValue("image-row-list")] private List<object> ImageRowList => _catalog.ImageRowList;
    [UIValue("audio-list")] private List<object> AudioList => _catalog.AudioList;

    [UIValue("has-images")] public bool HasImages => ImageRowList.Count > 0;
    [UIValue("has-no-images")] public bool HasNoImages => ImageRowList.Count == 0;
    [UIValue("has-audio")] public bool HasAudio => AudioList.Count > 0;
    [UIValue("has-no-audio")] public bool HasNoAudio => AudioList.Count == 0;

    [UIValue("image-count-text")]
    public string ImageCountText => $"{_catalog.ImageCount} Image{(_catalog.ImageCount == 1 ? "" : "s")}";

    [UIValue("audio-count-text")]
    public string AudioCountText => $"{_catalog.AudioCount} Audio File{(_catalog.AudioCount == 1 ? "" : "s")}";

    [UIValue("selected-image-display")]
    public string SelectedImageDisplay => string.IsNullOrEmpty(PluginConfig.Instance.General.SelectedImage)
        ? "None"
        : Path.GetFileName(PluginConfig.Instance.General.SelectedImage);

    [UIValue("selected-audio-display")]
    public string SelectedAudioDisplay => string.IsNullOrEmpty(PluginConfig.Instance.Audio.SelectedAudio)
        ? "None"
        : Path.GetFileName(PluginConfig.Instance.Audio.SelectedAudio);

    [UIComponent("imageList")] private CustomListTableData? _imageTableData;
    [UIComponent("audioList")] private CustomListTableData? _audioTableData;
    [UIComponent("githubModal")] private ModalView? _githubModal;
    [UIComponent("deleteModal")] private ModalView? _deleteModal;

    private FcSplashFlowCoordinator? _flowCoordinator;
    private string? _pendingDeletePath;

    [Inject]
    public void Construct(FcSplashFlowCoordinator flowCoordinator) => _flowCoordinator = flowCoordinator;

    protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
    {
        base.DidActivate(firstActivation, addedToHierarchy, screenSystemEnabling);
        _fileService.EnsureFallbackIcon();
        RefreshImageAndAudioLists();
    }

    protected override void DidDeactivate(bool removedFromHierarchy, bool screenSystemDisabling)
    {
        base.DidDeactivate(removedFromHierarchy, screenSystemDisabling);
        _refreshService.StopRoutines();
    }

    [UIAction("reloadImages/Sounds")]
    protected void OnReloadClicked()
    {
        Plugin.AudioManager?.RefreshAvailableAudioFiles();
        _refreshService.RefreshAndRestartCoordinator(_flowCoordinator, RefreshImageAndAudioLists);
    }

    [UIAction("open-mod-folder")]
    protected void OnOpenModFolderClicked() => _fileService.OpenDirectory(ModFolderPath);

    [UIAction("open-github-modal")] protected void OnOpenGitHubModalClicked() => _githubModal?.Show(true, true);
    [UIAction("close-github-modal")] protected void OnCloseGitHubModalClicked() => _githubModal?.Hide(true, null);

    [UIAction("confirm-github")]
    protected void OnConfirmGitHubClicked()
    {
        _githubModal?.Hide(true, null);
        Application.OpenURL("https://github.com/zjavierf/BS_FCSplash");
    }

    private void PromptDelete(string filePath)
    {
        _pendingDeletePath = filePath;
        _deleteModal?.Show(true, true);
    }

    [UIAction("confirm-delete")]
    protected void OnConfirmDeleteClicked()
    {
        _deleteModal?.Hide(true, null);
        string? deletedPath = _pendingDeletePath;
        _pendingDeletePath = null;

        if (!string.IsNullOrEmpty(deletedPath) && _fileService.TryDeleteToRecycleBin(deletedPath))
        {
            string deletedName = Path.GetFileName(deletedPath!);
            bool configChanged = false;

            if (string.Equals(Path.GetFileName(PluginConfig.Instance.General.SelectedImage), deletedName, StringComparison.OrdinalIgnoreCase))
            {
                PluginConfig.Instance.General.SelectedImage = string.Empty;
                configChanged = true;
            }

            if (string.Equals(Path.GetFileName(PluginConfig.Instance.Audio.SelectedAudio), deletedName, StringComparison.OrdinalIgnoreCase))
            {
                PluginConfig.Instance.Audio.SelectedAudio = string.Empty;
                configChanged = true;
            }

            if (configChanged)
            {
                PluginConfig.Save();
            }
        }

        Plugin.AudioManager?.RefreshAvailableAudioFiles();
        _refreshService.RefreshAndRestartCoordinator(_flowCoordinator, RefreshImageAndAudioLists);
    }

    [UIAction("cancel-delete")]
    protected void OnCancelDeleteClicked()
    {
        _pendingDeletePath = null;
        _deleteModal?.Hide(true, null);
    }

    private void SelectImage(string filePath) =>
        SelectMedia(filePath, name => PluginConfig.Instance.General.SelectedImage = name, nameof(SelectedImageDisplay), ImageRowList);

    private void SelectAudio(string filePath) =>
        SelectMedia(filePath, name => PluginConfig.Instance.Audio.SelectedAudio = name, nameof(SelectedAudioDisplay), AudioList);

    private void SelectMedia(string filePath, Action<string> assignSelection, string displayPropertyName, IEnumerable<object> rows)
    {
        if (string.IsNullOrEmpty(filePath)) return;
        assignSelection(Path.GetFileName(filePath));
        PluginConfig.Save();
        NotifyPropertyChanged(displayPropertyName);

        foreach (object row in rows)
        {
            if (row is ImageRowItemData imageRow)
            {
                imageRow.RefreshSelectionState();
            }
            else if (row is AudioRowItemData audioRow)
            {
                audioRow.RefreshSelectionState();
            }
        }
    }

    private void RefreshImageAndAudioLists()
    {
        _catalog.Refresh(PromptDelete, SelectImage, SplashPreviewController.PlayAudioPreview, SelectAudio);

        _refreshService.StartRebuild(
            this,
            () =>
            {
                _imageTableData = null;
                _audioTableData = null;
                _githubModal = null;
                _deleteModal = null;
            },
            () =>
            {
                NotifyPropertyChanged(nameof(ImageRowList));
                NotifyPropertyChanged(nameof(AudioList));
                NotifyPropertyChanged(nameof(SelectedImageDisplay));
                NotifyPropertyChanged(nameof(SelectedAudioDisplay));
                NotifyPropertyChanged(nameof(ImageCountText));
                NotifyPropertyChanged(nameof(AudioCountText));
                NotifyPropertyChanged(nameof(HasImages));
                NotifyPropertyChanged(nameof(HasNoImages));
                NotifyPropertyChanged(nameof(HasAudio));
                NotifyPropertyChanged(nameof(HasNoAudio));
            },
            (imageTable, audioTable) =>
            {
                _imageTableData = imageTable;
                _audioTableData = audioTable;
            });
    }
}