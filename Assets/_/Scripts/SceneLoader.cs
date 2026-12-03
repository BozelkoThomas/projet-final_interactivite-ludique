using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public string nomDeLaScene = "Introduction";

    [Header("Fade In (au chargement de la scène)")]
    public bool fadeInAuDemarrage = true;
    public float delaiAvantFadeIn = 0.2f;
    public float dureeFadeIn = 0.5f;

    [Header("Fade Out (au changement de scène)")]
    public float delaiAvantFadeOut = 0f;
    public float dureeFadeOut = 0.5f;
    public float delaiApresFadeOut = 0.2f;

    [Header("Références Visuel & Audio")]
    public CanvasGroup ecranNoir;      // Glisse ici Ecran_Noir
    public bool fadeAudio = true;      // Active ou désactive le fondu du son
    public AudioSource musiqueSource;  // Optionnel : glisse ta musique ici (sinon agit sur tout le jeu)

    private float volumeCible = 1f;
    private bool enTransition = false;

    private void Awake()
    {
        volumeCible = (musiqueSource != null)
            ? Mathf.Clamp01(musiqueSource.volume)
            : Mathf.Clamp01(AudioListener.volume);

        // Évite tout flash visuel au premier frame sur WebGL
        if (ecranNoir != null && fadeInAuDemarrage)
        {
            ecranNoir.alpha = 1f;
            ecranNoir.blocksRaycasts = true;
        }
    }

    private void Start()
    {
        if (ecranNoir != null)
        {
            if (fadeInAuDemarrage)
            {
                StartCoroutine(FadeIn());
            }
            else
            {
                ecranNoir.alpha = 0f;
                ecranNoir.blocksRaycasts = false;
                SetVolume(1f);
            }
        }
    }

    private void SetVolume(float ratio)
    {
        if (!fadeAudio) return;

        ratio = Mathf.Clamp01(ratio);

        if (musiqueSource != null)
            musiqueSource.volume = volumeCible * ratio;
        else
            AudioListener.volume = volumeCible * ratio;
    }

    IEnumerator FadeIn()
    {
        enTransition = true;
        ecranNoir.alpha = 1f;
        ecranNoir.blocksRaycasts = true;
        SetVolume(0f);

        if (delaiAvantFadeIn > 0f)
            yield return new WaitForSecondsRealtime(delaiAvantFadeIn);

        float tempsEcoule = 0f;
        float duree = Mathf.Max(0.0001f, dureeFadeIn);

        while (tempsEcoule < duree)
        {
            tempsEcoule += Time.unscaledDeltaTime;
            float progression = Mathf.Clamp01(tempsEcoule / duree);

            ecranNoir.alpha = 1f - progression;
            SetVolume(progression);
            yield return null;
        }

        ecranNoir.alpha = 0f;
        SetVolume(1f);
        ecranNoir.blocksRaycasts = false;
        enTransition = false;
    }

    public void ChangeLaScene()
    {
        if (enTransition) return;
        if (string.IsNullOrWhiteSpace(nomDeLaScene))
        {
            Debug.LogWarning("[SceneLoader] Le nom de la scène cible est vide.");
            return;
        }

        StartCoroutine(AttendreEtChanger());
    }

    IEnumerator AttendreEtChanger()
    {
        enTransition = true;

        if (delaiAvantFadeOut > 0f)
            yield return new WaitForSecondsRealtime(delaiAvantFadeOut);

        if (ecranNoir != null)
        {
            ecranNoir.blocksRaycasts = true;
            float tempsEcoule = 0f;
            float duree = Mathf.Max(0.0001f, dureeFadeOut);

            while (tempsEcoule < duree)
            {
                tempsEcoule += Time.unscaledDeltaTime;
                float progression = Mathf.Clamp01(tempsEcoule / duree);

                ecranNoir.alpha = progression;
                SetVolume(1f - progression);
                yield return null;
            }

            ecranNoir.alpha = 1f;
            SetVolume(0f);
        }

        if (delaiApresFadeOut > 0f)
            yield return new WaitForSecondsRealtime(delaiApresFadeOut);

        // Restaure le volume cible avant le changement de scène
        SetVolume(1f);

        SceneManager.LoadScene(nomDeLaScene);
    }
}