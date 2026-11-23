using UnityEngine;
using System.Collections.Generic;
using TMPro;
using System.Collections;

public class s_ClinicManager : MonoBehaviour
{
    public List<s_PatientData> dailyPatients;
    public SpriteRenderer patientSprite;

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;

    private int currentIndex = 0;
    private s_PatientData currentPatient;
    private bool isSecondChance = false;
    private bool canTreat = false;

    private void Start()
    {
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
        isSecondChance = false;
        canTreat = true;

        patientSprite.gameObject.SetActive(true);
        patientSprite.sprite = currentPatient.sickSprite;

        nameText.text = currentPatient.patientName;
        dialogueText.text = currentPatient.sickText;
    }

    public void ApplyTreatment(string selectedItem)
    {
        if (!canTreat || currentPatient == null) return;

        if (selectedItem == currentPatient.ItemName)
        {
            canTreat = false;
            patientSprite.sprite = currentPatient.healthySprite;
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
    }