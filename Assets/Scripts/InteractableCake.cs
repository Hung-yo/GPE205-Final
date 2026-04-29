using UnityEngine;

public class InteractableCake : MonoBehaviour, IInteractable
{
    public float interactionRange;
    public bool isInRange;
    public GameObject marker;
    public AudioSource eatAudio;
    public Player player;
    public GameManager gameManager;
    public GameObject fullCake;
    public GameObject partialCake;
    public GameObject cakeSlice;
    private int cakeStage;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = GameManager.gameManager;
        fullCake.SetActive(true);
        partialCake.SetActive(false);
        cakeSlice.SetActive(false);
        cakeStage = 0;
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
        }
        else
        {
            isInRange = false;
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
        if (eatAudio != null)
        {
            eatAudio.PlayOneShot(eatAudio.clip);
        }
        cakeStage++;
        if (cakeStage == 1)
        {
            fullCake.SetActive(false);
            partialCake.SetActive(true);
        }
        else if (cakeStage == 2)
        {
            partialCake.SetActive(false);
            cakeSlice.SetActive(true);
        }
        else
        {
            cakeSlice.SetActive(false);
        }
    }
}
