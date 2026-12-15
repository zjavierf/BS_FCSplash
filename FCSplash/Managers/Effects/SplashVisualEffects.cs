using System;
using System.Collections.Generic;
using System.Reflection;
using FCSplash.Configuration;
using HarmonyLib;
using UnityEngine;

namespace FCSplash.Managers;

public class SplashVisualEffects
{
    private static readonly FieldInfo? LightsColorField =
        AccessTools.Field(typeof(FireworkItemController), "_lightsColor");

    private static readonly FieldInfo? RandomizeColorField =
        AccessTools.Field(typeof(FireworkItemController), "_randomizeColor");

    private static readonly FieldInfo? ParticleSystemsField =
        AccessTools.Field(typeof(FireworkItemController), "_particleSystems");

    private static readonly FieldInfo? EntryParticleSystemField =
        AccessTools.Field(AccessTools.Inner(typeof(FireworkItemController), "FireworkItemParticleSystem"), "_particleSystem")
        ?? AccessTools.Field(typeof(FireworkItemController), "_particleSystem");

    private readonly List<ParticleSystem> _cachedParticleSystems = new();

    private GameObject? _cachedFireworkTemplate;
    private GameObject? _pooledFireworkInstance;
    private FireworkItemController? _pooledFireworkController;
    private float _disableAtTime = -1f;

    public void TriggerFireworkEffect(Vector3 position)
    {
        if (!PluginConfig.Instance.General.EnableMod || !PluginConfig.Instance.Particles.EnableFireworks)
        {
            return;
        }

        try
        {
            GameObject? previousTemplate = _cachedFireworkTemplate;
            GameObject? template = ResolveFireworkTemplate();
            if (template == null) return;

            if (_pooledFireworkInstance != null && previousTemplate != template)
            {
                UnityEngine.Object.Destroy(_pooledFireworkInstance);
                _pooledFireworkInstance = null;
                _pooledFireworkController = null;
                _cachedParticleSystems.Clear();
            }

            if (_pooledFireworkInstance == null)
            {
                _pooledFireworkInstance = UnityEngine.Object.Instantiate(template, position, Quaternion.identity);
                UnityEngine.Object.DontDestroyOnLoad(_pooledFireworkInstance);
                _pooledFireworkController = _pooledFireworkInstance.GetComponent<FireworkItemController>();
                CacheParticleSystems(_pooledFireworkController);
            }

            if (_pooledFireworkInstance == null) return;

            _pooledFireworkInstance.transform.SetPositionAndRotation(position, Quaternion.identity);
            _pooledFireworkInstance.SetActive(true);

            if (_pooledFireworkController != null)
            {
                ApplyCustomColor(_pooledFireworkController, PluginConfig.Instance.Particles.FireworkColor);
                _pooledFireworkController.Fire();
            }

            _disableAtTime = Time.time + 5.0f;
        }
        catch (Exception ex)
        {
            _cachedFireworkTemplate = null;
            Plugin.Log.Error($"SplashVisualEffects: Failed to trigger firework effect: {ex.Message}");
        }
    }

    public void UpdatePool()
    {
        if (_pooledFireworkInstance != null && _pooledFireworkInstance.activeSelf && _disableAtTime >= 0f && Time.time >= _disableAtTime)
        {
            _pooledFireworkInstance.SetActive(false);
            _disableAtTime = -1f;
        }
    }

    public void CleanupPool()
    {
        if (_pooledFireworkInstance != null)
        {
            UnityEngine.Object.Destroy(_pooledFireworkInstance);
            _pooledFireworkInstance = null;
            _pooledFireworkController = null;
        }

        _cachedFireworkTemplate = null;
        _cachedParticleSystems.Clear();
        _disableAtTime = -1f;
    }

    private GameObject? ResolveFireworkTemplate()
    {
        if (_cachedFireworkTemplate != null)
        {
            return _cachedFireworkTemplate;
        }

        FireworkItemController[] controllers = Resources.FindObjectsOfTypeAll<FireworkItemController>();
        for (int i = 0; i < controllers.Length; i++)
        {
            FireworkItemController controller = controllers[i];
            if (controller != null && controller.gameObject != null)
            {
                _cachedFireworkTemplate = controller.gameObject;
                return _cachedFireworkTemplate;
            }
        }

        return null;
    }

    private void CacheParticleSystems(FireworkItemController? controller)
    {
        _cachedParticleSystems.Clear();
        if (controller == null || ParticleSystemsField == null || EntryParticleSystemField == null)
        {
            return;
        }

        if (ParticleSystemsField.GetValue(controller) is Array systems)
        {
            for (int i = 0; i < systems.Length; i++)
            {
                object? entry = systems.GetValue(i);
                if (entry == null) continue;

                if (EntryParticleSystemField.GetValue(entry) is ParticleSystem ps && ps != null)
                {
                    _cachedParticleSystems.Add(ps);
                }
            }
        }
    }

    private void ApplyCustomColor(FireworkItemController controller, Color customColor)
    {
        RandomizeColorField?.SetValue(controller, false);
        LightsColorField?.SetValue(controller, customColor);

        if (_cachedParticleSystems.Count > 0)
        {
            ParticleSystem.MinMaxGradient gradient = new(customColor);
            for (int i = 0; i < _cachedParticleSystems.Count; i++)
            {
                ParticleSystem ps = _cachedParticleSystems[i];
                if (ps == null) continue;

                var main = ps.main;
                main.startColor = gradient;
            }
        }
    }
}