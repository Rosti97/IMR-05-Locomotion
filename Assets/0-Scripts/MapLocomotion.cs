using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class MapLocomotion : MonoBehaviour
{
    public Transform palmTransform;
    public GameObject minimap;

    public float showThreshold = 0.7f;
    public float hideThreshold = 0.5f;

    private bool isVisible;

    void Update()
    {
        float dot = Vector3.Dot(-palmTransform.up, Vector3.up);

        if (!isVisible && dot > showThreshold)
        {
            minimap.SetActive(true);
            isVisible = true;
        }
        else if (isVisible && dot < hideThreshold)
        {
            minimap.SetActive(false);
            isVisible = false;
        }
    }
}