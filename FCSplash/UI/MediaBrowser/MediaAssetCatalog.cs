using System;
using System.Collections.Generic;
using System.IO;
using FCSplash.Configuration;
using FCSplash.Managers.Images;
using FCSplash.Utils.Helpers;

namespace FCSplash.UI.MediaBrowser;

public sealed class MediaAssetCatalog
{
    private readonly string _imagesPath;
    private readonly string _audioPath;
    private readonly string _fallbackIconPath;
    private readonly List<string> _filteredFilesScratch = new();

    public List<object> ImageRowList { get; } = new();
    public List<object> AudioList { get; } = new();
    public List<object> ImageChoices { get; } = new();
    public List<object> AudioChoices { get; } = new();
    public int ImageCount { get; private set; }
    public int AudioCount { get; private set; }

    public MediaAssetCatalog(string imagesPath, string audioPath, string fallbackIconPath)
    {
        _imagesPath = imagesPath;
        _audioPath = audioPath;
        _fallbackIconPath = fallbackIconPath;
    }

    private static void BuildPairedRows<T>(
        IReadOnlyList<string> files,
        List<object> targetList,
        Func<string, string?, T> rowFactory) where T : notnull
    {
        for (int i = 0; i < files.Count; i += 2)
        {
            string leftFile = files[i];
            string? rightFile = i + 1 < files.Count ? files[i + 1] : null;
            targetList.Add(rowFactory(leftFile, rightFile));
        }
    }

    private void CollectMatchingFiles(string folderPath, string[] extensions, List<string> output)
    {
        output.Clear();
        string[] allFiles = Directory.GetFiles(folderPath, "*.*");
        for (int i = 0; i < allFiles.Length; i++)
        {
            string file = allFiles[i];
            for (int j = 0; j < extensions.Length; j++)
            {
                if (file.EndsWith(extensions[j], StringComparison.OrdinalIgnoreCase))
                {
                    output.Add(file);
                    break;
                }
            }
        }
    }

    private static bool ContainsFileName(IReadOnlyList<string> fileNames, string selectedFile)
    {
        if (string.IsNullOrEmpty(selectedFile))
        {
            return true;
        }

        string targetName = Path.GetFileName(selectedFile);
        for (int i = 0; i < fileNames.Count; i++)
        {
            if (fileNames[i].Equals(targetName, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
        }

        return false;
    }

    public void Refresh(Action<string> onPromptDelete, Action<string> onSelectImage, Action<string> onPreviewAudio, Action<string> onSelectAudio)
    {
        Directory.CreateDirectory(_imagesPath);
        Directory.CreateDirectory(_audioPath);

        ImageRowList.Clear();
        AudioList.Clear();
        ImageChoices.Clear();
        AudioChoices.Clear();

        CollectMatchingFiles(_imagesPath, SplashImageScanner.SupportedImageExtensions, _filteredFilesScratch);
        ImageCount = _filteredFilesScratch.Count;
        List<string> imageFiles = new(_filteredFilesScratch);
        string[] imageNames = new string[imageFiles.Count];

        for (int i = 0; i < imageFiles.Count; i++)
        {
            string fileName = Path.GetFileName(imageFiles[i]);
            imageNames[i] = fileName;
            ImageChoices.Add(fileName);
        }

        CollectMatchingFiles(_audioPath, AudioMediaHelper.SupportedExtensions, _filteredFilesScratch);
        AudioCount = _filteredFilesScratch.Count;
        List<string> audioFiles = new(_filteredFilesScratch);
        string[] audioNames = new string[audioFiles.Count];

        for (int i = 0; i < audioFiles.Count; i++)
        {
            string fileName = Path.GetFileName(audioFiles[i]);
            audioNames[i] = fileName;
            AudioChoices.Add(fileName);
        }

        bool configChanged = false;
        if (!ContainsFileName(imageNames, PluginConfig.Instance.General.SelectedImage))
        {
            PluginConfig.Instance.General.SelectedImage = string.Empty;
            configChanged = true;
        }

        if (!ContainsFileName(audioNames, PluginConfig.Instance.Audio.SelectedAudio))
        {
            PluginConfig.Instance.Audio.SelectedAudio = string.Empty;
            configChanged = true;
        }

        if (configChanged)
        {
            PluginConfig.Save();
        }

        BuildPairedRows(imageFiles, ImageRowList, (leftFile, rightFile) => new ImageRowItemData(
            leftFile,
            rightFile,
            _fallbackIconPath,
            onPromptDelete,
            onSelectImage,
            () => Path.GetFileName(PluginConfig.Instance.General.SelectedImage)));

        BuildPairedRows(audioFiles, AudioList, (leftFile, rightFile) => new AudioRowItemData(
            leftFile,
            rightFile,
            onPreviewAudio,
            onPromptDelete,
            onSelectAudio,
            () => Path.GetFileName(PluginConfig.Instance.Audio.SelectedAudio)));
    }
}