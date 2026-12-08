using UnityEngine;

public class RecruitmentUI : MonoBehaviour
{
    [SerializeField] private State currentState;

    public void SetState(State newState)
    {
        currentState = newState;
    }

    public void OnClickRecruit(DivisionTemplate template)
    {
        if (currentState != null)
        {
            currentState.TryRecruitDivision(template);
        }
    }
}
