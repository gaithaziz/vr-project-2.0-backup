using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Handles detachment of FixedJoint components from objects when grabbed using XR Interaction Toolkit.
/// Manages controller input to remove joints and updates joint-related information.
/// </summary>
public class Detach : MonoBehaviour
{
    /// <summary>
    /// The FixedJoint component on the currently grabbed object, if it exists.
    /// </summary>
    private FixedJoint currentGrabbedFixedJoint;

    /// <summary>
    /// The XRGrabInteractable component attached to this GameObject.
    /// </summary>
    private XRGrabInteractable grabInteractable;

    /// <summary>
    /// The left-hand controller input device.
    /// </summary>
    private InputDevice leftController;

    /// <summary>
    /// The right-hand controller input device.
    /// </summary>
    private InputDevice rightController;

    /// <summary>
    /// The currently grabbed GameObject.
    /// </summary>
    private GameObject currentGrabbedObject;

    /// <summary>
    /// The JointINFO component of the currently grabbed object, used for joint state management.
    /// </summary>
    private JointINFO jointInfo;

    /// <summary>
    /// A flag indicating whether a joint can be created.
    /// Prevents rapid joint creation.
    /// </summary>
    private bool canCreateJoint = true; 

    /// <summary>
    /// Initializes references and sets up event listeners for grab interactions.
    /// </summary>
    private void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(OnSelectEntered);
        grabInteractable.selectExited.AddListener(OnSelectExited);

        leftController = InputDevices.GetDeviceAtXRNode(XRNode.LeftHand);
        rightController = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
    }

    /// <summary>
    /// Updates the state of the controllers and checks for trigger input to destroy FixedJoints.
    /// </summary>
    private void Update()
    {
        if (currentGrabbedFixedJoint != null && (IsTriggerPressed(leftController) || IsTriggerPressed(rightController)))
        {

            Destroy(currentGrabbedFixedJoint);
            //Debug.Log("Fixed Joint broken on " + currentGrabbedObject.name);

            jointInfo = currentGrabbedObject.GetComponent<JointINFO>();
            if (jointInfo != null)
            {
                jointInfo.JointCreated = false;
                jointInfo.JointID = -1;
            }

            currentGrabbedFixedJoint = null;
            canCreateJoint = false; 

            StartCoroutine(JointCreationCooldown());
        }
    }

    /// <summary>
    /// Called when an object is grabbed. Updates references and joint information.
    /// </summary>
    /// <param name="args">Event arguments containing details about the grab interaction.</param>
    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        currentGrabbedObject = args.interactableObject.transform.gameObject;
        currentGrabbedFixedJoint = currentGrabbedObject.GetComponent<FixedJoint>();
        jointInfo = currentGrabbedObject.GetComponent<JointINFO>();

        if (jointInfo == null)
        {
            jointInfo = currentGrabbedObject.AddComponent<JointINFO>();
        }

        if (currentGrabbedFixedJoint != null)
        {
            jointInfo.JointCreated = true;
            //Debug.Log("Currently grabbing: " + currentGrabbedObject.name + " with FixedJoint.");
        }
        else
        {
         //   Debug.Log("Currently grabbing: " + currentGrabbedObject.name + ", Joint: Not Found");
        }
    }

    /// <summary>
    /// Called when an object is released. Resets references.
    /// </summary>
    /// <param name="args">Event arguments containing details about the release interaction.</param>
    private void OnSelectExited(SelectExitEventArgs args)
    {
        currentGrabbedObject = null;
        currentGrabbedFixedJoint = null;
        jointInfo = null;
    }

    /// <summary>
    /// Checks whether the trigger button on a controller is pressed.
    /// </summary>
    /// <param name="controller">The controller to check.</param>
    /// <returns>True if the trigger is pressed; otherwise, false.</returns>
    private bool IsTriggerPressed(InputDevice controller)
    {
        if (controller.isValid)
        {
            if (controller.TryGetFeatureValue(CommonUsages.triggerButton, out bool isPressed))
            {
                return isPressed;
            }
        }
        return false;
    }

    /// <summary>
    /// Cooldown coroutine to prevent rapid joint creation.
    /// </summary>
    /// <returns>Enumerator for the coroutine.</returns>
    private System.Collections.IEnumerator JointCreationCooldown()
    {
        yield return new WaitForSeconds(2f);
        canCreateJoint = true;
    }
}
