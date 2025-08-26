using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextDamage : MonoBehaviour
{
    public bool isPrespawn;
    public TextMeshPro text;

    [Header("NORMAL")]
    public float normalDmgTextSize;

    public Color normalDmgColor;

    [Header("CRIT")]
    public float warningDmgTextSize;

    public Color warningDmgColor;

    [Header("DANGER")]
    public float dangerDmgTextSize;

    public Color dangerDmgColor;

    private void Start()
    {
        if (isPrespawn)
            Deactive();
    }

    public void Active(Vector3 position, float damage, TextDamageType type)
    {
        switch (type)
        {
            case TextDamageType.Normal:
                text.fontSize = normalDmgTextSize;
                text.color = normalDmgColor;
                break;
            case TextDamageType.Warning:
                text.fontSize = warningDmgTextSize;
                text.color = warningDmgColor;
                break;
            case TextDamageType.Danger:
                text.fontSize = dangerDmgTextSize;
                text.color = dangerDmgColor;
                break;
        }

        transform.position = position;
        text.text = Mathf.RoundToInt(damage).ToString();
        gameObject.SetActive(true);
    }

    public void Deactive()
    {
        text.text = string.Empty;
        EffectController.Instance.StoreTextDamage(this);
        gameObject.SetActive(false);
    }
}