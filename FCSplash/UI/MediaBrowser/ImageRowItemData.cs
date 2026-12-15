using System;
using System.ComponentModel;
using System.IO;
using BeatSaberMarkupLanguage.Attributes;
using FCSplash.Utils.Helpers;

namespace FCSplash.UI.MediaBrowser;

public class ImageRowItemData : INotifyPropertyChanged
{
    private readonly string _leftFilePath;
    private readonly string _rightFilePath;
    private readonly string _fallbackPath;
    private readonly Func<string> _getSelectedPath;
    private readonly Action<string>? _onDelete;
    private readonly Action<string>? _onSelect;

    public event PropertyChangedEventHandler? PropertyChanged;

    [UIValue("has-left")] public bool HasLeft => !string.IsNullOrEmpty(_leftFilePath);
    public bool IsLeftSelected => HasLeft && string.Equals(Path.GetFileName(_leftFilePath), _getSelectedPath(), StringComparison.OrdinalIgnoreCase);
    [UIValue("left-name")] public string LeftName { get; }
    [UIValue("left-file-path")] public string LeftFilePath => HasLeft ? _leftFilePath : _fallbackPath;

    [UIValue("has-right")] public bool HasRight => !string.IsNullOrEmpty(_rightFilePath);
    public bool IsRightSelected => HasRight && string.Equals(Path.GetFileName(_rightFilePath), _getSelectedPath(), StringComparison.OrdinalIgnoreCase);
    [UIValue("right-name")] public string RightName { get; }
    [UIValue("right-file-path")] public string RightFilePath => HasRight ? _rightFilePath : _fallbackPath;

    [UIValue("left-color")] public string LeftColor => IsLeftSelected ? "#00FF00" : "#FFFFFF";
    [UIValue("right-color")] public string RightColor => IsRightSelected ? "#00FF00" : "#FFFFFF";

    public ImageRowItemData(string leftPath, string? rightPath, string fallbackPath, Action<string>? onDelete, Action<string>? onSelect, Func<string> getSelectedPath)
    {
        _leftFilePath = leftPath;
        _rightFilePath = rightPath ?? string.Empty;
        _fallbackPath = fallbackPath;
        _onDelete = onDelete;
        _onSelect = onSelect;
        _getSelectedPath = getSelectedPath;
        LeftName = AudioMediaHelper.FormatTruncatedLabel(_leftFilePath);
        RightName = AudioMediaHelper.FormatTruncatedLabel(_rightFilePath);
    }

    public void RefreshSelectionState()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(LeftColor)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(RightColor)));
    }

    [UIAction("left-delete")] protected void OnLeftDelete() => _onDelete?.Invoke(_leftFilePath);
    [UIAction("left-select")] protected void OnLeftSelect() => _onSelect?.Invoke(_leftFilePath);
    [UIAction("right-delete")] protected void OnRightDelete() => _onDelete?.Invoke(_rightFilePath);
    [UIAction("right-select")] protected void OnRightSelect() => _onSelect?.Invoke(_rightFilePath);
}