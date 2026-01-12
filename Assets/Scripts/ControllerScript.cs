using UnityEngine;

public class ControllerScript : MonoBehaviour
{
    public static ControllerScript instance;
    private Canvas mainCanvas;

    private void Awake()
    {
        instance = this;
        mainCanvas = GetComponent<Canvas>();

        // Ensure the main canvas is visible at start
        mainCanvas.enabled = true;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void ShowMainCanvas()
    {
        instance.mainCanvas.enabled = true; 
    }

    public static void HideMainCanvas()
    {
        instance.mainCanvas.enabled = false;
    }
}
