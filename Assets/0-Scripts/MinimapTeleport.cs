using System;
using Unity.Tutorials.Core.Editor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public class MinimapTeleport : MonoBehaviour
{
    [SerializeField] private Transform worldTarget;
    [SerializeField] private TeleportationProvider teleportationProvider;
   

    private XRSimpleInteractable interactable;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
    }

    void OnEnable()
    {
        interactable.hoverEntered.AddListener(OnHoverEntered);
    }

    void OnDisable()
    {
        interactable.hoverEntered.RemoveListener(OnHoverEntered);
    }

    void OnHoverEntered(HoverEnterEventArgs args)
    {
        Debug.Log("Poked " + gameObject.name);
        teleportationProvider.QueueTeleportRequest(new TeleportRequest
        {
            destinationPosition = worldTarget.position,
            matchOrientation = MatchOrientation.WorldSpaceUp
        });
    }
}
