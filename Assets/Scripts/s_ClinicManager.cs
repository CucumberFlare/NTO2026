using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class s_ClinicManager : MonoBehaviour
{
    public TextMeshProUGUI dayText;
    public RectTransform dayNightFrame;
    public RectTransform Day;
    public RectTransform Night;

    public SpriteRenderer _Window;
    public Sprite openWindowSprite;
    public Sprite closeWindowSprite;


    private List<s_PatientData> dailyPatients;
    public s_gameManager gameManager;
    public SpriteRenderer patientSprite;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;

    public AudioSource audioSource;

    public List<s_PatientData> day1Patients;
    public List<s_PatientData> day2Patients;
    public List<s_PatientData> day3Patients;
    public List<s_PatientData> nightPatients;
    public List<s_PatientData> day4Patients;
    public List<s_PatientData> day5Patients;

    public GameObject rareItem;

    private int currentIndex = 0;

    private s_PatientData currentPatient;
    public s_dayNight dayNightManager;

    private bool isSecondChance = false;
    private bool canTreat = false;

    private int currentDay = 1;
    private bool isNightShift = false;
    private int curedPatients = 0;
    private int totalPatients = 0;

    private void Start()
    {
        if (rareItem != null) rareItem.SetActive(false);
        StartDayShift(1);
    }

    private void UpdateHUD ()
    {
        if (isNightShift)
        {
            if (dayText != null) dayText.text = "Ночь";
            if (dayNightFrame != null && Night != null)
            {
                dayNightFrame.position = Night.position;
            }
        }
        else
        {
            if (dayText != null) dayText.text = "День " + currentDay;
            if (dayNightFrame != null && Day != null)
            {
                dayNightFrame.position = Day.position;
            }
        }
    }

    private void StartDayShift(int day)
    {
        UpdateHUD();

        currentIndex = 0;

        if (day == 1) dailyPatients = day1Patients;
        else if (day == 2) dailyPatients = day2Patients;
        else if (day == 3) dailyPatients = day3Patients;
        else if (day == 4) dailyPatients = day4Patients;
        else if (day == 5) dailyPatients = day5Patients;

        if (dayNightManager != null) dayNightManager.SetDay();
        ShowPatient();
    }

    private void StartNightShift()
    {
        UpdateHUD();

        currentIndex = 0;
        dailyPatients = nightPatients;

        if (dayNightManager != null) dayNightManager.SetNight();
        ShowPatient();
    }


    private void ShowPatient()
    {
        if (_Window != null) _Window.sprite = closeWindowSprite;

        if (dailyPatients == null || currentIndex >= dailyPatients.Count)
        {
            patientSprite.gameObject.SetActive(false);
            onShiftEnded();
            return;
        }

        currentPatient = dailyPatients[currentIndex];
        totalPatients++;
        isSecondChance = false;
        canTreat = true;

        patientSprite.gameObject.SetActive(true);
        if (_Window != null) _Window.sprite = openWindowSprite;
        patientSprite.sprite = currentPatient.patientSprite;

        nameText.text = currentPatient.patientName;
        dialogueText.text = currentPatient.sickText;

        if (audioSource != null && currentPatient.PatientSound != null)
        {
            audioSource.PlayOneShot(currentPatient.PatientSound);
        }
    }

    public void ApplyTreatment(string selectedItem)
    {
        if (!canTreat || currentPatient == null) return;

        if (selectedItem == currentPatient.ItemID)
        {
            canTreat = false;
            if (selectedItem == currentPatient.ItemID)
            {
                canTreat = false;
                curedPatients++;
                dialogueText.text = currentPatient.successText;

                StartCoroutine(NextPatientRoutine());
            }
            dialogueText.text = currentPatient.successText;

            StartCoroutine(NextPatientRoutine());
        }
        else
        {
            if (!isSecondChance)
            {
                isSecondChance = true;
                dialogueText.text = string.IsNullOrEmpty(currentPatient.hintText)
                    ? "Не помогло! Попробуй другое средство."
                    : currentPatient.hintText;
            }
            else
            {
                canTreat = false;
                dialogueText.text = currentPatient.failText;
                StartCoroutine(NextPatientRoutine());
            }
        }

        if (currentPatient.givesRareItem && rareItem != null)
        {
            rareItem.SetActive(true);
        }

        if (audioSource != null && currentPatient.SuccessSound != null)
        {
            audioSource.PlayOneShot(currentPatient.SuccessSound);
        }
        StartCoroutine(NextPatientRoutine());
    }


    private IEnumerator NextPatientRoutine()
    {
        yield return new WaitForSeconds(2f);
        currentIndex++;
        ShowPatient();
    }

    public void onShiftEnded()
    {
        if (currentDay == 3 && !isNightShift)
        {
            isNightShift = true;
            StartNightShift();
        }
        else if (isNightShift)
        {
            isNightShift = false;
            currentDay = 4;
            StartDayShift(currentDay);
        }
        else if (currentDay < 5)
        {
            currentDay++;
            StartDayShift(currentDay);
        }
        else
        {
            gameManager.CheckEnding(curedPatients, totalPatients);
        }
    }
}