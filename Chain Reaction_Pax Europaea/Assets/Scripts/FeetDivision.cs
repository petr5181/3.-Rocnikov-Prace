using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class FeetDivision : MonoBehaviour
{
    private SpriteRenderer iconRenderer;
    private float baseAlpha;

    public string divisionName;
    public int hp;
    public int softAttack;
    public int defense;
    public float movementSpeed;
    public int weeklyMoneyCost;

    public void Initialize(DivisionTemplate template)
    {
        if (template == null) return;

        divisionName = template.divisionName;
        hp = template.hp;
        softAttack = template.softAttack;
        defense = template.defense;
        movementSpeed = template.movementSpeed;
        weeklyMoneyCost = template.weeklyMoneyCost;

        iconRenderer = GetComponentInChildren<SpriteRenderer>();
        if (iconRenderer == null) return;

        baseAlpha = iconRenderer.color.a;
        if (template?.Icon != null)
        {
            iconRenderer.sprite = template.Icon;
        }
    }

    public void OnMouseDown()
    {
        Debug.Log("Klikl jsi na divizi");
        if (iconRenderer == null) return;
        StopAllCoroutines();
        StartCoroutine(Blink(0.3f));
    }

    private IEnumerator Blink(float duration)
    {
        float lowAlpha = 20f / 255f;
        float[] targets = { lowAlpha, baseAlpha };
        Color c = iconRenderer.color;

        foreach (float target in targets)
        {
            float speed = Mathf.Abs(c.a - target) / Mathf.Max(duration, 0.01f);
            while (!Mathf.Approximately(c.a, target))
            {
                c.a = Mathf.MoveTowards(c.a, target, speed * Time.deltaTime);
                iconRenderer.color = c;
                yield return null;
            }
        }
    }
}