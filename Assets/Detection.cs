using UnityEngine;
using UnityEngine.XR;

public class VRObjectProximitySelector : MonoBehaviour
{
    public XRNode leftHandSource = XRNode.LeftHand;   // Input source for the left hand
    public XRNode rightHandSource = XRNode.RightHand; // Input source for the right hand
    public float interactionDistance = 10f;            // Max distance to consider for interaction

    private InputDevice leftHandDevice;
    private InputDevice rightHandDevice;
    private bool isLeftTriggerPressed;
    private bool isRightTriggerPressed;

    void Start()
    {
        // Initialize the InputDevices for both hands
        leftHandDevice = InputDevices.GetDeviceAtXRNode(leftHandSource);
        rightHandDevice = InputDevices.GetDeviceAtXRNode(rightHandSource);
    }

    void Update()
    {
        // Check if the left trigger button is pressed
        leftHandDevice.TryGetFeatureValue(CommonUsages.triggerButton, out isLeftTriggerPressed);

        // Check if the right trigger button is pressed
        rightHandDevice.TryGetFeatureValue(CommonUsages.triggerButton, out isRightTriggerPressed);

        // Check for interaction for the left hand
        if (isLeftTriggerPressed)
        {
            CheckRaycast(leftHandDevice, "Left Hand");
        }

        // Check for interaction for the right hand
        if (isRightTriggerPressed)
        {
            CheckRaycast(rightHandDevice, "Right Hand");
        }
    }

    private void CheckRaycast(InputDevice handDevice, string handName)
    {
        // Get the position and rotation of the controller
        if (handDevice.TryGetFeatureValue(CommonUsages.devicePosition, out Vector3 handPosition) &&
            handDevice.TryGetFeatureValue(CommonUsages.deviceRotation, out Quaternion handRotation))
        {
            // Create a ray from the controller position in the direction it's pointing
            Ray ray = new Ray(handPosition, handRotation * Vector3.forward);
            RaycastHit hit;

            // Perform the raycast
            if (Physics.Raycast(ray, out hit, interactionDistance))
            {
                // Check if the raycast hit this GameObject
                if (hit.transform == transform)
                {
                    Debug.Log(handName + " pressed trigger on object: " + gameObject.name);
                }
            }
            else
            {
                Debug.Log(handName + " raycast did not hit any object.");
                // Log the ray's position and direction
                Debug.Log($"Ray Position: {ray.origin}, Ray Direction: {ray.direction}");
            }

            // Optional: Visualize the ray for debugging purposes
            Debug.DrawRay(ray.origin, ray.direction * interactionDistance, Color.red);
        }
        else
        {
            Debug.LogError(handName + " failed to get controller position or rotation.");
        }
    }

}
