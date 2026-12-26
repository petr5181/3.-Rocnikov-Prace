using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FeetDivision : MonoBehaviour
{
    public static FeetDivision Selected { get; private set; }

    [SerializeField] private Sprite[] moveFrames;

    private Province currentProvince;
    private DivisionTemplate template;
    private SpriteRenderer iconRenderer;
    private float baseAlpha;
    private Coroutine moveRoutine;
    private Coroutine blinkRoutine;

    public string divisionName;
    public int hp;
    public int softAttack;
    public int defense;
    public float movementSpeed;
    public int weeklyMoneyCost;

    public void Initialize(DivisionTemplate divisionTemplate)
    {
        if (divisionTemplate == null) return;

        template = divisionTemplate;
        divisionName = template.divisionName;
        hp = template.hp;
        softAttack = template.softAttack;
        defense = template.defense;
        movementSpeed = template.movementSpeed;
        weeklyMoneyCost = template.weeklyMoneyCost;

        iconRenderer = GetComponentInChildren<SpriteRenderer>();
        if (iconRenderer != null)
        {
            baseAlpha = iconRenderer.color.a;
            if (template.Icon != null)
            {
                iconRenderer.sprite = template.Icon;
            }
        }

        if (currentProvince == null)
        {
            Province nearest = FindNearestProvince();
            if (nearest != null)
            {
                SetStartProvince(nearest);
            }
        }
    }

    private Province FindNearestProvince()
    {
        Province[] allProvinces = FindObjectsByType<Province>(FindObjectsSortMode.None);
        Province best = null;
        float bestDist = float.MaxValue;

        foreach (Province p in allProvinces)
        {
            if (p == null) continue;
            float dist = Vector2.Distance(transform.position, p.GetCenter(transform.position.z));
            if (dist < bestDist)
            {
                bestDist = dist;
                best = p;
            }
        }

        return best;
    }

    public void SetStartProvince(Province startProvince)
    {
        if (startProvince == null) return;
        currentProvince = startProvince;
        transform.position = startProvince.GetCenter(transform.position.z);
    }

    private void Update()
    {
        if (Selected != this) return;

        Mouse mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.rightButton.wasPressedThisFrame)
        {
            Vector2 screenPos = mouse.position.ReadValue();
            if (TryGetTargetProvince(screenPos, out Province targetProvince))
            {
                if (currentProvince == null)
                {
                    Debug.LogWarning($"[{divisionName}] Chybí currentProvince – zavolej SetStartProvince při spawnu.");
                    return;
                }

                List<Province> route = ProvincePathfinder.FindPath(currentProvince, targetProvince);
                if (route.Count > 0)
                {
                    Debug.Log($"[{divisionName}] Cesta z {currentProvince.name} do {targetProvince.name} ({route.Count} kroků)");
                    if (moveRoutine != null) StopCoroutine(moveRoutine);
                    moveRoutine = StartCoroutine(MoveAlongProvinces(route));
                }
                else
                {
                    Debug.Log($"[{divisionName}] Cíl je stejná provincie nebo není cesta.");
                }
            }
            else
            {
                Debug.LogWarning($"[{divisionName}] Pravý klik netrefil žádnou provincii.");
            }
        }
    }

    private bool TryGetTargetProvince(Vector2 screenPos, out Province province)
    {
        province = null;
        if (Camera.main == null) return false;

        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction);
        if (hit.collider == null) return false;

        province = hit.collider.GetComponent<Province>();
        if (province == null)
        {
            province = hit.collider.GetComponentInParent<Province>();
        }

        return province != null;
    }

    private IEnumerator MoveAlongProvinces(List<Province> route)
    {
        if (route == null || route.Count == 0)
        {
            moveRoutine = null;
            yield break;
        }

        TimeManager timeManager = FindAnyObjectByType<TimeManager>();

        foreach (Province nextProvince in route)
        {
            if (nextProvince == null) continue;

            Vector3 nextPos = nextProvince.GetCenter(transform.position.z);
            float distance = Vector3.Distance(transform.position, nextPos);
            int daysNeeded = Mathf.Max(1, Mathf.CeilToInt(distance / Mathf.Max(movementSpeed, 0.1f)));
            int daysPassed = 0;

            bool dayTicked = false;
            Action onDay = () => dayTicked = true;
            TimeManager.OnDayPassed += onDay;

            Debug.Log($"[{divisionName}] Mířím do {nextProvince.name} ({daysNeeded} dnů)");

            while (daysPassed < daysNeeded)
            {
                if (timeManager == null || !timeManager.IsTimeStopped)
                {
                    if (dayTicked)
                    {
                        dayTicked = false;
                        daysPassed++;
                        Debug.Log($"[{divisionName}] Uběhl den ({daysPassed}/{daysNeeded}) směrem na {nextProvince.name}");
                    }
                }
                else
                {
                    dayTicked = false;
                }

                yield return null;
            }

            TimeManager.OnDayPassed -= onDay;

            transform.position = nextPos;
            currentProvince = nextProvince;
            Debug.Log($"[{divisionName}] Objevil se na {nextProvince.name}");
        }

        moveRoutine = null;
    }

    public void OnMouseDown()
    {
        Selected = this;
        Debug.Log($"[{divisionName}] Vybráno");

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowDivisionStats(template);
        }

        if (iconRenderer == null) return;
        if (blinkRoutine != null) StopCoroutine(blinkRoutine);
        blinkRoutine = StartCoroutine(Blink(0.3f));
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

        blinkRoutine = null;
    }
    public void Discard()
    {
        StopAllCoroutines();

        if (Selected == this)
        {
            Selected = null;
        }

        Destroy(gameObject);
    }
}