using UnityEngine;
using SteamAudio;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(SteamAudioSource))]
public class SteamAudioSourceBridge : MonoBehaviour
{
    private AudioSource _audioSource;
    private SteamAudioSource _steamAudioSource;

    private void Awake()
    {
        _audioSource = GetComponent<AudioSource>();
        _steamAudioSource = GetComponent<SteamAudioSource>();
    }

    // Allumage / Extinction de la source sonore et visuelle
    public void SetSourceActive(bool estActif)
    {
        gameObject.SetActive(estActif);
    }

    // Modification du Pitch (hauteur du son)
    public void SetPitch(float valeurPitch)
    {
        if (_audioSource != null)
        {
            _audioSource.pitch = valeurPitch;
        }
    }

    // Modification du Falloff (portée d'atténuation de la source)
    public void SetFalloff(float distanceMax)
    {
        if (_audioSource != null)
        {
            _audioSource.maxDistance = Mathf.Max(0.5f, distanceMax);
        }
    }

    // Modification du Blend (mixage direct SteamAudio / Spatial Blend)
    public void SetBlend(float valeurBlend)
    {
        if (_steamAudioSource != null)
        {
            _steamAudioSource.directMixLevel = Mathf.Clamp01(valeurBlend);
        }
        if (_audioSource != null)
        {
            _audioSource.spatialBlend = Mathf.Clamp01(valeurBlend);
        }
    }
}