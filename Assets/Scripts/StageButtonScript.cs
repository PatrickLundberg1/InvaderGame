using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using System.Collections;

public class StageButtonScript : MonoBehaviour
{
    List<Button> stageButtons;
    private UIDocument uiDocument;

    // OnEnable is called when the object becomes enabled and active
    void OnEnable()
    {
        uiDocument = GetComponent<UIDocument>();
        var root = uiDocument.rootVisualElement;
        stageButtons = root.Query<Button>().ToList();

        foreach (var button in stageButtons)
        {
            int stageIndex = stageButtons.IndexOf(button) + 1; // Assuming stages are 1-indexed
            button.clicked += () => StartCoroutine(StageButtonOnClick(stageIndex));
            Debug.Log("Assigned click event to Stage " + stageIndex + " button.");
        }
    }    
    
    IEnumerator StageButtonOnClick(int stageIndex)
    {
        Debug.Log("Stage " + stageIndex + " button clicked.");
        AsyncOperation asyncLoad = null;
        // Implement stage loading logic here
        if (stageIndex == 1)
        {
            // Load Stage 1
            Debug.Log("Loading Stage 1...");
            asyncLoad = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("Stage1");
        }
        else if (stageIndex == 2)
        {
            // Load Stage 2
            Debug.Log("Loading Stage 2...");
        }

        if (asyncLoad == null)
        {
            yield break; // Exit if no loading operation was initiated
        }

        while (!asyncLoad.isDone)
        {
            // Optionally, you can add loading progress handling here
            yield return null;
        }
    }
}
