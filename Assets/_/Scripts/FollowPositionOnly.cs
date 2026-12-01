using UnityEngine;

public class FollowPositionOnly : MonoBehaviour
{
    public enum FollowMode
    {
        AudioListenerFixedYaw, // Garde la position + un angle Y fixe (pour l'AudioListener)
        FaceCameraFlat        // Garde la position + s'oriente à plat face à la caméra (icône œil / UI)
    }

    public bool enableFollow = true;
    public FollowMode mode = FollowMode.AudioListenerFixedYaw;

    public Transform target; // Joueur ou personnage à suivre
    public Vector3 offset = new Vector3(0f, 2.2f, 0f); // Hauteur au-dessus de la tête pour l'œil

    [Header("Mode AudioListenerFixedYaw")]
    public float yawAngle = 180f;

    [Header("Mode FaceCameraFlat")]
    public Camera targetCamera; // Laisse vide pour utiliser Camera.main automatiquement
    public bool invertFacing = false; // Utile si l'avant de ton mesh/quad est inversé

    private AudioListener listener;

    void Awake()
    {
        listener = GetComponent<AudioListener>();
        ApplyListenerState();
    }

    void OnValidate()
    {
        if (listener == null)
        {
            listener = GetComponent<AudioListener>();
        }
        ApplyListenerState();
    }

    void LateUpdate()
    {
        if (!enableFollow || target == null) return;

        // 1. Suit uniquement la position (+ décalage)
        transform.position = target.position + offset;

        // 2. Gère l'orientation selon le mode choisi
        if (mode == FollowMode.AudioListenerFixedYaw)
        {
            transform.rotation = Quaternion.Euler(0f, yawAngle, 0f);
        }
        else if (mode == FollowMode.FaceCameraFlat)
        {
            Camera cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null) return;

            // Aligne l'orientation sur le plan de la caméra pour un rendu « plat » sans angle bizarre
            Vector3 lookDir = invertFacing ? -cam.transform.forward : cam.transform.forward;
            transform.rotation = Quaternion.LookRotation(lookDir, cam.transform.up);
        }
    }

    private void ApplyListenerState()
    {
        if (listener != null)
        {
            // Désactive l'AudioListener si on utilise le script pour autre chose qu'un listener actif
            listener.enabled = enableFollow && mode == FollowMode.AudioListenerFixedYaw;
        }
    }
}