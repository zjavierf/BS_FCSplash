using System;
using System.Collections.Generic;
using System.IO;
using FCSplash.Configuration;

namespace FCSplash.Managers.Images;

public static class SplashImageSelector
{
    private static readonly List<string> CandidateScratch = new();
    private static string? _lastChosenImagePath;

    public static void Reset()
    {
        _lastChosenImagePath = null;
        CandidateScratch.Clear();
    }

    public static string? PickImagePath(IReadOnlyList<string> availablePaths, PluginConfig.GeneralSettings genCfg)
    {
        if (availablePaths.Count == 0) return null;

        string? chosenPath = null;
        if (genCfg.EnableRandomImage)
        {
            CandidateScratch.Clear();
            if (availablePaths.Count > 1)
            {
                for (int i = 0; i < availablePaths.Count; i++)
                {
                    string p = availablePaths[i];
                    if (!string.Equals(p, _lastChosenImagePath, StringComparison.OrdinalIgnoreCase))
                    {
                        CandidateScratch.Add(p);
                    }
                }
            }

            if (CandidateScratch.Count == 0)
            {
                for (int i = 0; i < availablePaths.Count; i++)
                {
                    CandidateScratch.Add(availablePaths[i]);
                }
            }

            chosenPath = CandidateScratch[UnityEngine.Random.Range(0, CandidateScratch.Count)];
        }
        else if (!string.IsNullOrEmpty(genCfg.SelectedImage))
        {
            string targetName = Path.GetFileName(genCfg.SelectedImage);
            for (int i = 0; i < availablePaths.Count; i++)
            {
                string p = availablePaths[i];
                if (Path.GetFileName(p).Equals(targetName, StringComparison.OrdinalIgnoreCase))
                {
                    chosenPath = p;
                    break;
                }
            }

            chosenPath ??= availablePaths[0];
        }
        else
        {
            chosenPath = availablePaths[0];
        }

        _lastChosenImagePath = chosenPath;
        return chosenPath;
    }
}