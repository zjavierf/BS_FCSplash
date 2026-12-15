using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace FCSplash.Utils.Gifs;

public class GifAnimator : MonoBehaviour
{
    private readonly Dictionary<float, WaitForSeconds> _delayWaits = new();

    private List<Sprite> _frames = new();
    private List<float> _delays = new();
    private Image? _targetImage;
    private int _currentIndex;
    private Coroutine? _animationRoutine;

    public void Initialize(List<Sprite> frames, List<float> delays, Image targetImage)
    {
        _frames = frames;
        _delays = delays;
        _targetImage = targetImage;
        RestartAnimation();
    }

    private void OnEnable() => RestartAnimation();

    private void OnDisable()
    {
        if (_animationRoutine != null)
        {
            StopCoroutine(_animationRoutine);
            _animationRoutine = null;
        }
    }

    private void RestartAnimation()
    {
        if (_animationRoutine != null)
        {
            StopCoroutine(_animationRoutine);
            _animationRoutine = null;
        }

        _currentIndex = 0;
        if (_frames.Count > 0 && _targetImage != null)
        {
            _targetImage.sprite = _frames[0];
        }

        if (_frames.Count > 1 && isActiveAndEnabled)
        {
            _animationRoutine = StartCoroutine(PlayAnimation());
        }
    }

    private WaitForSeconds GetWait(float rawDelay)
    {
        float delay = rawDelay > 0f ? rawDelay : 0.1f;
        if (!_delayWaits.TryGetValue(delay, out WaitForSeconds? wait))
        {
            wait = new WaitForSeconds(delay);
            _delayWaits[delay] = wait;
        }
        return wait;
    }

    private IEnumerator PlayAnimation()
    {
        while (_frames.Count > 1 && _targetImage != null)
        {
            float delay = _currentIndex < _delays.Count ? _delays[_currentIndex] : 0.1f;
            yield return GetWait(delay);

            if (_frames.Count <= 1 || _targetImage == null)
            {
                break;
            }

            _currentIndex = (_currentIndex + 1) % _frames.Count;
            _targetImage.sprite = _frames[_currentIndex];
        }

        _animationRoutine = null;
    }
}