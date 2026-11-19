using UnityEngine;

public class SimulationOnGUI : MonoBehaviour
{
    [Header("Références des Lunibees")]
    public LunibeeController lunibee1Controller;
    public SteamAudioSourceBridge lunibee1Audio;

    public LunibeeController lunibee2Controller;
    public SteamAudioSourceBridge lunibee2Audio;

    [Header("Référence de l'Occultant (Dôme)")]
    public DomeOccultantController domeController;

    [Header("Affichage")]
    public bool afficherInterface = true;
    public bool masquerPositionDomeEnRA = false;

    // États internes pour les Toggles et Sliders
    private bool _luni1Actif = true;
    private float _luni1Vitesse = 1.5f;
    private Vector3 _luni1Offset = Vector3.zero;
    private float _luni1Pitch = 1.0f;
    private float _luni1Falloff = 5.0f;
    private float _luni1Blend = 1.0f;

    private bool _luni2Actif = true;
    private float _luni2Vitesse = 2.0f;
    private Vector3 _luni2Offset = Vector3.zero;
    private float _luni2Pitch = 1.0f;
    private float _luni2Falloff = 5.0f;
    private float _luni2Blend = 1.0f;

    private bool _domeActif = true;
    private Vector3 _domePos = Vector3.zero;

    private void Start()
    {
        if (lunibee1Controller != null) _luni1Vitesse = lunibee1Controller.vitesse;
        if (lunibee2Controller != null) _luni2Vitesse = lunibee2Controller.vitesse;
    }

    private void OnGUI()
    {
        // Bouton global en haut au centre pour masquer/afficher toute l'UI
        if (GUI.Button(new Rect(Screen.width / 2f - 80f, 10f, 160f, 30f), afficherInterface ? "Masquer GUI" : "Afficher GUI"))
        {
            afficherInterface = !afficherInterface;
        }

        if (!afficherInterface) return;

        float largeurPanneau = 260f;
        float hauteurPanneau = 360f;
        float marge = 15f;

        // 1. Panneau Gauche : Lunibee 1
        DessinerPanneauLunibee(
            new Rect(marge, marge, largeurPanneau, hauteurPanneau),
            "Lunibee 1 (Source 1)",
            lunibee1Controller,
            lunibee1Audio,
            ref _luni1Actif,
            ref _luni1Vitesse,
            ref _luni1Offset,
            ref _luni1Pitch,
            ref _luni1Falloff,
            ref _luni1Blend
        );

        // 2. Panneau Droite : Lunibee 2
        DessinerPanneauLunibee(
            new Rect(Screen.width - largeurPanneau - marge, marge, largeurPanneau, hauteurPanneau),
            "Lunibee 2 (Source 2)",
            lunibee2Controller,
            lunibee2Audio,
            ref _luni2Actif,
            ref _luni2Vitesse,
            ref _luni2Offset,
            ref _luni2Pitch,
            ref _luni2Falloff,
            ref _luni2Blend
        );

        // 3. Panneau Bas-Gauche : Dôme Occultant & Reset
        DessinerPanneauDome(new Rect(marge, hauteurPanneau + marge * 2f, largeurPanneau, masquerPositionDomeEnRA ? 110f : 230f));
    }

    private void DessinerPanneauLunibee(
        Rect zone,
        string titre,
        LunibeeController ctrl,
        SteamAudioSourceBridge audioBridge,
        ref bool actif,
        ref float vitesse,
        ref Vector3 offset,
        ref float pitch,
        ref float falloff,
        ref float blend)
    {
        if (ctrl == null || audioBridge == null) return;

        GUILayout.BeginArea(zone, titre, GUI.skin.window);

        // Allumage / Extinction
        bool nouvelEtat = GUILayout.Toggle(actif, actif ? " Source Allumée" : " Source Éteinte");
        if (nouvelEtat != actif)
        {
            actif = nouvelEtat;
            audioBridge.SetSourceActive(actif);
        }

        GUILayout.Space(5);

        // Vitesse (Effet Doppler)
        GUILayout.Label($"Vitesse (Doppler) : {vitesse:F1}");
        float nouvelleVitesse = GUILayout.HorizontalSlider(vitesse, 0f, 6f);
        if (!Mathf.Approximately(nouvelleVitesse, vitesse))
        {
            vitesse = nouvelleVitesse;
            ctrl.SetVitesse(vitesse);
        }

        // Décalage Position X, Y, Z
        GUILayout.Label($"Décalage X : {offset.x:F2}");
        float nx = GUILayout.HorizontalSlider(offset.x, -1.5f, 1.5f);
        if (!Mathf.Approximately(nx, offset.x)) { offset.x = nx; ctrl.SetDecalageX(nx); }

        GUILayout.Label($"Décalage Y : {offset.y:F2}");
        float ny = GUILayout.HorizontalSlider(offset.y, -0.5f, 1.5f);
        if (!Mathf.Approximately(ny, offset.y)) { offset.y = ny; ctrl.SetDecalageY(ny); }

        GUILayout.Label($"Décalage Z : {offset.z:F2}");
        float nz = GUILayout.HorizontalSlider(offset.z, -1.5f, 1.5f);
        if (!Mathf.Approximately(nz, offset.z)) { offset.z = nz; ctrl.SetDecalageZ(nz); }

        GUILayout.Space(5);

        // Paramètres SteamAudio
        GUILayout.Label($"Pitch : {pitch:F2}");
        float nPitch = GUILayout.HorizontalSlider(pitch, 0.5f, 2.0f);
        if (!Mathf.Approximately(nPitch, pitch)) { pitch = nPitch; audioBridge.SetPitch(pitch); }

        GUILayout.Label($"Falloff (Portée) : {falloff:F1} m");
        float nFalloff = GUILayout.HorizontalSlider(falloff, 1f, 15f);
        if (!Mathf.Approximately(nFalloff, falloff)) { falloff = nFalloff; audioBridge.SetFalloff(falloff); }

        GUILayout.Label($"Blend (Spatial) : {blend:F2}");
        float nBlend = GUILayout.HorizontalSlider(blend, 0f, 1f);
        if (!Mathf.Approximately(nBlend, blend)) { blend = nBlend; audioBridge.SetBlend(blend); }

        GUILayout.EndArea();
    }

