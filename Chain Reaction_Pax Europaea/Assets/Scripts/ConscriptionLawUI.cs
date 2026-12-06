using System;
using TMPro;
using UnityEngine;

public class ConscriptionLawUI : MonoBehaviour
{
    [SerializeField] private State currentState;

    [SerializeField] private ConscriptionLawData volunteerOnlyLaw;
    [SerializeField] private ConscriptionLawData limitedConscriptionLaw;
    [SerializeField] private ConscriptionLawData extensiveConscriptionLaw;
    [SerializeField] private ConscriptionLawData allAdultsServeLaw;

    [Serializable]
    public struct LawRowUI
    {
        public ConscriptionLawData lawData;
        public TextMeshProUGUI costText;
    }
    [SerializeField] private LawRowUI[] lawRows;

    private void OnEnable()
    {
        if (currentState != null)
        {
            currentState.OnStateDataChanged += RefreshLawsUI;
            RefreshLawsUI();
        }
    }

    private void OnDisable()
    {
        if (currentState != null)
        {
            currentState.OnStateDataChanged -= RefreshLawsUI;
        }
    }

    public void RefreshLawsUI()
    {
        if (currentState == null || lawRows == null) return;

        foreach (var row in lawRows)
        {
            if (row.lawData == null || row.costText == null) continue;

            bool isSelected = currentState.currentLaw == row.lawData;

            if (isSelected)
            {
                row.costText.text = "ACTIVE";
            }
            else
            {
                row.costText.text = row.lawData.politicalPowerCost.ToString();
            }
        }
    }

    public void SelectVolunteerLaw()
    {
        currentState?.TryChangeConscriptionLaw(volunteerOnlyLaw);
    }

    public void SelectLimitedConLaw()
    {
        currentState?.TryChangeConscriptionLaw(limitedConscriptionLaw);
    }

    public void SelectExtensiveConLaw()
    {
        currentState?.TryChangeConscriptionLaw(extensiveConscriptionLaw);
    }

    public void SelectAllAdultsServeLaw()
    {
        currentState?.TryChangeConscriptionLaw(allAdultsServeLaw);
    }
}
