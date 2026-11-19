using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class LunibeeController : MonoBehaviour
{
    public enum EtatLunibee
    {
        VersFleur,
        Pose1,
        ButinageOrbite,
        Pose2,
        VersRuche,
        PauseRuche
    }

    [Header("Points de Trajectoire")]
    [Tooltip("Transform de la ruche centrale")]
    public Transform pointDepart;
    [Tooltip("Transform du petit lotus cible")]
    public Transform pointArrivee;

    [Header("Désynchronisation Initiale")]
    public EtatLunibee etatInitial = EtatLunibee.VersFleur;
    [Range(0f, 1f)]
    public float progressionInitiale = 0f;
    public bool inverserSensOrbite = false;

    [Header("Paramètres de Vol (En coordonnées locales du parent)")]
    [Range(0f, 10f)]
    public float vitesse = 1.5f;
    public float hauteurArc = 0.25f;
    public Vector3 decalagePosition = Vector3.zero;

    [Header("Paramètres de Butinage autour du Lotus")]
    public float dureePose = 0.8f;
    public float variationAleatoirePose = 0.3f;
    public float dureeButinageOrbite = 1.8f;
    public float rayonOrbiteFleur = 0.18f;
    public float hauteurButinage = 0.12f;

    [Header("Animation des Ailes")]
    public Transform aileGauche;
    public Transform aileDroite;
    public float vitesseBattementAiles = 60f;

    private EtatLunibee _etatActuel;
    private float _progressionTrajet;
    private float _minuteurEtat;
    private float _dureePoseCourante;
    private float _angleOrbite;
    private Vector3 _positionLocalePrecedente;

    private void Start()
    {
        _etatActuel = etatInitial;
        _progressionTrajet = progressionInitiale;
        _minuteurEtat = progressionInitiale * dureeButinageOrbite;
        _dureePoseCourante = CalculerDureePoseAleatoire();
        _positionLocalePrecedente = transform.localPosition;
    }

    private void Update()
    {
        if (pointDepart == null || pointArrivee == null) return;

        MettreAJourComportementLocal();
        AnimerAiles();
    }

    private void MettreAJourComportementLocal()
    {
        if (vitesse <= 0.001f) return;

        Vector3 nouvellePosLocale = transform.localPosition;
        float signeOrbite = inverserSensOrbite ? -1f : 1f;

        // Convertit la position mondiale des cibles dans le repère local du parent de la Lunibee
        // Fonctionne quelle que soit la hiérarchie ou l'échelle (Scale) du parent
        Vector3 departLocal = transform.parent != null
            ? transform.parent.InverseTransformPoint(pointDepart.position)
            : pointDepart.position;

        Vector3 arriveeLocal = transform.parent != null
            ? transform.parent.InverseTransformPoint(pointArrivee.position)
            : pointArrivee.position;

        switch (_etatActuel)
        {
            case EtatLunibee.VersFleur:
                _progressionTrajet += Time.deltaTime * vitesse;
                float tAller = Mathf.Clamp01(_progressionTrajet);

                Vector3 ciblePose1 = arriveeLocal + Vector3.right * rayonOrbiteFleur;
                Vector3 posAller = Vector3.Lerp(departLocal, ciblePose1, tAller);
                float arcAller = Mathf.Sin(tAller * Mathf.PI) * hauteurArc;
                nouvellePosLocale = posAller + Vector3.up * arcAller + decalagePosition;

                if (_progressionTrajet >= 1f)
                {
                    _progressionTrajet = 0f;
                    _minuteurEtat = 0f;
                    _dureePoseCourante = CalculerDureePoseAleatoire();
                    _etatActuel = EtatLunibee.Pose1;
                }
                break;

            case EtatLunibee.Pose1:
                nouvellePosLocale = arriveeLocal + Vector3.right * rayonOrbiteFleur + decalagePosition;
                _minuteurEtat += Time.deltaTime * Mathf.Max(0.5f, vitesse * 0.7f);

                if (_minuteurEtat >= _dureePoseCourante)
                {
                    _minuteurEtat = 0f;
                    _etatActuel = EtatLunibee.ButinageOrbite;
                }
                break;

            case EtatLunibee.ButinageOrbite:
                _minuteurEtat += Time.deltaTime * Mathf.Max(0.5f, vitesse * 0.7f);
                float ratioOrbite = Mathf.Clamp01(_minuteurEtat / dureeButinageOrbite);

                _angleOrbite = ratioOrbite * Mathf.PI * signeOrbite;
                Vector3 offsetCercle = new Vector3(
                    Mathf.Cos(_angleOrbite) * rayonOrbiteFleur,
                    Mathf.Sin(ratioOrbite * Mathf.PI) * hauteurButinage,
                    Mathf.Sin(_angleOrbite) * rayonOrbiteFleur
                );
                nouvellePosLocale = arriveeLocal + offsetCercle + decalagePosition;

                if (ratioOrbite >= 1f)
                {
                    _minuteurEtat = 0f;
                    _dureePoseCourante = CalculerDureePoseAleatoire();
                    _etatActuel = EtatLunibee.Pose2;
                }
                break;

            case EtatLunibee.Pose2:
                nouvellePosLocale = arriveeLocal + Vector3.left * rayonOrbiteFleur + decalagePosition;
                _minuteurEtat += Time.deltaTime * Mathf.Max(0.5f, vitesse * 0.7f);

                if (_minuteurEtat >= _dureePoseCourante)
                {
                    _progressionTrajet = 0f;
                    _etatActuel = EtatLunibee.VersRuche;
                }
                break;

            case EtatLunibee.VersRuche:
                _progressionTrajet += Time.deltaTime * vitesse;
                float tRetour = Mathf.Clamp01(_progressionTrajet);

                Vector3 departPose2 = arriveeLocal + Vector3.left * rayonOrbiteFleur;
                Vector3 posRetour = Vector3.Lerp(departPose2, departLocal, tRetour);
                float arcRetour = Mathf.Sin(tRetour * Mathf.PI) * hauteurArc;
                nouvellePosLocale = posRetour + Vector3.up * arcRetour + decalagePosition;

                if (_progressionTrajet >= 1f)
                {
                    _minuteurEtat = 0f;
                    _dureePoseCourante = CalculerDureePoseAleatoire() * 0.6f;
                    _etatActuel = EtatLunibee.PauseRuche;
                }
                break;

            case EtatLunibee.PauseRuche:
                nouvellePosLocale = departLocal + decalagePosition;
                _minuteurEtat += Time.deltaTime * Mathf.Max(0.5f, vitesse * 0.7f);

                if (_minuteurEtat >= _dureePoseCourante)
                {
                    _progressionTrajet = 0f;
                    _etatActuel = EtatLunibee.VersFleur;
                }
                break;
        }

        Vector3 directionLocale = nouvellePosLocale - _positionLocalePrecedente;
        if (directionLocale.sqrMagnitude > 0.000001f)
        {
            transform.localRotation = Quaternion.LookRotation(directionLocale.normalized);
        }

        transform.localPosition = nouvellePosLocale;
        _positionLocalePrecedente = nouvellePosLocale;
    }

    private float CalculerDureePoseAleatoire()
    {
        float min = Mathf.Max(0.1f, dureePose - variationAleatoirePose);
        float max = dureePose + variationAleatoirePose;
        return Random.Range(min, max);
    }

    private void AnimerAiles()
    {
        if (aileGauche == null || aileDroite == null) return;

        bool estPosee = (_etatActuel == EtatLunibee.Pose1 ||
                         _etatActuel == EtatLunibee.Pose2 ||
                         _etatActuel == EtatLunibee.PauseRuche ||
                         vitesse <= 0.001f);

        if (estPosee)
        {
            aileGauche.localRotation = Quaternion.Euler(0f, 0f, 15f);
            aileDroite.localRotation = Quaternion.Euler(0f, 0f, -15f);
            return;
        }

        float angle = Mathf.Sin(Time.time * vitesseBattementAiles * Mathf.Max(0.5f, vitesse)) * 35f;
        aileGauche.localRotation = Quaternion.Euler(0f, 0f, angle);
        aileDroite.localRotation = Quaternion.Euler(0f, 0f, -angle);
    }

    public void SetDecalageX(float x) => decalagePosition.x = x;
    public void SetDecalageY(float y) => decalagePosition.y = y;
    public void SetDecalageZ(float z) => decalagePosition.z = z;
    public void SetVitesse(float nouvelleVitesse) => vitesse = nouvelleVitesse;
}