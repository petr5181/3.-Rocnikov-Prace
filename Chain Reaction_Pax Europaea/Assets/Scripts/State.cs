using System;
using System.Numerics;
using Unity.VisualScripting;
using UnityEngine;

public class State : MonoBehaviour
{
    [SerializeField] public string stateName;
    [SerializeField] public int politicalpower;
    [SerializeField] public int Weeklypoliticalpower;
    [SerializeField] public int manpower;
    [SerializeField] public int weeklyManpower;
    [SerializeField] public int guns;
    [SerializeField] public int weeklyGuns;
    [SerializeField] public int stability;
    [SerializeField] public int weeklyStability;
    [SerializeField] public int warsupport;
    [SerializeField] public int weeklyWarsupport;

    public ConscriptionLawData currentLaw;
    public bool isAtWar = false;

    public event Action OnStateDataChanged;
    public int TotalWeeklyManpower => weeklyManpower + (currentLaw != null ? currentLaw.weeklyManpowerBonus : 0);

    private void OnMouseDown()
    {
        Debug.Log($"kliknul jsi na stát: {stateName}");
    }

    private void OnEnable()
    {
        TimeManager.OnWeekPassed += AddWeeklyResources;
    }

    private void AddWeeklyResources()
    {
        if (politicalpower != 2000)
        {
            politicalpower += Weeklypoliticalpower;
        }
        if (stability != 100)
        {
            stability += weeklyStability;
        }
        if (warsupport != 100)
        {
            warsupport += weeklyWarsupport;
        }
        manpower += TotalWeeklyManpower;
        guns += weeklyGuns;

        OnStateDataChanged?.Invoke();
    }

    public bool CanChangeLaw(ConscriptionLawData newLaw)
    {
        if (newLaw == currentLaw) return false;
        if (politicalpower < newLaw.politicalPowerCost) return false;
        if (warsupport < newLaw.requiredWarSupport) return false;

        return true;
    }

    public void TryChangeConscriptionLaw(ConscriptionLawData newLaw)
    {
        if (CanChangeLaw(newLaw) == false) return;

        politicalpower -= newLaw.politicalPowerCost;
        currentLaw = newLaw;

        OnStateDataChanged?.Invoke();
        Debug.Log("Změnil jsi zákon");
    }
}
