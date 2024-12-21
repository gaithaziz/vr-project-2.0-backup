using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LinkedListSearch : MonoBehaviour
{
    // The value to be searched in the linked list
    public int SearchValue = 0;

    // TextMeshProUGUI component to display the current search value
    public TextMeshProUGUI SearchValueTMP;

    // Method to increase the search value by 1, ensuring it doesn't exceed 9
    public void InreaseSearchValue()
    {
        if (SearchValue < 9) // Check if the search value is less than 9
        {
            SearchValue++; // Increase the search value by 1
            UpdateSearchValueTMP(); // Update the displayed search value
        }
    }

    // Method to decrease the search value by 1, ensuring it doesn't go below 0
    public void DecreaseSearchValue()
    {
        if (SearchValue > 0) // Check if the search value is greater than 0
        {
            SearchValue--; // Decrease the search value by 1
            UpdateSearchValueTMP(); // Update the displayed search value
        }
    }

    // Method to update the displayed search value in the TextMeshProUGUI component
    public void UpdateSearchValueTMP()
    {
        SearchValueTMP.text = "Search value: " + SearchValue.ToString(); // Update the text to show the current search value
    }
}
