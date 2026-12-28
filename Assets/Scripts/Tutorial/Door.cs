
using UnityEngine;
using UnityEngine.InputSystem;

public class Door : MonoBehaviour
{
    [Header("Door Settings")]
    [SerializeField] private GameObject objectToDisable;

    [Header("UI Settings")]
    [SerializeField] private GameObject interactionUI;

    [Header("Input")]
    [SerializeField] private Key interactKey = Key.E;

    private bool playerNearby;

    private void Start()
    {
        interactionUI.SetActive(false);
    }

    private void Update()
    {
        if (playerNearby && Keyboard.current != null &&
            Keyboard.current[interactKey].wasPressedThisFrame)
        {
            OpenDoor();
        }
    }

    private void OpenDoor()
    {
        if (objectToDisable != null)
        {
            objectToDisable.SetActive(false);
        }

        interactionUI.SetActive(false);

        Debug.Log("Door Opened!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            interactionUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            interactionUI.SetActive(false);
        }
    }
}

