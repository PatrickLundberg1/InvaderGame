using UnityEngine;
using UnityEngine.Video;

public class IntroScript : MonoBehaviour
{
    private VideoPlayer videoPlayer;
    private bool hasStarted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        videoPlayer = GetComponent<VideoPlayer>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // This function is called every fixed framerate frame, if the MonoBehaviour is enabled.
    void FixedUpdate()
    {
        // Component starts playing automatically on scene load
        if (videoPlayer.isPlaying)
        {
            hasStarted = true;
        }

        // Once the video has started, check if it has finished
        if (hasStarted && !videoPlayer.isPlaying)
        {
            // Transition to the Main Screen scene
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainScreen");
        }
    }
}
