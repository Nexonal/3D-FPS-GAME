using UnityEngine;

public class TutorialMarker : MonoBehaviour
{
    private TutorialManager tutorialManager;

    public void Initialize(TutorialManager manager)
    {
        tutorialManager = manager;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            tutorialManager.ReachMarker();
        }
    }
}
