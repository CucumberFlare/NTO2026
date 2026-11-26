using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewPatient", menuName = "NewPatient")]
public class s_PatientData : ScriptableObject
{
    public string patientName;
    public bool isNightPatient;
    public Sprite patientSprite;
    [SerializeField] public AudioClip PatientSound;
    [SerializeField] public AudioClip SuccessSound;

    [TextArea(2, 5)]
    public string sickText;
    [TextArea(2, 5)]
    public string hintText;
    [TextArea(2, 5)]
    public string successText;
    [TextArea(2, 5)]
    public string failText;

    public List<string> requiredItems;
    public bool isRareRequired;
    public bool givesRareItem;

    public int Coins = 10;
    public int rewardReputation = 5;

    
}
