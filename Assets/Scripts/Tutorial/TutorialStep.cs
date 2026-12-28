using UnityEngine;
[System.Serializable]
public class TutorialStep
{
    [TextArea(2, 5)]
    public string instruction;

    public bool requiresMarker;

    public Transform markerPosition;
}
