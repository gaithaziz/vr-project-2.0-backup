using UnityEngine;
using UnityEngine.XR;

public class RightControllerRaycast : MonoBehaviour
{
    public XRNode rightHandSource = XRNode.RightHand;  // Input source for the right hand
    public float interactionDistance = 1f;              // Max distance to consider for interaction

    private InputDevice rightHandDevice;                // Reference to the right hand device
    private bool isRightTriggerPressed;                  // State of the right trigger button

    void Start()
    {
        // Initialize the InputDevice for the right hand
        rightHandDevice = InputDevices.GetDeviceAtXRNode(rightHandSource);
    }

    void Update()
    {
        // Check if the right trigger button is pressed
        rightHandDevice.TryGetFeatureValue(CommonUsages.triggerButton, out isRightTriggerPressed);

        // Check proximity and trigger for the right hand
        if (isRightTriggerPressed)
        {
            CheckRaycast();
        }
    }

    private void CheckRaycast()
    {
        // Get the position and rotation of the controller
        if (rightHandDevice.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 handPosition) &&
            rightHandDevice.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion handRotation))
        {
            // Create a ray from the controller position in the direction it's pointing
            Ray ray = new Ray(handPosition, handRotation * Vector3.forward);
            RaycastHit hit;

            // Perform the raycast
            if (Physics.Raycast(ray, out hit, interactionDistance))
            {
                // Log the hit object name
                Debug.Log($"Right hand raycast hit: {hit.transform.name}");

                // Optionally, add additional functionality here for what happens when the object is hit
                // Example: hit.transform.GetComponent<YourScript>().SomeMethod();
            }
            else
            {
                Debug.Log("Right hand raycast did not hit any object.");
            }

            // Visualize the ray for debugging purposes
            Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.red);
        }
        else
        {
            Debug.LogError("Right hand failed to get position or rotation.");
        }
    }
}
