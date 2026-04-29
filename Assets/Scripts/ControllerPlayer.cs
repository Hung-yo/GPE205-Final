using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

public class ControllerPlayer : Controller
{
    public KeyCode moveForwardKey;
    public KeyCode moveBackwardKey;
    public KeyCode moveRightKey;
    public KeyCode moveLeftKey;
    public KeyCode interactKey;
    public GameManager gameManager;
    public ComputerCamManager computerCamManager;
    public Player player;
    public PlayerCamera playerCamera;
    public float mouseSensitivity = 500f;
    private bool moving;
    private float yRotation;
    private float xRotation;
    private bool isGameStarted;
    private bool isFreeCursor;
    private bool isTyping;

    public override void Start()
    {
        gameManager = GameManager.gameManager;
        computerCamManager = ComputerCamManager.computerCamManager;
        player = gameManager.player;
        xRotation = 0f;
        if (playerCamera != null)
        {
            playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }
    }

    public override void MakeDecisions()
    {
        isGameStarted = GameManager.isGameStarted;
        isFreeCursor = GameManager.isFreeCursor;
        isTyping = ComputerCamManager.isTyping;
        if (isGameStarted == true && isTyping == false) // Only process movement inputs when not typing commands
        {
            if (Input.GetKey(moveForwardKey))
            {
                player.MoveForward(player.moveSpeed);
                moving = true;
            }
            if (Input.GetKey(moveBackwardKey))
            {
                player.MoveForward(-player.moveSpeed);
                moving = true;
            }
            if (Input.GetKey(moveRightKey))
            {
                player.MoveRight(player.moveSpeed);
                moving = true;
            }
            if (Input.GetKey(moveLeftKey))
            {
                player.MoveRight(-player.moveSpeed);
                moving = true;
            }
            if (moving)
            {
                computerCamManager.HideComputerUI();
                moving = false;
            }
            if (isFreeCursor == false)
            {
                // Rotate on mouse movement
                float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
                float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
                yRotation += mouseX;
                xRotation -= mouseY;
                xRotation = Mathf.Clamp(xRotation, -90f, 90f);
                player.transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
                playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
                transform.rotation = Quaternion.Euler(0f, yRotation, 0f);
            }
        }
    }

    public override void Update()
    {
        base.Update();
    }
}
