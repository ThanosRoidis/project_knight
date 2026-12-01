using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Campaign", menuName = "Scriptable Objects/Campaign Scenario")]
public class CampaignScenario : ScriptableObject
{
    public List<ShiftData> shifts = new List<ShiftData>();
}
