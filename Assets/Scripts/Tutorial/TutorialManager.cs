using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
public class TutorialManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TMP_Text instructionText;
    [SerializeField] private Button continueButton;

    [Header("Tutorial Settings")]
    [SerializeField] private TutorialStep[] tutorialSteps;
    [SerializeField] private GameObject markerPrefab;
    [SerializeField] private Transform player;

    [SerializeField] private PlayerInput playerInput;

    private int currentStepIndex = 0;

    private GameObject currentMarker;

    private bool waitingForMarker;



    private void Start()
    {
        continueButton.onClick.AddListener(ContinueTutorial);

        ShowCurrentStep();
    }
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ContinueTutorial();
        }
    }

    private void ShowCurrentStep()
    {
        if (currentStepIndex >= tutorialSteps.Length)
        {
            CompleteTutorial();
            return;
        }

        TutorialStep step = tutorialSteps[currentStepIndex];

        instructionText.text = step.instruction;

        tutorialPanel.SetActive(true);

        continueButton.gameObject.SetActive(!step.requiresMarker);

        if (step.requiresMarker)
        {
            SpawnMarker(step.markerPosition.position);
        }
    }

    public void ContinueTutorial()
    {
        currentStepIndex++;

        ShowCurrentStep();
    }

    private void SpawnMarker(Vector3 position)
    {
        currentMarker = Instantiate(
            markerPrefab,
            position,
            Quaternion.identity
        );

        TutorialMarker marker = currentMarker.GetComponent<TutorialMarker>();

        marker.Initialize(this);

        waitingForMarker = true;
    }
    public void ReachMarker()
    {
        if (!waitingForMarker)
            return;

        waitingForMarker = false;

        Destroy(currentMarker);

        currentStepIndex++;

        ShowCurrentStep();
    }
    private void CompleteTutorial()
    {
        tutorialPanel.SetActive(false);

        Debug.Log("Tutorial Completed!");
    }

}
