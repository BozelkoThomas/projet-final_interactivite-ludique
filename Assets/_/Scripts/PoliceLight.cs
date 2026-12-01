using UnityEngine;

public class PoliceLight : MonoBehaviour
{
    public Light lumiere;
    public Color couleur1 = Color.red;
    public Color couleur2 = Color.blue;
    public float secondes = 0.2f;

    private float chrono;
    private bool premiereCouleur = true;

    void Update()
    {
        if (lumiere == null) return;

        chrono += Time.deltaTime;
        if (chrono >= secondes)
        {
            chrono = 0f;
            premiereCouleur = !premiereCouleur;
            lumiere.color = premiereCouleur ? couleur1 : couleur2;
        }
    }
}

