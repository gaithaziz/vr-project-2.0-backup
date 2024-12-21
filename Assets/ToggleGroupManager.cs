using UnityEngine;
using UnityEngine.UI;

public class ToggleGroupManager : MonoBehaviour
{
    // Class to represent a group of toggles and the buttons controlled by them
    [System.Serializable]
    public class ToggleButtonGroup
    {
        public Toggle toggle;  // The toggle
        public GameObject[] buttons;  // The buttons controlled by this toggle
    }

    // Array to hold all toggle-button groups
    public ToggleButtonGroup[] toggleGroups;

    void Start()
    {
        // Add listeners to all toggles in the toggle groups
        foreach (ToggleButtonGroup group in toggleGroups)
        {
            // When a toggle's value changes, call OnToggleValueChanged with the group
            group.toggle.onValueChanged.AddListener(delegate { OnToggleValueChanged(group); });
        }

        // Initially hide all button groups (optional)
        SetAllButtonsActive(false);
    }

    // Called when a toggle's value changes
    void OnToggleValueChanged(ToggleButtonGroup activeGroup)
    {
        // If the toggle is activated (isOn is true)
        if (activeGroup.toggle.isOn)
        {
            // Show buttons for the active toggle
            SetButtonsActive(activeGroup.buttons, true);

            // Disable other toggles and hide their buttons
            foreach (ToggleButtonGroup group in toggleGroups)
            {
                if (group != activeGroup)
                {
                    // Set the other toggles to off and hide their buttons
                    group.toggle.isOn = false;
                    SetButtonsActive(group.buttons, false);
                }
            }
        }
        else
        {
            // Hide buttons when the toggle is deactivated
            SetButtonsActive(activeGroup.buttons, false);
        }
    }

    // Show or hide the buttons for a specific group
    void SetButtonsActive(GameObject[] buttons, bool isActive)
    {
        // Iterate through each button and set its active state
        foreach (GameObject button in buttons)
        {
            button.SetActive(isActive);
        }
    }

    // Hide or show all buttons for all groups (optional)
    void SetAllButtonsActive(bool isActive)
    {
        // Iterate through each toggle group and set the buttons' active state
        foreach (ToggleButtonGroup group in toggleGroups)
        {
            SetButtonsActive(group.buttons, isActive);
        }
    }
}
