using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Changes the color of a GameObject when it is grabbed using XR Interaction Toolkit.
/// Alternates between the original color and green each time it is grabbed.
/// </summary>
public class ChangeColorWhenGrabbed : MonoBehaviour
{
    /// <summary>
    /// Reference to the XRGrabInteractable component attached to this GameObject.
    /// </summary>
    private XRGrabInteractable grabInteractable;

    /// <summary>
    /// Renderer component of the GameObject, used to change its material color.
    /// </summary>
    private Renderer objectRenderer;

    /// <summary>
    /// The original color of the GameObject's material.
    /// </summary>
    public Color originalColor;

    /// <summary>
    /// Indicates whether the GameObject is currently green.
    /// </summary>
    public bool isGreen = false;

    /// <summary>
    /// Called when the script instance is being loaded.
    /// Initializes references and registers the grab event listener.
    /// </summary>
    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        objectRenderer = GetComponent<Renderer>();

        // Store the original color of the object.
        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }

        // Register the event listener for when the object is grabbed.
        grabInteractable.selectEntered.AddListener(OnGrab);
    }

    /// <summary>
    /// Called when the script is destroyed. Unregisters the grab event listener.
    /// </summary>
    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
    }

    /// <summary>
    /// Event handler called when the GameObject is grabbed.
    /// Toggles the color of the object between its original color and green.
    /// </summary>
    /// <param name="args">The event arguments associated with the grab action.</param>
    private void OnGrab(SelectEnterEventArgs args)
    {
        if (objectRenderer != null)
        {
            if (isGreen)
            {
                objectRenderer.material.color = originalColor;
            }
            else
            {
                objectRenderer.material.color = Color.green;
            }

            // Toggle the isGreen state.
            isGreen = !isGreen;
        }
    }
}
