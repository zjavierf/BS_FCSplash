using FCSplash.Configuration;
using FCSplash.Managers.Spawning;
using UnityEngine;

namespace FCSplash.Managers.Animation;

public class SplashHoverMotion : MonoBehaviour
{
    private const float HoverSpeed = 2.2f;
    private const float HoverAmplitude = 0.035f;
    private const float TiltSpeed = 1.6f;
    private const float TiltMaxAngle = 4.5f;

    private Transform? _targetTransform;
    private SplashAnimator? _cachedAnimator;
    private Vector3 _baseLocalPosition;
    private Vector3 _baseLocalEulerAngles;
    private Vector3 _desiredPos;
    private Vector3 _desiredEuler;
    private float _hoverPhase;
    private float _tiltPhase;
    private bool _active;

    public void Initialize(
        Transform targetTransform,
        Vector3 baseLocalPosition)
    {
        Initialize(targetTransform, baseLocalPosition, Vector3.zero);
    }

    public void Initialize(
        Transform targetTransform,
        Vector3 baseLocalPosition,
        Vector3 baseLocalEulerAngles)
    {
        _targetTransform = targetTransform;
        _cachedAnimator = SplashPool.PooledAnimator;
        _baseLocalPosition = baseLocalPosition;
        _baseLocalEulerAngles = baseLocalEulerAngles;
        _desiredPos = baseLocalPosition;
        _desiredEuler = baseLocalEulerAngles;
        _hoverPhase = 0f;
        _tiltPhase = 0f;
        _active = _targetTransform != null;
        enabled = _active;

        if (_targetTransform != null)
        {
            _targetTransform.localPosition = _baseLocalPosition;
            _targetTransform.localEulerAngles = _baseLocalEulerAngles;
        }
    }

    public void ResetPosition()
    {
        _active = false;
        _hoverPhase = 0f;
        _tiltPhase = 0f;

        if (_targetTransform != null)
        {
            _targetTransform.localPosition = _baseLocalPosition;
            _targetTransform.localEulerAngles = _baseLocalEulerAngles;
        }

        enabled = false;
    }

    public void ResetTilt()
    {
        _tiltPhase = 0f;
        if (_targetTransform != null)
        {
            _targetTransform.localEulerAngles = _baseLocalEulerAngles;
        }
    }

    private void OnDisable()
    {
        _active = false;
        if (_targetTransform != null)
        {
            _targetTransform.localPosition = _baseLocalPosition;
            _targetTransform.localEulerAngles = _baseLocalEulerAngles;
        }
    }

    private void Update()
    {
        if (!_active || _targetTransform == null)
        {
            enabled = false;
            return;
        }

        var genCfg = PluginConfig.Instance.General;
        var animCfg = PluginConfig.Instance.Animation;

        _desiredPos.x = _baseLocalPosition.x;
        _desiredPos.z = _baseLocalPosition.z;
        if (genCfg.EnableMod && animCfg.EnableHoverMotion)
        {
            _hoverPhase += Time.deltaTime * HoverSpeed;
            _desiredPos.y = _baseLocalPosition.y + Mathf.Sin(_hoverPhase) * HoverAmplitude;
        }
        else
        {
            _desiredPos.y = _baseLocalPosition.y;
        }

        if (_targetTransform.localPosition != _desiredPos)
        {
            _targetTransform.localPosition = _desiredPos;
        }

        SplashAnimator? animator = _cachedAnimator ?? SplashPool.PooledAnimator;
        bool animatorBusy = animator != null && !animator.IsAnimationComplete;

        if (!animatorBusy)
        {
            _desiredEuler.x = _baseLocalEulerAngles.x;
            _desiredEuler.z = _baseLocalEulerAngles.z;
            if (genCfg.EnableMod && animCfg.EnableTiltMotion)
            {
                _tiltPhase += Time.deltaTime * TiltSpeed;
                _desiredEuler.y = _baseLocalEulerAngles.y + Mathf.Sin(_tiltPhase) * TiltMaxAngle;
            }
            else
            {
                _desiredEuler.y = _baseLocalEulerAngles.y;
            }

            if (_targetTransform.localEulerAngles != _desiredEuler)
            {
                _targetTransform.localEulerAngles = _desiredEuler;
            }
        }
    }
}