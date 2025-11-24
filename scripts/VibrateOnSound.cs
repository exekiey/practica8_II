using System.Linq.Expressions;
using UnityEngine;

public class VibrateOnSound : MonoBehaviour
{
    float counter;

    bool doVibration;

    [SerializeField] MicCaptureAndPlay eventCaller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eventCaller.SoundStarted += (sender, args) => { doVibration = true; };
        eventCaller.SoundStopped += (sender, args) => { doVibration = false; };
    }

    Vector3 GenerateRandomVector(float min, float max)
    {
        return new Vector3(Random.Range(min, max), Random.Range(min, max), Random.Range(min, max));
    }

    // Update is called once per frame
    void Update()
    {
        if (doVibration)
        {
            if (counter > 0.01f)
            {
                transform.eulerAngles = GenerateRandomVector(-1f, 1f);
                counter = 0;
            }

            counter += Time.deltaTime;
        }
    }
}
