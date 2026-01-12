using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.UIElements;

public class StageUIscript : MonoBehaviour
{
    private UIDocument uiDocument;
    private Label resultLabel;
    private Button nextstagebutton;
    private Button retrybutton;
    private Button returnbutton;
    // Can only be one StageUIscript active at a time
    public static StageUIscript instance;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    void Awake()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        resultLabel = root.Q<Label>("ResultDisplay");
        nextstagebutton = root.Q<Button>("NextStageButton");
        retrybutton = root.Q<Button>("RetryButton");
        returnbutton = root.Q<Button>("ReturnButton");
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Removes all lingering GameObjects from the screen. For example, enemies, player bullets, etc.
    // Mainly used before showing stage complete UI
    private void ClearScreen()
    {
        string[] tagsToClear = { "Enemy", "Bullet", "EnemyBullet", "Player" };
        foreach (string tag in tagsToClear)
        {
            GameObject[] objects = GameObject.FindGameObjectsWithTag(tag);
            foreach (GameObject obj in objects)
            {
                Destroy(obj);
            }
        }
    }

    public enum StageResult
    {
        Victory,
        Defeat
    }

    // Displays the stage complete UI with appropriate buttons based on result, defaulting to Victory
    public static void ShowStageCompleteUI(StageResult result = StageResult.Victory)
    {
        if (result == StageResult.Defeat)
        {
            // Only need to change text for defeat case
            instance.resultLabel.text = "Defeat!";

            instance.retrybutton.style.display = DisplayStyle.Flex;
            instance.retrybutton.SetEnabled(true);
            instance.retrybutton.RegisterCallback<ClickEvent>(ev => {
                // Reload current stage
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            });
        }
        else
        {
            instance.nextstagebutton.style.display = DisplayStyle.Flex;
            instance.nextstagebutton.SetEnabled(true);

            // Next stage button click event, does nothing for now
            // TBD: Implement next stage loading logic
        }

        // Common to both cases
        instance.resultLabel.style.display = DisplayStyle.Flex;

        instance.returnbutton.style.display = DisplayStyle.Flex;
        instance.returnbutton.SetEnabled(true);
        instance.returnbutton.RegisterCallback<ClickEvent>(ev => {
            UnityEngine.SceneManagement.SceneManager.LoadScene("MainScreen");
        });

        instance.uiDocument.rootVisualElement.style.display = DisplayStyle.Flex;

        // Clear the screen of any lingering GameObjects
        instance.ClearScreen();

        // Hide controller UI
        ControllerScript.HideMainCanvas();
    }

    private void OnDestroy()
    {
        // Clean up button event registrations to avoid memory leaks
        nextstagebutton.UnregisterCallback<ClickEvent>(ev => { });
        retrybutton.UnregisterCallback<ClickEvent>(ev => { });
        returnbutton.UnregisterCallback<ClickEvent>(ev => { });
    }
}
