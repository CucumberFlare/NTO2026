using UnityEngine;

[CreateAssetMenu(fileName = "NewPatient", menuName = "NewPatient")]
public class s_PatientData : ScriptableObject
{
    public string patientName;
    public bool isNightPatient;

    public Sprite sickSprite;
    public Sprite healthySprite;

    [TextArea(2, 5)]
    public string sickText;
    [TextArea(2, 5)]
    public string hintText;
    [TextArea(2, 5)]
    public string successText;
    [TextArea(2, 5)]
    public string failText;

    public string DiseaseName;
    public string ItemName;
    public bool isRareRequired;

    public int Coins = 10;
    public int rewardReputation = 5;
}
