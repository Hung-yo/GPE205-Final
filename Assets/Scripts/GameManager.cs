using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager gameManager;
    public Player player;
    public GameObject playerCamera;
    public ComputerCamManager computerCamManager;
    public UIAudioManager uiAudioManager;
    public static bool isGameStarted = false;
    public static bool isFreeCursor;
    public float checkDelay = 2;
    [Header("NPCs")]
    public GameObject scoutPrefab;
    public GameObject scoutCameraPrefab;
    public List<Scout> scouts;
    public List<ScoutIcon> scoutIcons;
    public Transform[] scoutWaypoints;
    public List<Camera> scoutCameras;
    public GameObject seekerPrefab;
    public List<Seeker> seekers;
    public List<SeekerIcon> seekerIcons;
    public Transform[] seekerWaypoints;
    public List<ScoutSpawn> scoutOneSpawnPoints = new List<ScoutSpawn>();
    public List<ScoutSpawn> scoutTwoSpawnPoints = new List<ScoutSpawn>();
    public List<ScoutSpawn> scoutThreeSpawnPoints = new List<ScoutSpawn>();
    public List<SeekerSpawn> seekerSpawnPoints = new List<SeekerSpawn>();
    [Header("UI")]
    public GameObject scoutIconPrefab;
    public GameObject seekerIconPrefab;
    public GameObject settingsUI;
    public GameObject titleScreenUI;
    public GameObject gameplayUI;
    public GameObject creditsUI;
    public GameObject computerUI;
    public GameObject gameOverUI;
    public GameObject victoryUI;
    public GameObject uiCamera;
    void Awake()
    {
        if (gameManager == null)
        {
            gameManager = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
        // Ensure NPC lists are initialized
        if (scouts == null) scouts = new List<Scout>();
        if (seekers == null) seekers = new List<Seeker>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        computerCamManager = ComputerCamManager.computerCamManager;
        MainMenu();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleSettings();
        }
    }

    public void ReloadScene()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
        MainMenu();
    }

    public void CheckWinLose()
    {
        StartCoroutine(CheckWinLose(checkDelay));
    }

    public System.Collections.IEnumerator CheckWinLose(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (scouts == null || scouts.Count == 0)
        {
            GameOver(false);
        }
        else if (seekers == null || seekers.Count == 0)
        {
            GameOver(true);
        }
    }

    public void StartGame()
    {
        uiAudioManager.PlayBackgroundMusic();
        isGameStarted = true;
        HideCursor();
        uiCamera.SetActive(false);
        playerCamera.SetActive(true);
        titleScreenUI.SetActive(false);
        gameplayUI.SetActive(true);
        SpawnScout(1);
        SpawnScout(2);
        SpawnScout(3);
        SpawnSeeker();
    }

    public void MainMenu()
    {
        uiAudioManager.PlayMainMenuMusic();
        ShowCursor();
        uiCamera.SetActive(true);
        playerCamera.SetActive(false);
        settingsUI.SetActive(false);
        titleScreenUI.SetActive(true);
        gameplayUI.SetActive(false);
        creditsUI.SetActive(false);
        gameOverUI.SetActive(false);
        victoryUI.SetActive(false);
        isGameStarted = false;
    }

    public void ToggleSettings()
    {
        if (settingsUI.activeSelf)
        {
            HideCursor();
            settingsUI.SetActive(false);
        }
        else
        {
            ShowCursor();
            settingsUI.SetActive(true);
        }
    }

    public void HideCursor()
    {
        // Keeps the cursor in the middle of the screen and hidden
        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false;
        isFreeCursor = false;
    }

    public void ShowCursor()
    {
        // Shows the cursor and unlocks it so the player can click buttons
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        isFreeCursor = true;
    }

    public void DisplayCredits()
    {
        creditsUI.SetActive(true);
    }

    public void HideCredits()
    {
        creditsUI.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void GameOver(bool isVictory)
    {
        if (isVictory)
        {
            victoryUI.SetActive(true);
            ShowCursor();
        }
        else
        {
            gameOverUI.SetActive(true);
            ShowCursor();
        }
    }


    public void SpawnScout(int scoutID)
    {
        Vector3 scoutSpawnPosition;
        List<ScoutSpawn> scoutSpawnPoints;
        if (scoutID == 1)
            scoutSpawnPoints = scoutOneSpawnPoints;
        else if (scoutID == 2)
            scoutSpawnPoints = scoutTwoSpawnPoints;
        else
            scoutSpawnPoints = scoutThreeSpawnPoints;
        if (scoutSpawnPoints == null || scoutSpawnPoints.Count < 1)
        {
            Debug.Log("No spawnpoints found, defaulting to origin");
            scoutSpawnPosition = Vector3.zero;
        } else
        {
            Transform scoutSpawn = scoutSpawnPoints[Random.Range(0, scoutSpawnPoints.Count)].transform;
            scoutSpawnPosition = scoutSpawn.position;
        }
        
        Scout tempScoutPawn = SpawnScoutPrefab(scoutPrefab, scoutSpawnPosition);
        tempScoutPawn.transform.position = scoutSpawnPosition;
        Scout scout = tempScoutPawn.GetComponent<Scout>();
        if (scout != null)
            scout.scoutID = scoutID;
        ControllerAI_Scout scoutController = scout.GetComponent<ControllerAI_Scout>();
        if (scoutController != null)
            scoutController.waypoints = scoutWaypoints;

        // Give each scout its out camera
        Camera tempScoutCamera = SpawnScoutCamera(scoutCameraPrefab);
        ScoutCamera scoutCamera = tempScoutCamera.GetComponent<ScoutCamera>();
        scoutCamera.scout = tempScoutPawn;
        tempScoutPawn.scoutCamera = scoutCamera;
        tempScoutCamera.targetTexture = computerCamManager.GetRenderTexture(scoutID);
        if (scoutID == 1)
        {
            computerCamManager.camera1 = scoutCamera.gameObject;
        }
        else if (scoutID == 2)
        {
            computerCamManager.camera2 = scoutCamera.gameObject;
        }
        else
        {
            computerCamManager.camera3 = scoutCamera.gameObject;
        }

        // Give each scout its own map icon
        ScoutIcon scoutIcon = SpawnScoutIcon(scoutIconPrefab);
        scoutIcon.scout = tempScoutPawn;
        tempScoutPawn.scoutIcon = scoutIcon;
    }

    public void SpawnSeeker()
    {
        Vector3 seekerSpawnPosition;
        if (seekerSpawnPoints == null || seekerSpawnPoints.Count < 1)
        {
            Debug.Log("No spawnpoints found, defaulting to origin");
            seekerSpawnPosition = Vector3.zero;
        } else
        {
            Transform seekerSpawn = seekerSpawnPoints[Random.Range(0, seekerSpawnPoints.Count)].transform;
            seekerSpawnPosition = seekerSpawn.position;
        }
        
        Seeker tempSeekerPawn = SpawnSeekerPrefab(seekerPrefab, seekerSpawnPosition);
        tempSeekerPawn.transform.position = seekerSpawnPosition;
        ControllerAI_Seeker seekerController = tempSeekerPawn.GetComponent<ControllerAI_Seeker>();
        if (seekerController != null)
            seekerController.waypoints = seekerWaypoints;

        if (seekerIconPrefab != null)
        {
            SeekerIcon seekerIcon = SpawnSeekerIcon(seekerIconPrefab);
            seekerIcon.seeker = tempSeekerPawn;
            tempSeekerPawn.seekerIcon = seekerIcon;
        }
    }

    public Scout SpawnScoutPrefab(GameObject prefab, Vector3 position)
    {
        GameObject tempScoutPawn = Instantiate<GameObject>(prefab, position, Quaternion.identity);
        Scout scout = tempScoutPawn.GetComponent<Scout>();
        if (scout != null && !scouts.Contains(scout))
            scouts.Add(scout);
        return scout;
    }

    public Camera SpawnScoutCamera(GameObject prefab)
    {
        GameObject tempScoutCamera = Instantiate<GameObject>(prefab, Vector3.zero, Quaternion.Euler(90, 0, 0));
        Camera cam = tempScoutCamera.GetComponent<Camera>();
        if (cam != null && !scoutCameras.Contains(cam))
            scoutCameras.Add(cam);
        return cam;
    }

    public Seeker SpawnSeekerPrefab(GameObject prefab, Vector3 position)
    {
        GameObject tempSeekerPawn = Instantiate<GameObject>(prefab, position, Quaternion.identity);
        Seeker seeker = tempSeekerPawn.GetComponent<Seeker>();
        if (seeker != null && !seekers.Contains(seeker))
            seekers.Add(seeker);
        return seeker;
    }

    public ScoutIcon SpawnScoutIcon(GameObject prefab)
    {
        GameObject tempScoutIcon = Instantiate<GameObject>(prefab, Vector3.zero, Quaternion.identity);
        ScoutIcon scoutIcon = tempScoutIcon.GetComponent<ScoutIcon>();
        if (scoutIcon != null && !scoutIcons.Contains(scoutIcon))
            scoutIcons.Add(scoutIcon);
        return scoutIcon;
    }

    public SeekerIcon SpawnSeekerIcon(GameObject prefab)
    {
        GameObject tempSeekerIcon = Instantiate<GameObject>(prefab, Vector3.zero, Quaternion.identity);
        SeekerIcon seekerIcon = tempSeekerIcon.GetComponent<SeekerIcon>();
        if (seekerIcon != null && !seekerIcons.Contains(seekerIcon))
            seekerIcons.Add(seekerIcon);
        return seekerIcon;
    }

}
