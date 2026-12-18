using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Fader : MonoBehaviour
{
    [SerializeField] private Image m_screenFadeImage;
    [SerializeField] private float m_fadeDuration = 1f;

    private static Fader m_instance;
    private Coroutine m_fadeCoroutine;


    private void Awake()
    {
        if (m_instance == null)
            m_instance = this;
        else
            Destroy(gameObject);
    }

    // Screen Fade
    public static void ScreenFadeIn()
    {
        if (m_instance != null)
            m_instance.StartFade(m_instance.m_screenFadeImage, 0f, 1f);
    }

    public static void ScreenFadeOut()
    {
        if (m_instance != null)
            m_instance.StartFade(m_instance.m_screenFadeImage, 1f, 0f);
    }

    // Image Fade
    public static void ObjectFadeIn(Image pTarget)
    {
        if (m_instance != null)
            m_instance.StartCoroutine(m_instance.Fade(pTarget, 0f, 1f));
    }

    public static void ObjectFadeOut(Image pTarget)
    {
        if (m_instance != null)
            m_instance.StartCoroutine(m_instance.Fade(pTarget, 1f, 0f));
    }

    // Object Fade
    public static void ObjectFadeIn(SpriteRenderer pTarget)
    {
        if (m_instance != null)
            m_instance.StartCoroutine(m_instance.Fade(pTarget, 0f, 1f));
    }

    public static void ObjectFadeOut(SpriteRenderer pTarget)
    {
        if (m_instance != null)
            m_instance.StartCoroutine(m_instance.Fade(pTarget, 1f, 0f));
    }

    // Screen Fade Control
    private void StartFade(Image pTarget, float pStart, float pEnd)
    {
        if (m_fadeCoroutine != null)
            StopCoroutine(m_fadeCoroutine);

        m_fadeCoroutine = StartCoroutine(Fade(pTarget, pStart, pEnd));
    }

    // Image Fade
    private IEnumerator Fade(Image pTarget, float pStart, float pEnd)
    {
        float timer = 0f;
        Color color = pTarget.color;

        color.a = pStart;
        pTarget.color = color;

        while (timer < m_fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(pStart, pEnd, timer / m_fadeDuration);
            pTarget.color = color;

            yield return null;
        }

        color.a = pEnd;
        pTarget.color = color;
    }

    // Sprite Fade
    private IEnumerator Fade(SpriteRenderer pTarget, float pStart, float pEnd)
    {
        float timer = 0f;
        Color color = pTarget.color;

        color.a = pStart;
        pTarget.color = color;

        while (timer < m_fadeDuration)
        {
            timer += Time.deltaTime;
            color.a = Mathf.Lerp(pStart, pEnd, timer / m_fadeDuration);
            pTarget.color = color;

            yield return null;
        }

        color.a = pEnd;
        pTarget.color = color;
    }
}