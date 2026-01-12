using UnityEngine;

public class ExplScript : MonoBehaviour
{
    private int frameCount = 4; // Total number of frames in the sprite sheet
    private int currentFrame = 0; // Current frame index

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // FixedUpdate is called at a fixed interval and is independent of frame rate
    void FixedUpdate()
    {
        currentFrame++;
        if (currentFrame >= frameCount)
        {
            Destroy(gameObject);
        }
    }
}
