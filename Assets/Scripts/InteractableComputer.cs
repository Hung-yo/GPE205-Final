using UnityEngine;

public class InteractableComputer : MonoBehaviour, IInteractable
{
    public float interactionRange;
    public bool isInRange;
    public GameObject marker;
    public AudioSource computerOpenAudio;
    public GameObject interactableText;
    public Player player;
    public GameManager gameManager;
    public ComputerCamManager computerCamManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.gameManager;
        computerCamManager = ComputerCamManager.computerCamManager;
        player = gameManager.player;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
            player = gameManager.player;
        Vector3 distanceVector = player.transform.position - marker.transform.position;
        if (distanceVector.magnitude < interactionRange)
        {
            isInRange = true;
            interactableText.SetActive(true);
        }
        else
        {
            isInRange = false;
            interactableText.SetActive(false);
        }
    }

    public bool CanInteract()
    {
        if (isInRange)
            return true;
        return false;
    }

    public void Interact(Interactor interactor)
    {
        if (computerOpenAudio != null && GameManager.isFreeCursor == false)
        {
            computerOpenAudio.PlayOneShot(computerOpenAudio.clip);
        }
        computerCamManager.ShowComputerUI();
    }
}
