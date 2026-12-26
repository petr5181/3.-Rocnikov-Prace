using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TimeManager : MonoBehaviour
{
    public static event Action OnWeekPassed;
    public static event Action OnDayPassed;
    public bool IsTimeStopped => timeStopped;

    [SerializeField] private float secondsPerDay = 1f;
    [SerializeField] private TextMeshProUGUI dateText;
    private DateTime currentDate = new DateTime(1900, 1, 1);
    private float timer;
    private bool timeStopped;
    private float gameSpeed = 1;
    private float dayCount = 0;

    private void Start()
    {
        timeStopped = true;
    }

    void Update()
    {
        if (timeStopped == true) return;
        
        timer += Time.deltaTime * gameSpeed;
        if (timer >= secondsPerDay)
        {
            timer -= secondsPerDay;
            currentDate = currentDate.AddDays(1);
            UpdateDateText();
            OnDayPassed?.Invoke();
            DayChange();
        }
    }

    private void UpdateDateText()
    {
        if (dateText != null)
        {
            dateText.text = currentDate.ToString("yyyy. MM. dd.");
        }
    }

    private void DayChange()
    {
        dayCount++;

        if (dayCount == 7)
        {
            dayCount = 0;
            OnWeekPassed?.Invoke();
        }
    }

    public void StopDate()
    {
        timeStopped = true;
    }

    public void StartDate()
    {
        timeStopped = false;
    }

    public void SpeedUpTime()
    {
        if (gameSpeed < 6)
        {
            gameSpeed += 1;
        }
    }

    public void SlowDownTime()
    {
        if (gameSpeed > 1)
        {
            gameSpeed -= 1;
        }
    }
}
