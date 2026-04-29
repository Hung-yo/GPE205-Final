using Microsoft.Unity.VisualStudio.Editor;
using UnityEngine;

public class RestoreUIRefs : MonoBehaviour
{
    GameManager gameManager;
    ComputerCamManager computerCamManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.gameManager;
        computerCamManager = ComputerCamManager.computerCamManager;

        if (gameManager == null)
        {
            Debug.LogWarning("RestoreUIRefs: GameManager instance not found.");
            return;
        }
        if (computerCamManager == null)
        {
            Debug.LogWarning("RestoreUIRefs: ComputerCamManager instance not found.");
        }

        // Iterate through children to find references and set them in the managers
        Transform[] all = GetComponentsInChildren<Transform>(true);
        foreach (Transform t in all)
        {
            if (t == transform)
                continue;

            string n = t.name.ToLower();
            GameObject refObject = t.gameObject;

            // GameManager references
            if (n.Contains("settingsui"))
                gameManager.settingsUI = refObject;
            else if (n.Contains("titlescreenui"))
                gameManager.titleScreenUI = refObject;
            else if (n.Contains("gameplayui"))
                gameManager.gameplayUI = refObject;
            else if (n.Contains("creditsui"))
                gameManager.creditsUI = refObject;
            else if (n.Contains("computerui"))
                gameManager.computerUI = refObject;

            // ComputerCamManager references
            if (computerCamManager != null)
            {
                if (n.Contains("computerui"))
                    computerCamManager.computerUI = refObject;
                else if (n.Contains("scoutcamerafeed"))
                    computerCamManager.cameraFeed = refObject.GetComponent<UnityEngine.UI.RawImage>();
                else if (n.Contains("nightvisionbutton"))
                    computerCamManager.nightVisionImage = refObject.GetComponent<UnityEngine.UI.Image>();
                else if (n.Contains("mapwindow"))
                    computerCamManager.mapDisplay = refObject;
                else if (n.Contains("cameraonebutton"))
                    computerCamManager.cameraButton1 = refObject;
                else if (n.Contains("cameratwobutton"))
                    computerCamManager.cameraButton2 = refObject;
                else if (n.Contains("camerathreebutton"))
                    computerCamManager.cameraButton3 = refObject;
                else if (n.Contains("consoleinfowindow"))
                    computerCamManager.consoleInfoWindow = refObject;
                else if (n.Contains("coordsinfowindow"))
                    computerCamManager.coordsInfoWindow = refObject;
                else if (n.Contains("nightvision"))
                    computerCamManager.nightVisionFilter = refObject;
                else if (n.Contains("camerafeed"))
                    computerCamManager.cameraFeedWindow = refObject;
                else if (n.Contains("plinkoscene"))
                    computerCamManager.plinkoScene = refObject;
            }
        }
    }
}
