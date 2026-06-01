using UnityEngine;

public class HMDLocomotion : MonoBehaviour
{
    [Header("Controller References")]
    [SerializeField] private Transform hmd;
    [SerializeField] CharacterController characterController;

    [Header("Movement")]
    [SerializeField] private float movementSpeed = 2f;

    [Header("HMD Bounce Detection")]
    [SerializeField] private float minBouncePerFrame = 0.004f;
    [SerializeField] private float bounceAmplifier = 10f;
    [SerializeField] private float bounceThreshold = 0.8f;
    [SerializeField] private float decaySpeed = 1f;

    private float lastHeadY;
    private float currBounceAmount;

    void Start()
    {
        lastHeadY = hmd.localPosition.y;
    }

    void Update()
    {
        float headBounce = Mathf.Abs(hmd.localPosition.y - lastHeadY);

        if(headBounce > minBouncePerFrame) currBounceAmount += headBounce * bounceAmplifier;

        currBounceAmount = Mathf.Min(currBounceAmount, bounceThreshold *2f);
        currBounceAmount -= decaySpeed * Time.deltaTime;
        currBounceAmount = Mathf.Max(0f, currBounceAmount);

        if(currBounceAmount > bounceThreshold)
        {
            float intensity = Mathf.Clamp01((currBounceAmount - bounceThreshold)/bounceThreshold);

            Vector3 forward = hmd.forward;
            forward.y = 0f;
            forward.Normalize();

            Debug.Log("YES");
            characterController.Move(forward * movementSpeed * intensity * Time.deltaTime);

        }

        lastHeadY = hmd.localPosition.y;
    }
}
