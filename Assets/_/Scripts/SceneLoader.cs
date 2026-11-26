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

    private void Awake()
    {
        // Sauvegarde le volume de départ configuré dans l'Inspecteur
        volumeCible = (musiqueSource != null) ? musiqueSource.volume : 1f;
    }

    private void Start()
    {
        if (fadeInAuDemarrage && ecranNoir != null)
        {
            StartCoroutine(FadeIn());
        }
    }

    private void SetVolume(float ratio)
    {
        if (!fadeAudio) return;

        if (musiqueSource != null)
            musiqueSource.volume = volumeCible * ratio;
        else
            AudioListener.volume = ratio;
    }

    IEnumerator FadeIn()
    {
        ecranNoir.alpha = 1f;
        ecranNoir.blocksRaycasts = true;
        SetVolume(0f); // Son coupé au départ

        if (delaiAvantFadeIn > 0f)
            yield return new WaitForSeconds(delaiAvantFadeIn);

        float tempsEcoule = 0f;
        while (tempsEcoule < dureeFadeIn)
        {
            tempsEcoule += Time.deltaTime;
            float progression = Mathf.Clamp01(tempsEcoule / dureeFadeIn);

            ecranNoir.alpha = 1f - progression;
            SetVolume(progression); // Le son monte progressivement
            yield return null;
        }

        ecranNoir.alpha = 0f;
        SetVolume(1f);
        ecranNoir.blocksRaycasts = false;
    }

    public void ChangeLaScene()
    {
        StartCoroutine(AttendreEtChanger());
    }

    IEnumerator AttendreEtChanger()
    {
        if (delaiAvantFadeOut > 0f)
            yield return new WaitForSeconds(delaiAvantFadeOut);

        if (ecranNoir != null)
        {
            ecranNoir.blocksRaycasts = true;
            float tempsEcoule = 0f;

            while (tempsEcoule < dureeFadeOut)
            {
                tempsEcoule += Time.deltaTime;
                float progression = Mathf.Clamp01(tempsEcoule / dureeFadeOut);

                ecranNoir.alpha = progression;
                SetVolume(1f - progression); // Le son baisse progressivement
                yield return null;
            }

            ecranNoir.alpha = 1f;
            SetVolume(0f);
        }

        if (delaiApresFadeOut > 0f)
            yield return new WaitForSeconds(delaiApresFadeOut);

        // Réinitialise le volume global avant de charger la scène suivante si AudioListener était utilisé
        if (musiqueSource == null && !fadeInAuDemarrage)
            AudioListener.volume = 1f;

        SceneManager.LoadScene(nomDeLaScene);
    }

    public void Quitter()
    {
        Application.Quit();
    }
}