    private void DessinerPanneauDome(Rect zone)
    {
        if (domeController == null) return;

        GUILayout.BeginArea(zone, "Dôme Occultant", GUI.skin.window);

        // Apparition / Disparition
        bool nouvelEtatDome = GUILayout.Toggle(_domeActif, _domeActif ? " Dôme Visible" : " Dôme Masqué");
        if (nouvelEtatDome != _domeActif)
        {
            _domeActif = nouvelEtatDome;
            domeController.SetDomeVisible(_domeActif);
        }

        // Sliders de position (utile dans la scène sans RA)
        if (!masquerPositionDomeEnRA)
        {
            GUILayout.Label($"Position X : {_domePos.x:F2}");
            float dx = GUILayout.HorizontalSlider(_domePos.x, -1.5f, 1.5f);
            if (!Mathf.Approximately(dx, _domePos.x)) { _domePos.x = dx; domeController.SetPositionX(dx); }

            GUILayout.Label($"Position Y : {_domePos.y:F2}");
            float dy = GUILayout.HorizontalSlider(_domePos.y, -0.2f, 1.5f);
            if (!Mathf.Approximately(dy, _domePos.y)) { _domePos.y = dy; domeController.SetPositionY(dy); }

            GUILayout.Label($"Position Z : {_domePos.z:F2}");
            float dz = GUILayout.HorizontalSlider(_domePos.z, -1.5f, 1.5f);
            if (!Mathf.Approximately(dz, _domePos.z)) { _domePos.z = dz; domeController.SetPositionZ(dz); }
        }

        GUILayout.Space(8);

        if (GUILayout.Button("Réinitialiser la Scène"))
        {
            ReinitialiserTout();
        }

        GUILayout.EndArea();
    }

    private void ReinitialiserTout()
    {
        _luni1Vitesse = 1.5f;
        _luni1Offset = Vector3.zero;
        _luni1Pitch = 1.0f;
        _luni1Falloff = 5.0f;
        _luni1Blend = 1.0f;

        if (lunibee1Controller != null)
        {
            lunibee1Controller.SetVitesse(_luni1Vitesse);
            lunibee1Controller.decalagePosition = Vector3.zero;
        }
        if (lunibee1Audio != null)
        {
            lunibee1Audio.SetPitch(_luni1Pitch);
            lunibee1Audio.SetFalloff(_luni1Falloff);
            lunibee1Audio.SetBlend(_luni1Blend);
        }

        _luni2Vitesse = 2.0f;
        _luni2Offset = Vector3.zero;
        _luni2Pitch = 1.0f;
        _luni2Falloff = 5.0f;
        _luni2Blend = 1.0f;

        if (lunibee2Controller != null)
        {
            lunibee2Controller.SetVitesse(_luni2Vitesse);
            lunibee2Controller.decalagePosition = Vector3.zero;
        }
        if (lunibee2Audio != null)
        {
            lunibee2Audio.SetPitch(_luni2Pitch);
            lunibee2Audio.SetFalloff(_luni2Falloff);
            lunibee2Audio.SetBlend(_luni2Blend);
        }

        _domePos = Vector3.zero;
        if (domeController != null)
        {
            domeController.ReinitialiserPosition();
        }
    }
}