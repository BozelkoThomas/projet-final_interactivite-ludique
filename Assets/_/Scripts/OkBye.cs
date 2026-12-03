using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class OkBye : MonoBehaviour
{
    [Header("Référence UI")]
    public RectTransform boutonJouer; // Glisse Bouton_Jouer ici dans l'Inspector

    [Header("Quand le bouton Quitter est absent")]
    public float playButtonY = -24f;
    public float playButtonScale = 2f;

    void Awake()
    {
        if (Application.platform == RuntimePlatform.WebGLPlayer)
            gameObject.SetActive(false);

        AjusterBoutonJouerSiAbsent();
    }

    private void AjusterBoutonJouerSiAbsent()
    {
        // Si le bouton Quitter est désactivé (ex. WebGL ou désactivé manuellement)
        if (!gameObject.activeInHierarchy && boutonJouer != null)
        {
            Vector2 pos = boutonJouer.anchoredPosition;
            pos.y = playButtonY;
            boutonJouer.anchoredPosition = pos;

            boutonJouer.localScale = new Vector3(playButtonScale, playButtonScale, boutonJouer.localScale.z);
        }
    }

    public void Quitter()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}