using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UICredits : MonoBehaviour
{
    [SerializeField] Image creditsImage;
    [SerializeField] Sprite[] creditSlides;      
    [SerializeField] Sprite thanksForPlayingSprite; 
    [SerializeField] float displayDuration = 4f;
    [SerializeField] float fadeDuration = 0.75f;

    private Coroutine _currentCreditsRoutine;

    [SerializeField] private Button creditsButton;
    
    private void OnEnable()
    {
        creditsButton.onClick.AddListener(ResetCredits);
    }

    private void OnDisable()
    {
        creditsButton.onClick.RemoveListener(ResetCredits);
    }

    private IEnumerator PlayCredits()
    {
        Color color = creditsImage.color;
        color.a = 0f;
        creditsImage.color = color;
        
        float timer = 0f;
        
        foreach (Sprite slide in creditSlides)
        {
            creditsImage.sprite = slide;
            
            timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                color.a = Mathf.Clamp01(timer / fadeDuration);
                creditsImage.color = color;
                yield return null;
            }
            
            yield return new WaitForSeconds(displayDuration);
            
            timer = 0f;
            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                color.a = 1f - Mathf.Clamp01(timer / fadeDuration);
                creditsImage.color = color;
                yield return null;
            }
        }
        
        creditsImage.sprite = thanksForPlayingSprite;
        
        timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Clamp01(timer / fadeDuration);
            creditsImage.color = color;
            yield return null;
        }
        
    }
    
    private void ResetCredits()
    {
        if (_currentCreditsRoutine != null)
        {
            StopCoroutine(_currentCreditsRoutine);
            _currentCreditsRoutine = null;
        }
        
        Color color = creditsImage.color;
        color.a = 0f;
        creditsImage.color = color;
        
        creditsImage.sprite = creditSlides[0];
        
        _currentCreditsRoutine = StartCoroutine(PlayCredits());
    }
}
