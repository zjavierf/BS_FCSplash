using UnityEngine;

namespace FCSplash.Managers.Animation;

internal sealed class SpinAndSquashProcessor
{
    private const float JackpotBaseSpinSpeed = 1440f;
    private const float BounceWindowSeconds = 1.15f;
    private const float BounceAmplitude = 0.42f;
    private const float SlowRampDurationSeconds = 0.3f;
    private const float SlowStartSpeed = 3.2f;
    private const float NormalBounceSpeed = 16f;
    private const float PerBounceDecayFactor = 0.62f;

    private float _spinAngleY;
    private float _spinStartAngleY;
    private float _spinTargetAngleY;
    private float _windowElapsed;
    private float _bouncePhase;

    internal float SpinAngleY => _spinAngleY;

    internal void Reset()
    {
        _spinAngleY = 0f;
        _spinStartAngleY = 0f;
        _spinTargetAngleY = 0f;
        _windowElapsed = 0f;
        _bouncePhase = 0f;
    }

    internal Vector3 ComputeEndSquashStretch(
        float progress,
        float dt,
        float duration,
        bool bouncinessEnabled,
        AnimationCurveEvaluator.CurveKind curveKind)
    {
        if (!bouncinessEnabled || curveKind == AnimationCurveEvaluator.CurveKind.Elastic || progress >= 1f)
        {
            _windowElapsed = 0f;
            _bouncePhase = 0f;
            return Vector3.one;
        }

        float totalSeconds = Mathf.Max(0.01f, duration);
        float remainingSeconds = (1f - Mathf.Clamp01(progress)) * totalSeconds;

        if (remainingSeconds > BounceWindowSeconds)
        {
            _windowElapsed = 0f;
            _bouncePhase = 0f;
            return Vector3.one;
        }

        float safeDt = Mathf.Max(0f, dt);
        _windowElapsed += safeDt;

        float rampT = Mathf.Clamp01(_windowElapsed / SlowRampDurationSeconds);
        float smoothRamp = rampT * rampT * (3f - 2f * rampT);
        float currentSpeed = Mathf.Lerp(SlowStartSpeed, NormalBounceSpeed, smoothRamp);

        _bouncePhase += safeDt * currentSpeed;

        float bounceCount = Mathf.Max(0f, _bouncePhase / Mathf.PI);
        float decay = Mathf.Pow(PerBounceDecayFactor, bounceCount);

        float endFade = Mathf.Clamp01(remainingSeconds / 0.14f);
        endFade = endFade * endFade * (3f - 2f * endFade);

        float wave = Mathf.Sin(_bouncePhase) * BounceAmplitude * decay * endFade;

        float scaleX = Mathf.Max(0.2f, 1f + wave);
        float scaleY = Mathf.Max(0.2f, 1f - wave * 0.85f);
        return new Vector3(scaleX, scaleY, 1f);
    }

    internal float StepJackpotSpinAngle(float progress, float dt)
    {
        const float settleStart = 0.72f;

        if (progress >= 1f)
        {
            _spinAngleY = _spinTargetAngleY;
            return _spinAngleY;
        }

        if (progress < settleStart)
        {
            float spinFactor = Mathf.Lerp(0.65f, 1.35f, progress / settleStart);
            _spinAngleY += dt * JackpotBaseSpinSpeed * spinFactor;
            _spinStartAngleY = _spinAngleY;
            _spinTargetAngleY = Mathf.Max(
                360f,
                Mathf.Round(_spinAngleY / 360f) * 360f);
            if (_spinTargetAngleY < _spinAngleY)
            {
                _spinTargetAngleY += 360f;
            }
        }
        else
        {
            float settleT = (progress - settleStart) / (1f - settleStart);
            float smoothSettle = settleT * settleT * (3f - 2f * settleT);
            _spinAngleY = Mathf.Lerp(
                _spinStartAngleY,
                _spinTargetAngleY,
                smoothSettle);
        }

        return _spinAngleY;
    }
}