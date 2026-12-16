using FCSplash.Configuration;
using UnityEngine;

namespace FCSplash.Managers.Animation;

public class SplashAnimator : MonoBehaviour
{
    private const float JackpotSpinDuration = 1.0f;

    private readonly SpinAndSquashProcessor _spinAndSquash = new();

    private Transform? _targetTransform;
    private float _globalScale;
    private float _duration;
    private AnimationCurveEvaluator.CurveKind _curveKind = AnimationCurveEvaluator.CurveKind.EaseOutBack;
    private bool _isAnimating;
    private float _animTimer;

    public bool IsAnimationComplete => !_isAnimating;

    public void Initialize(
        Transform targetTransform,
        float globalScale,
        float duration,
        string animType)
    {
        _targetTransform = targetTransform;
        _globalScale = globalScale;
        _curveKind = AnimationCurveEvaluator.ParseCurveKind(animType);
        _duration = _curveKind == AnimationCurveEvaluator.CurveKind.JackpotSpin
            ? JackpotSpinDuration
            : Mathf.Max(0.01f, duration);

        _animTimer = 0f;
        _spinAndSquash.Reset();
        _isAnimating = true;
        enabled = true;

        if (_targetTransform != null)
        {
            _targetTransform.localRotation = Quaternion.identity;
            float initialScale = 0.010f * AnimationCurveEvaluator.EvaluateCurve(0f, _curveKind) * _globalScale;
            _targetTransform.localScale = new Vector3(
                initialScale,
                initialScale,
                initialScale);
        }
    }

    private void Update()
    {
        if (!_isAnimating || _targetTransform == null || !PluginConfig.Instance.General.EnableMod)
        {
            _isAnimating = false;
            enabled = false;
            return;
        }

        float dt = Mathf.Min(Time.deltaTime, 0.1f);
        _animTimer += dt;
        float progress = Mathf.Clamp01(_animTimer / _duration);

        float baseScale = 0.010f * AnimationCurveEvaluator.EvaluateCurve(progress, _curveKind) * _globalScale;
        bool bouncinessEnabled = PluginConfig.Instance.Animation.EnableBounciness;
        Vector3 squashStretch = _spinAndSquash.ComputeEndSquashStretch(
            progress,
            dt,
            _duration,
            bouncinessEnabled,
            _curveKind);

        Vector3 nextScale = progress >= 1f
            ? new Vector3(baseScale, baseScale, baseScale)
            : new Vector3(
                baseScale * squashStretch.x,
                baseScale * squashStretch.y,
                baseScale * squashStretch.z);

        if (_targetTransform.localScale != nextScale)
        {
            _targetTransform.localScale = nextScale;
        }

        Quaternion nextRotation = _curveKind == AnimationCurveEvaluator.CurveKind.JackpotSpin
            ? Quaternion.Euler(0f, progress >= 1f ? _spinAndSquash.SpinAngleY : _spinAndSquash.StepJackpotSpinAngle(progress, dt), 0f)
            : Quaternion.identity;

        if (_targetTransform.localRotation != nextRotation)
        {
            _targetTransform.localRotation = nextRotation;
        }

        if (progress >= 1f)
        {
            _isAnimating = false;
            enabled = false;
        }
    }

    public static float EvaluateCurve(float progress, string animType)
    {
        return AnimationCurveEvaluator.EvaluateCurve(progress, animType);
    }
}