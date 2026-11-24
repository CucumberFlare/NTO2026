using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class s_ClinicManager : MonoBehaviour
{
    private List<s_PatientData> dailyPatients;
    public s_gameManager gameManager;
    public SpriteRenderer patientSprite;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;


    public List<s_PatientData> day1Patients;
    public List<s_PatientData> day2Patients;
    public List<s_PatientData> day3Patients;
    public List<s_PatientData> nightPatients;
    public List<s_PatientData> day4Patients;
    public List<s_PatientData> day5Patients;

    private int currentIndex = 0;

    private s_PatientData currentPatient;
    public s_dayNight dayNightManager;

    private bool isSecondChance = false;
    private bool canTreat = false;

    private int currentDay = 1;
    private bool isNightShift = false;
    private int curedCount = 0;
    private int totalPatients = 0;

    private void Start()
    {
        StartDayShift(1);
    }

    private void StartDayShift(int day)
    {
        currentIndex = 0;

        if (day == 1) dailyPatients = day1Patients;
        else if (day == 1) dailyPatients = day2Patients;
        else if (day == 1) dailyPatients = day3Patients;
        else if (day == 1) dailyPatients = day4Patients;
        else if (day == 5) dailyPatients = day5Patients;

        if (dayNightManager != null) dayNightManager.SetDay();
        ShowPatient();
    }

    private void StartNightShift()
    {
        currentIndex = 0;
        dailyPatients = nightPatients;

        if (dayNightManager != null) dayNightManager.SetNight();
        ShowPatient();
    }


    private void ShowPatient()
    {
        if (currentIndex >= dailyPatients.Count)
        {
            dialogueText.text = "Смена окончена!";
            patientSprite.gameObject.SetActive(false);
            return;
        }

        currentPatient = dailyPatients[currentIndex];
        totalPatients++;
        isSecondChance = false;
        canTreat = true;

        patientSprite.gameObject.SetActive(true);
        patientSprite.sprite = currentPatient.patientSprite;

        nameText.text = currentPatient.patientName;
        dialogueText.text = currentPatient.sickText;
    }

    public void ApplyTreatment(string selectedItem)
    {
        if (!canTreat || currentPatient == null) return;

        if (selectedItem == currentPatient.ItemName)
        {
            canTreat = false;
            if (selectedItem == currentPatient.ItemName)
            {
                canTreat = false;
                curedCount++; // Прибавляем +1 к вылеченным для концовки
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
            gameManager.CheckEnding(curedCount, totalPatients);
        }



    }
}