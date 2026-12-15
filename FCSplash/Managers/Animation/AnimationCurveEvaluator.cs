using System;
using UnityEngine;

namespace FCSplash.Managers.Animation;

internal static class AnimationCurveEvaluator
{
    internal enum CurveKind
    {
        Linear,
        EaseInQuad,
        EaseOutQuad,
        EaseInOutQuad,
        EaseOutBack,
        Elastic,
        Bounce,
        JackpotSpin
    }

    internal const float JackpotMinScale = 0.002f;

    internal static CurveKind ParseCurveKind(string? animType)
    {
        if (string.IsNullOrEmpty(animType))
        {
            return CurveKind.Linear;
        }

        string normalized = animType!.Replace(" ", string.Empty);

        if (normalized.Equals("Linear", StringComparison.OrdinalIgnoreCase))
            return CurveKind.Linear;
        if (normalized.Equals("EaseInQuad", StringComparison.OrdinalIgnoreCase))
            return CurveKind.EaseInQuad;
        if (normalized.Equals("EaseOutQuad", StringComparison.OrdinalIgnoreCase))
            return CurveKind.EaseOutQuad;
        if (normalized.Equals("EaseInOutQuad", StringComparison.OrdinalIgnoreCase))
            return CurveKind.EaseInOutQuad;
        if (normalized.Equals("EaseOutBack", StringComparison.OrdinalIgnoreCase))
            return CurveKind.EaseOutBack;
        if (normalized.Equals("Elastic", StringComparison.OrdinalIgnoreCase))
            return CurveKind.Elastic;
        if (normalized.Equals("Bounce", StringComparison.OrdinalIgnoreCase))
            return CurveKind.Bounce;
        if (normalized.Equals("JackpotSpin", StringComparison.OrdinalIgnoreCase))
            return CurveKind.JackpotSpin;

        return CurveKind.Linear;
    }

    internal static float EvaluateCurve(float progress, string animType)
    {
        return EvaluateCurve(progress, ParseCurveKind(animType));
    }

    internal static float EvaluateElasticSpring(float t)
    {
        if (t <= 0f) return 0f;
        if (t >= 1f) return 1f;
        return Mathf.Pow(2f, -10f * t)
            * Mathf.Sin((t - 0.075f) * (2f * Mathf.PI) / 0.3f)
            + 1f;
    }

    internal static float EvaluateCurve(float progress, CurveKind curveKind)
    {
        switch (curveKind)
        {
            case CurveKind.Linear:
                return progress;

            case CurveKind.EaseInQuad:
                return progress * progress;

            case CurveKind.EaseOutQuad:
                return progress * (2f - progress);

            case CurveKind.EaseInOutQuad:
                return progress < 0.5f
                    ? 2f * progress * progress
                    : -1f + (4f - 2f * progress) * progress;

            case CurveKind.EaseOutBack:
            {
                const float c1 = 1.70158f;
                const float c3 = c1 + 1f;
                float p = progress - 1f;
                return 1f + c3 * p * p * p + c1 * p * p;
            }

            case CurveKind.Elastic:
                return EvaluateElasticSpring(progress);

            case CurveKind.Bounce:
            {
                const float n1 = 7.5625f;
                const float d1 = 2.75f;
                if (progress < 1f / d1)
                    return n1 * progress * progress;
                if (progress < 2f / d1)
                {
                    progress -= 1.5f / d1;
                    return n1 * progress * progress + 0.75f;
                }
                if (progress < 2.5f / d1)
                {
                    progress -= 2.25f / d1;
                    return n1 * progress * progress + 0.9375f;
                }
                progress -= 2.625f / d1;
                return n1 * progress * progress + 0.984375f;
            }

            case CurveKind.JackpotSpin:
                return Mathf.Lerp(JackpotMinScale, 1f, Mathf.Clamp01(progress));

            default:
                return progress;
        }
    }
}