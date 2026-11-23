using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class s_dayNight : MonoBehaviour
{
    [SerializeField] private Image overlayImage;
    [SerializeField] private float transitionDuration = 1.5f;

    [SerializeField] private Color dayColor = new Color(1f, 1f, 1f, 0f);             
    [SerializeField] private Color eveningColor = new Color(0.95f, 0.55f, 0.25f, 0.2f); 
    [SerializeField] private Color nightColor = new Color(0.08f, 0.12f, 0.35f, 0.55f);

    private void StartColorTransition(Color targetColor)
    {
        if (currentTransition != null)
            StopCoroutine(currentTransition);

        currentTransition = StartCoroutine(ChangeColorRoutine(targetColor));
    }

    private Coroutine currentTransition;
    public void Setday()
    {
        StartColorTransition(dayColor);
    }
    public void SetEvening()
    {
        StartColorTransition(eveningColor);
    }

    public void SetNight()
    {
        StartColorTransition(nightColor);
    }

    private IEnumerator ChangeColorRoutine(Color targetColor)
    {
        Color startColor = overlayImage.color;
        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            overlayImage.color = Color.Lerp(startColor, targetColor, elapsed / transitionDuration);
            yield return null;
        }

        overlayImage.color = targetColor;
    }
}