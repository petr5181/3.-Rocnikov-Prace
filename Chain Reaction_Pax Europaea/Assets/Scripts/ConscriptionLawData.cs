using UnityEngine;

public enum LawType
{
    VolunteerOnly,
    LimitedConscription,
    ExtensiveCoscription,
    AllAdultsServe
}

[CreateAssetMenu(fileName = "NewConscriptionLaw", menuName = "Chain Reaction/Conscription Law")]
public class ConscriptionLawData : ScriptableObject
{
    public LawType lawType;
    public string lawName;

    public int politicalPowerCost = 150;
    public int weeklyManpowerBonus = 1000;

    public int requiredWarSupport = 0;
}
