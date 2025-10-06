using UnityEngine;
using TMPro;

/// <summary>
/// Manages the position within a list of objects and updates the position display using TextMeshPro.
/// </summary>
public class DeletePosition : MonoBehaviour
{
    /// <summary>
    /// Reference to the ObjectSpawner component that manages the list of spawned objects.
    /// </summary>
    public ObjectSpawner objectSpawner;

    /// <summary>
    /// The current position index within the list of objects.
    /// </summary>
    private int position = 0;

    /// <summary>
    /// Reference to the TextMeshProUGUI component that displays the current position.
    /// </summary>
    public TextMeshProUGUI PositionTMP;

    /// <summary>
    /// Gets the current position index.
    /// </summary>
    /// <returns>The current position as an integer.</returns>
    public int GetPosition()
    {
        return position;
    }

    /// <summary>
    /// Increases the position index by 1, up to the maximum count of objects in the list.
    /// Updates the position display.
    /// </summary>
    public void IncreasePosition()
    {
        if (position < objectSpawner.parentCloneObjects.Count - 1)
        {
            position++;
            UpdatePosition();
        }
    }

    /// <summary>
    /// Decreases the position index by 1, down to a minimum of 0.
    /// Updates the position display.
    /// </summary>
    public void DecreasePosition()
    {
        if (position > 0)
        {
            position--;
            UpdatePosition();
        }
    }

    /// <summary>
    /// Resets the position index to the start (0) if the list contains objects.
    /// Updates the position display.
    /// </summary>
    public void HeadPosition()
    {
        if (objectSpawner.parentCloneObjects.Count > 0)
        {
            position = 0;
            UpdatePosition();
        }
    }

    /// <summary>
    /// Sets the position index to the end (count of objects) if the list contains objects.
    /// Updates the position display.
    /// </summary>
    public void TailPosition()
    {
        if (objectSpawner.parentCloneObjects.Count > 0)
        {
            position = objectSpawner.parentCloneObjects.Count - 1;
            UpdatePosition();
        }
    }

    /// <summary>
    /// Updates the TextMeshPro display with the current position index.
    /// </summary>
    public void UpdatePosition()
    {
        PositionTMP.text = "Position: " + position.ToString();
    }
}
