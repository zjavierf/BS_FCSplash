using System;
using System.Collections.Generic;
using System.IO;
using FCSplash.Configuration;

namespace FCSplash.Managers.Audio;

internal sealed class SplashAudioSelector
{
    private readonly List<string> _selectionScratch = new();
    private string? _lastChosenAudioPath;

    public void Reset()
    {
        _selectionScratch.Clear();
        _lastChosenAudioPath = null;
    }

    public string? PickAudioPath(IReadOnlyList<string> availablePaths, PluginConfig.AudioSettings audioCfg)
    {
        if (availablePaths.Count == 0)
        {
            return null;
        }

        string? chosenPath = null;

        if (audioCfg.RandomAudio && availablePaths.Count > 1)
        {
            _selectionScratch.Clear();
            for (int i = 0; i < availablePaths.Count; i++)
            {
                string candidate = availablePaths[i];
                if (!string.Equals(candidate, _lastChosenAudioPath, StringComparison.OrdinalIgnoreCase))
                {
                    _selectionScratch.Add(candidate);
                }
            }

            if (_selectionScratch.Count > 0)
            {
                chosenPath = _selectionScratch[UnityEngine.Random.Range(0, _selectionScratch.Count)];
            }
        }

        if (chosenPath == null)
        {
            string selectedName = audioCfg.SelectedAudio;
            if (!string.IsNullOrEmpty(selectedName))
            {
                for (int i = 0; i < availablePaths.Count; i++)
                {
                    string p = availablePaths[i];
                    if (p.Equals(selectedName, StringComparison.OrdinalIgnoreCase) ||
                        Path.GetFileName(p).Equals(selectedName, StringComparison.OrdinalIgnoreCase))
                    {
                        chosenPath = p;
                        break;
                    }
                }
            }

            if (chosenPath == null && availablePaths.Count > 0)
            {
                chosenPath = availablePaths[0];
            }
        }

        _lastChosenAudioPath = chosenPath;
        return chosenPath;
    }
}