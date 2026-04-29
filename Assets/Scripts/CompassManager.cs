using UnityEngine;
using UnityEngine.UI;

public class CompassManager : MonoBehaviour
{
    public ComputerCamManager computerCamManager;
    public GameObject compassUI;
    public Canvas compassCanvas;
    public GameObject cameraObject;
    private Camera renderCamera;
    public RawImage compassImage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        compassUI.SetActive(false);
        computerCamManager = ComputerCamManager.computerCamManager;
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate the compass UI to match the scout camera's rotation
        if (cameraObject != null && compassImage != null)
        {
            float yaw = cameraObject.transform.eulerAngles.y;
            compassImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, -yaw);
        }
    }

    public void UpdateCameraCompass(GameObject camera)
    {
        if (camera != null)
        {
            cameraObject = camera;
            renderCamera = camera.GetComponent<Camera>();
            compassCanvas.worldCamera = renderCamera;
            compassUI.SetActive(true);
        }
        else
        {
            compassUI.SetActive(false);
        }
    }
}
