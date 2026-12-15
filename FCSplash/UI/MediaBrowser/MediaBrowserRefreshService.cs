using System;
using System.Collections;
using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.Components;
using FCSplash.UI.Navigation;
using FCSplash.Utils;
using FCSplash.Utils.Helpers;
using HMUI;
using UnityEngine;
using UnityEngine.UI;

namespace FCSplash.UI.MediaBrowser;

public sealed class MediaBrowserRefreshService
{
    private Coroutine? _rebuildRoutine;
    private Coroutine? _restartRoutine;
    private bool _isTransitioning;

    public void StopRoutines()
    {
        if (_rebuildRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_rebuildRoutine);
            _rebuildRoutine = null;
        }

        if (_restartRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_restartRoutine);
            _restartRoutine = null;
        }

        _isTransitioning = false;
    }

    public void StartRebuild(
        Component hostComponent,
        Action clearBoundComponents,
        Action notifyBoundProperties,
        Action<CustomListTableData?, CustomListTableData?> assignTables)
    {
        if (_rebuildRoutine != null)
        {
            SharedCoroutineStarter.Instance.StopCoroutine(_rebuildRoutine);
        }

        _rebuildRoutine = SharedCoroutineStarter.Instance.StartCoroutine(
            ParseAndRefreshRoutine(hostComponent, clearBoundComponents, notifyBoundProperties, assignTables));
    }

    public void RefreshAndRestartCoordinator(
        FcSplashFlowCoordinator? flowCoordinator,
        Action refreshListsAction)
    {
        refreshListsAction();
        if (flowCoordinator == null || _isTransitioning || BeatSaberUI.MainFlowCoordinator == null) return;

        _isTransitioning = true;
        try
        {
            BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(flowCoordinator, () =>
            {
                if (_restartRoutine != null)
                {
                    SharedCoroutineStarter.Instance.StopCoroutine(_restartRoutine);
                }
                _restartRoutine = SharedCoroutineStarter.Instance.StartCoroutine(RestartAfterDelayRoutine(flowCoordinator));
            }, ViewController.AnimationDirection.Horizontal, false);
        }
        catch
        {
            _isTransitioning = false;
            throw;
        }
    }

    private IEnumerator RestartAfterDelayRoutine(FcSplashFlowCoordinator flowCoordinator)
    {
        try
        {
            yield return new WaitForSecondsRealtime(0.02f);
            if (flowCoordinator != null && BeatSaberUI.MainFlowCoordinator != null)
            {
                BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(flowCoordinator);
            }
        }
        finally
        {
            _restartRoutine = null;
            _isTransitioning = false;
        }
    }

    private static (CustomListTableData? imageTable, CustomListTableData? audioTable) ResolveTables(Component hostComponent)
    {
        CustomListTableData? imageTable = null;
        CustomListTableData? audioTable = null;

        CustomListTableData[] allTables = hostComponent.GetComponentsInChildren<CustomListTableData>(true);
        for (int i = 0; i < allTables.Length; i++)
        {
            CustomListTableData table = allTables[i];
            if (table == null) continue;

            if (string.Equals(table.name, "imageList", StringComparison.OrdinalIgnoreCase))
            {
                imageTable = table;
            }
            else if (string.Equals(table.name, "audioList", StringComparison.OrdinalIgnoreCase))
            {
                audioTable = table;
            }
        }

        if (imageTable == null && allTables.Length >= 1)
        {
            imageTable = allTables[0];
        }

        if (audioTable == null && allTables.Length >= 2)
        {
            audioTable = allTables[1] != imageTable ? allTables[1] : null;
        }

        return (imageTable, audioTable);
    }

    private IEnumerator ParseAndRefreshRoutine(
        Component hostComponent,
        Action clearBoundComponents,
        Action notifyBoundProperties,
        Action<CustomListTableData?, CustomListTableData?> assignTables)
    {
        try
        {
            yield return null;
            if (hostComponent == null || hostComponent.gameObject == null) yield break;

            clearBoundComponents();

            BSMLHelper.ParseFromCache(hostComponent.gameObject, hostComponent, "FcImageAudioViewController.bsml");

            yield return null;
            if (hostComponent == null || hostComponent.gameObject == null) yield break;

            notifyBoundProperties();

            var (imageTable, audioTable) = ResolveTables(hostComponent);
            assignTables(imageTable, audioTable);

            imageTable?.TableView?.ReloadData();
            audioTable?.TableView?.ReloadData();

            if (hostComponent.transform is RectTransform rectTransform)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);
            }
        }
        finally
        {
            _rebuildRoutine = null;
        }
    }
}