using UnityEngine;
using TMPro;

public class LinkedListSize : MonoBehaviour
{
    // Variable to hold the desired size of the linked list
    private int DesiredSize = 2;

    // References to the TextMeshProUGUI components for displaying the desired and current sizes
    public TextMeshProUGUI DesiredSizeTMP, CurrentSizeTMP;

    // Reference to the ObjectSpawner script to access the list of spawned objects
    public ObjectSpawner objectSpawner;

    // Method to get the current desired size
    public int GetSize()
    {
        return DesiredSize;
    }

    // Method to randomize the desired size between 2 and 5
    public void Randomize()
    {
        DesiredSize = Random.Range(2, 6);
        UpdateDesiredSize();
    }

    // Method to increase the desired size, ensuring it does not exceed 5
    public void IncreaseSize()
    {
        if (DesiredSize < 5)
        {
            DesiredSize++;
        }

        UpdateDesiredSize();
    }

    // Method to decrease the desired size, ensuring it does not go below 2
    public void DecreaseSize()
    {
        if (DesiredSize > 2)
        {
            DesiredSize--;
        }

        UpdateDesiredSize();
    }

    // Method to update the displayed desired size
    private void UpdateDesiredSize()
    {
        DesiredSizeTMP.text = "Desired size: " + DesiredSize.ToString();
    }

    // Method to update the displayed current size based on the number of parent clone objects
    public void UpdateCurrentSize()
    {
        CurrentSizeTMP.text = "Current size: " + objectSpawner.parentCloneObjects.Count.ToString();
    }
}
