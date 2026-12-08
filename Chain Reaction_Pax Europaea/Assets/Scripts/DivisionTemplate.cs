using UnityEngine;

[CreateAssetMenu(fileName = "NewDivisonTemplate", menuName = "Chain Reaction/DivisionTemplate")]
public class DivisionTemplate : ScriptableObject
{
    public string divisionName = "Infantry Divison";
    public Sprite Icon;
    public GameObject divisionPrefab;

    public int hp;
    public int softAttack;
    public int defense;
    public float movementSpeed;

    public int manpowerCost;
    public int gunsCost;
    public int weeklyMoneyCost;
    public float trainingTime;
}
