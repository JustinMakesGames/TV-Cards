using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class VolumeChannel : MonoBehaviour
{
    [SerializeField] private VolumeType type = VolumeType.Sound;
    [SerializeField, Range(0f, 1f)] private float baseVolume = 1f;

    private AudioSource _source;

    private void Awake()
    {
        _source = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        VolumeSettings.Changed += Apply;
        Apply();
    }

    private void OnDisable()
    {
        VolumeSettings.Changed -= Apply;
    }

    private void Apply()
    {
        _source.volume = baseVolume * VolumeSettings.Get(type);
    }
}
