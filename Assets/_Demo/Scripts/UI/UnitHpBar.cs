using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class UnitHpBar : MonoBehaviour
{
    public bool autoHide;
    public SpriteRenderer hpBar;
    public SpriteRenderer hpBarEffect;

    private Vector2 hpBarSize;
    private Tween hpBarEffectTweener;
    private IEnumerator ieAutoHide;

    private void Awake()
    {
        hpBarSize = hpBar.size;
        gameObject.SetActive(!autoHide);
    }

    public void Reset()
    {
        if (hpBarEffectTweener != null)
            hpBarEffectTweener.Kill();

        hpBar.size = hpBarSize;
        hpBarEffect.size = hpBarSize;
    }

    public void SetHpBarValueByPercent(float scale)
    {
        if (scale > 1f)
            scale = 1f;

        gameObject.SetActive(true);

        if (ieAutoHide != null)
            StopCoroutine(ieAutoHide);

        if (hpBarEffectTweener != null)
            hpBarEffectTweener.Kill();

        Vector2 sz = hpBar.size;
        sz.x = hpBarSize.x * scale;
        hpBar.size = sz;

        sz = hpBarEffect.size;

        hpBarEffectTweener = DOTween.To(
            () => hpBarEffect.size.x,
            x =>
            {
                sz.x = x;
                hpBarEffect.size = sz;
            },
            hpBar.size.x,
            0.5f
        ).SetEase(Ease.Linear).SetSpeedBased();

        if (autoHide)
        {
            ieAutoHide = AutoHide();
            StartCoroutine(ieAutoHide);
        }
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        Reset();
    }

    private IEnumerator AutoHide()
    {
        yield return Yielder.Get(2f);

        gameObject.SetActive(false);
    }
}