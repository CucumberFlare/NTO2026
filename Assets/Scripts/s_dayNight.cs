using UnityEngine;
using System.Collections;
using UnityEngine.UI;
public class s_dayNight : MonoBehaviour
{
    [SerializeField] private Image overlayImage;
    [SerializeField] private float transitionDuration = 1.5f;

    public Color dayColor = new Color(0f, 0f, 0f, 0f);
    public Color nightColor = new Color(0.05f, 0.08f, 0.25f, 0.55f);

    private Coroutine currentTransition;
    public void SetDay()
    {
        StartTransition(dayColor);
    }
    
    public void SetNight()
    {
        StartTransition(nightColor);
    }

    private void StartTransition(Color targetColor)
    {
        if (overlayImage == null) return;
        if (currentTransition != null) StopCoroutine(currentTransition);
        currentTransition = StartCoroutine(ChangeColorRoutine(targetColor));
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