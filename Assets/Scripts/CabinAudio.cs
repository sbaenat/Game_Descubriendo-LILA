using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CabinAudio : MonoBehaviour
{
    [Header("Conversation")]
    public AudioClip conversationClip;

    [Header("Conversation Sprite")]
    public GameObject conversationSprite;

    [HideInInspector]
    public AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;

        if (conversationSprite != null)
        {
            conversationSprite.SetActive(false);
        }
    }
}
