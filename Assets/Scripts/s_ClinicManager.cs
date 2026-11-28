using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class s_ClinicManager : MonoBehaviour
{
    private List<string> remainingItems = new List<string>();
    public GameObject eventsPanel;
    public TextMeshProUGUI eventsText;

    private int dailyCuredCount = 0;
    private int dailyTotalCount = 0;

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
    public AudioClip failSound;

    public List<s_PatientData> day1Patients;
    public List<s_PatientData> day2Patients;
    public List<s_PatientData> day3Patients;
    public List<s_PatientData> nightPatients;
    public List<s_PatientData> day4Patients;
    public List<s_PatientData> day5Patients;

    public GameObject rareItem;
    public Animator fadeAnimator;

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
        {
            StartDayShift(1);
        }
        
    }

private void UpdateHUD()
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
        dailyCuredCount = 0;
        dailyTotalCount = 0;
        if (eventsPanel != null) eventsPanel.SetActive(false);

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
        dailyCuredCount = 0;
        dailyTotalCount = 0;
        if (eventsPanel != null) eventsPanel.SetActive(false);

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
            StartCoroutine(EndShiftRoutine());
            return;
        }

        currentPatient = dailyPatients[currentIndex];
        if (currentPatient == null)
        {
            currentIndex++;
            ShowPatient();
            return;
        }

        remainingItems = new List<string>(currentPatient.requiredItems);
        totalPatients++;
        dailyTotalCount++;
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

    private IEnumerator EndShiftRoutine()
    {
        if (eventsPanel != null)
        {
            eventsPanel.SetActive(true);
            if (eventsText != null)
            {
                eventsText.text = "Количетсво вылеченных пациентов: " + dailyCuredCount + "/" + dailyTotalCount;
            }
        }

        yield return new WaitForSeconds(2.5f);

        if (fadeAnimator != null)
        {
            fadeAnimator.ResetTrigger("StartFade");
            fadeAnimator.SetTrigger("StartFade");
            yield return new WaitForSeconds(0.5f);
        }

        if (eventsPanel != null) eventsPanel.SetActive(false);

        onShiftEnded();
    }

    public void ApplyTreatment(string selectedItem)
    {
        if (!canTreat || currentPatient == null) return;

        if (remainingItems.Contains(selectedItem))
        {
            remainingItems.Remove(selectedItem);

            if (remainingItems.Count == 0)
            {
                canTreat = false;
                curedPatients++;
                dailyCuredCount++;
                dialogueText.text = currentPatient.successText;

                if (currentPatient.givesRareItem && rareItem != null)
                {
                    rareItem.SetActive(true);
                }

                if (audioSource != null && currentPatient.SuccessSound != null)
                {
                    audioSource.PlayOneShot(currentPatient.SuccessSound);
                }

                StartCoroutine(NextPatient());
            }
            else
            {
                dialogueText.text = "Отлично, это помогло! Что нужно применить ещё?";
            }
        }
        else
        {
            if (audioSource != null && failSound != null)
            {
                audioSource.PlayOneShot(failSound);
            }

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
                StartCoroutine(NextPatient());
            }
        }
    }

    private IEnumerator NextPatient()
    {
        yield return new WaitForSeconds(2.5f);

        patientSprite.gameObject.SetActive(false);
        if (_Window != null) _Window.sprite = closeWindowSprite;

        yield return new WaitForSeconds(1.5f);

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
