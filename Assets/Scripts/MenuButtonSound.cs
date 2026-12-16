using UnityEngine;
using UnityEngine.UI;

public class MenuButtonSound : MonoBehaviour
{
    [SerializeField] private AudioClip clickSound;
    [SerializeField, Range(0f, 1f)] private float volume = 0.6f;

    private static AudioSource clickSource;

    private void Awake()
    {
        if (clickSound == null)
        {
            return;
        }

        if (clickSource == null)
        {
            GameObject audioObject = new GameObject("Menu Click Audio");

            clickSource = audioObject.AddComponent<AudioSource>();
            clickSource.playOnAwake = false;
            clickSource.spatialBlend = 0f;

            DontDestroyOnLoad(audioObject);
        }

        foreach (Button button in GetComponentsInChildren<Button>(true))
        {
            button.onClick.AddListener(PlayClick);
        }
    }

    private void PlayClick()
    {
        clickSource.PlayOneShot(clickSound, volume);
    }
}