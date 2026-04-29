using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Rendering;
using UnityEngine.UI;
using NUnit.Framework.Constraints;

public class ComputerCamManager : MonoBehaviour
{
    public static ComputerCamManager computerCamManager;
    public static bool isTyping;
    public GameManager gameManager;
    public UIAudioManager uiAudioManager;
    public CompassManager compassManager;
    public GameObject nightVisionFilter;
    public GameObject cameraFeedWindow;
    public GameObject plinkoScene;
    public bool isNightVisionActive;
    public bool isMapShown;
    public RenderTexture scoutRenderTexture1;
    public RenderTexture scoutRenderTexture2;
    public RenderTexture scoutRenderTexture3;
    public RenderTexture plinkoRenderTexture;
    public Texture noSignalTexture;
    private Color nvEnabledColor = new Color(169f/255f, 248f/255f, 170f/255f, 1f);
    private Color nvDisabledColor = new Color(255f/255f, 182f/255f, 183f/255f, 1f);
    [SerializeField] private Color defaultLightColor;
    [SerializeField] private Color enhancedLightColor;
    [Header("Camera Objects")]
    public GameObject camera1;
    public GameObject camera2;
    public GameObject camera3;
    [Header("UI Elements")]
    public GameObject computerUI;
    public RawImage cameraFeed;
    public Image nightVisionImage;
    public GameObject mapDisplay;
    public GameObject cameraButton1;
    public GameObject cameraButton2;
    public GameObject cameraButton3;
    public GameObject consoleInfoWindow;
    public GameObject coordsInfoWindow;

    void Awake()
    {
        if (computerCamManager == null)
        {
            computerCamManager = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        gameManager = GameManager.gameManager;
        isNightVisionActive = false;
        isMapShown = false;
        nightVisionFilter.SetActive(false);
        nightVisionImage.color = nvDisabledColor;
        computerUI.SetActive(false);
        consoleInfoWindow.SetActive(false);
        coordsInfoWindow.SetActive(false);
        mapDisplay.SetActive(false);
        cameraFeedWindow.SetActive(false);
        plinkoScene.SetActive(false);
        cameraFeed.texture = scoutRenderTexture1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToggleNightVision()
    {
        // Color when enabled: #A9F8AA or RGB (169, 248, 170)
        // Color when disabled: #FFB6B7 or RGB (255, 182, 183)
        if (isNightVisionActive)
        {
            isNightVisionActive = false;
            nightVisionFilter.SetActive(false);
            nightVisionImage.color = nvDisabledColor;
            uiAudioManager.PlayNightVisionDisabledAudio();
        }
        else
        {
            isNightVisionActive = true;
            nightVisionFilter.SetActive(true);
            nightVisionImage.color = nvEnabledColor;
            uiAudioManager.PlayNightVisionEnabledAudio();
        }
    }

    public void ShowComputerUI()
    {
        computerUI.SetActive(true);
        gameManager.ShowCursor();
    }

    public void HideComputerUI()
    {
        computerUI.SetActive(false);
        gameManager.HideCursor();
    }

    public void ToggleMap()
    {
        if (isMapShown)
        {
            isMapShown = false;
            mapDisplay.SetActive(false);
        }
        else
        {
            ExitCamera();
            isMapShown = true;
            mapDisplay.SetActive(true);
        }
    }

    public void ShowConsoleInfoWindow()
    {
        consoleInfoWindow.SetActive(true);
    }

    public void HideConsoleInfoWindow()
    {
        consoleInfoWindow.SetActive(false);
    }

    public void ShowCoordsInfoWindow()
    {
        coordsInfoWindow.SetActive(true);
    }

    public void HideCoordsInfoWindow()
    {
        coordsInfoWindow.SetActive(false);
    }

    public RenderTexture GetRenderTexture(int scoutID)
    {
        if (scoutID == 1)
        {
            return scoutRenderTexture1;
        }
        else if (scoutID == 2)
        {
            return scoutRenderTexture2;
        }
        else
        {
            return scoutRenderTexture3;
        }
    }

    public void ViewCamera(int cameraID)
    {
        uiAudioManager.PlayBackgroundMusic();
        if (isMapShown)
            ToggleMap();
        plinkoScene.SetActive(false);
        cameraFeedWindow.SetActive(true);
        if (cameraID == 1 && camera1 != null)
        {
            cameraFeed.texture = scoutRenderTexture1;
            compassManager.UpdateCameraCompass(camera1);
        }
        else if (cameraID == 2 && camera2 != null)
        {
            cameraFeed.texture = scoutRenderTexture2;
            compassManager.UpdateCameraCompass(camera2);
        }
        else if (cameraID == 3 && camera3 != null)
        {
            cameraFeed.texture = scoutRenderTexture3;
            compassManager.UpdateCameraCompass(camera3);
        }
        else if (cameraID == 4)
        {
            uiAudioManager.PlayPlinkoMusic();
            plinkoScene.SetActive(true);
            cameraFeed.texture = plinkoRenderTexture;
            compassManager.UpdateCameraCompass(null);
        }
        else
        {
            cameraFeed.texture = noSignalTexture;
            compassManager.UpdateCameraCompass(null);
        }

    }

    public void ExitCamera()
    {
        cameraFeedWindow.SetActive(false);
        compassManager.UpdateCameraCompass(null);
    }
}
