using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Peek : MonoBehaviour
{
    // UI elements to display status and messages
    public TextMeshProUGUI TryAgain, YouWon, PeekStatus;

    // Buttons to verify steps and start the game
    public Button VerifyStep, StacksGame;

    // Reference to the ObjectSpawner for managing objects in the game
    public ObjectSpawner objectSpawner;

    // Variables to track the starting node number and current peek index
    private int StartingNodeNum, PeekIndex = 0;

    // Method to set the peek index to the front (head) of the list and update the UI status
    public void PeekIndexHead()
    {
        PeekIndex = 0;
        PeekStatus.text = "Peek Status: Front";
    }

    // Method to set the peek index to the back (tail) of the list and update the UI status
    public void PeekIndexTail()
    {
        PeekIndex = objectSpawner.parentCloneObjects.Count - 1;
        PeekStatus.text = "Peek Status: Rear";
    }

    // Method to add the ChangeColorWhenGrabbed script to all objects in the list
    public void AddScripts()
    {
        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            objectSpawner.parentCloneObjects[i].AddComponent<ChangeColorWhenGrabbed>();
        }
    }

    // Method to remove the ChangeColorWhenGrabbed script from all objects in the list
    public void RemoveScripts()
    {
        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            ChangeColorWhenGrabbed script = objectSpawner.parentCloneObjects[i].GetComponent<ChangeColorWhenGrabbed>();

            // Check if the script exists and if the object is green
            if (script != null)
            {
                // If the object is green, reset its color to the original color
                if (script.isGreen)
                {
                    Renderer objectRenderer = objectSpawner.parentCloneObjects[i].GetComponent<Renderer>();
                    if (objectRenderer != null)
                    {
                        objectRenderer.material.color = script.originalColor;
                    }
                }

                // Destroy the script after the object has been processed
                Destroy(script);
            }
        }
    }

    // Coroutine to verify if the correct object has been selected (peeked)
    public IEnumerator VerifyPeek()
    {
        int GreenNum = 0; // Count of green objects
        bool CorrectGreen = false; // Flag to check if the correct object is green

        // Loop through all objects to check their color status
        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            ChangeColorWhenGrabbed ParentColor = objectSpawner.parentCloneObjects[i].GetComponentInParent<ChangeColorWhenGrabbed>();

            // Check if the object has the ChangeColorWhenGrabbed script and if it's green
            if (ParentColor != null && ParentColor.isGreen)
            {
                GreenNum++; // Increment the count of green objects

                // Check if the current object is the correct one (based on the peek index)
                if (i == PeekIndex)
                    CorrectGreen = true;
            }
        }

        // If the correct object is green, the player wins the game
        if (CorrectGreen)
        {
            Debug.Log("Game won");

            // Remove scripts and update UI for winning
            RemoveScripts();

            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            YouWon.gameObject.SetActive(true);
            StacksGame.onClick.Invoke();

            yield return new WaitForSeconds(3f);

            YouWon.gameObject.SetActive(false);

            // Reset the VerifyStep button for the next round
            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }
            VerifyStep.gameObject.SetActive(false);
        }
        else
        {
            // If the wrong object is selected, display the TryAgain message
            Debug.Log("Wrong node");

            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            TryAgain.gameObject.SetActive(true);
            yield return new WaitForSeconds(3f);
            TryAgain.gameObject.SetActive(false);

            // Reset the VerifyStep button for the next round
            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }
        }
    }

    // Method to start the VerifyPeek coroutine
    public void StartVerifyPeek()
    {
        StartCoroutine(VerifyPeek());
    }
}
