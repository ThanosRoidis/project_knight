using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Campaign", menuName = "Knight/Campaign Scenario")]
public class CampaignScenario : ScriptableObject
{
    public List<ShiftData> shifts = new List<ShiftData>();
}
