using UnityEngine;

public class PlayAudioOnCollisionWithPlayer : MonoBehaviour
{

    AudioSource audioSource;
    [SerializeField] AudioClip audioClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "cubo")
        {
            audioSource.PlayOneShot(audioClip);
            Debug.Log("tuki");
        }
    }
}
