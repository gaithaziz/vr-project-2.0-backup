using UnityEngine;
using TMPro;

public class LinkedListPosition : MonoBehaviour
{
    // Reference to the ObjectSpawner to access the list of parentCloneObjects
    public ObjectSpawner objectSpawner;

    // Variable to store the current position in the list
    private int position = 0;

    // TextMeshProUGUI component to display the current position
    public TextMeshProUGUI PositionTMP;

    // Method to get the current position
    public int GetPosition()
    {
        return position; // Return the current position
    }

    // Method to increase the position by 1, ensuring it doesn't exceed the count of parentCloneObjects
    public void IncreasePosition()
    {
        if (position < objectSpawner.parentCloneObjects.Count) // Check if position is less than the number of objects
        {
            position++; // Increase the position by 1
            UpdatePosition(); // Update the displayed position
        }
    }

    // Method to decrease the position by 1, ensuring it doesn't go below 0
    public void DecreasePosition()
    {
        if (position > 0) // Check if position is greater than 0
        {
            position--; // Decrease the position by 1
            UpdatePosition(); // Update the displayed position
        }
    }

    // Method to set the position to the head (first element) of the list
    public void HeadPosition()
    {
        if (objectSpawner.parentCloneObjects.Count > 0) // Check if there are objects in the list
        {
            position = 0; // Set position to 0 (head)
            UpdatePosition(); // Update the displayed position
        }
    }

    // Method to set the position to the tail (last element) of the list
    public void TailPosition()
    {
        if (objectSpawner.parentCloneObjects.Count > 0) // Check if there are objects in the list
        {
            position = objectSpawner.parentCloneObjects.Count; // Set position to the last element
            UpdatePosition(); // Update the displayed position
        }
    }

    // Method to update the displayed position in the TextMeshProUGUI component
    public void UpdatePosition()
    {
        PositionTMP.text = "Position: " + position.ToString(); // Update the text to show the current position
    }
}
