using UnityEngine;
using System;

public class MicCaptureAndPlay : MonoBehaviour
{

    AudioSource audioSource;
    AudioClip clip;
    private bool didStartPlaying;

    public event EventHandler SoundStarted;
    public event EventHandler SoundStopped;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();


    }

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.R))
        {
            clip = Microphone.Start(null, false, 5, 44100);
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            Microphone.End(null);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Microphone.End(null);
            audioSource.PlayOneShot(clip);
            SoundStarted.Invoke(this, EventArgs.Empty);
            didStartPlaying = true;
        }

        bool isCurrentlyPlaying = audioSource.isPlaying;

        bool didStopPlaying = didStartPlaying && !isCurrentlyPlaying;

        if (didStopPlaying)
        {
            didStartPlaying = false;
            SoundStopped?.Invoke(this, EventArgs.Empty);
        }
    }
}
