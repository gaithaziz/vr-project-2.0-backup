using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Experimental.XR.Interaction;
using UnityEngine.UI;
using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class StartSearch : MonoBehaviour
{
    // Current step in the search process
    private int CurrentStep = 0;

    // References to external scripts and objects
    public LinkedListSearch linkedListSearch;  // Linked list search logic
    public ObjectSpawner objectSpawner;  // Object spawner to manage spawned objects
    public GameObject HeadNode, TailNode, PNode;  // References to the head, tail, and current node in the list
    private bool FoundStatus = false;  // Flag to track if the value was found
    public TextMeshProUGUI FoundStatusTMP, TryAgain, YouWon;  // UI elements for displaying status messages
    public Button VerifyStep, LinkedListGame;  // Buttons for verifying steps and restarting the game
    public StateTracker stateTracker;  // State tracker to save and restore states

    // Method to update the found status to "Not found"
    public void UpdateFoundStatusToFalse()
    {
        FoundStatus = false;
        FoundStatusTMP.text = "Search status: Not found";
    }

    // Method to update the found status to "Found"
    public void UpdateFoundStatusToTrue()
    {
        FoundStatus = true;
        FoundStatusTMP.text = "Search status: Found";
    }

    // Coroutine to start the search process
    public IEnumerator StartSearching()
    {
        int SearchValue = linkedListSearch.SearchValue;  // Value to search for in the list
        int NodeNum = objectSpawner.parentCloneObjects.Count;  // Number of nodes in the list
        int Counter = 0, TotalSteps = NodeNum + 1;  // Step counter and total steps

        // Iterate through each object in the list to find the search value
        foreach (GameObject obj in objectSpawner.parentCloneObjects)
        {
            TextMeshProUGUI valueText = obj.GetComponentInChildren<TextMeshProUGUI>();
            int valueNumber = int.Parse(valueText.text);
            Counter++;
            if (valueNumber == SearchValue)
            {
                TotalSteps = Counter + 1;  // Set the total steps to the current counter + 1
                Debug.Log("Found the value:" + valueNumber);
                break;
            }
        }

        // Get the joint information for the head and tail nodes
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();

        // Check if the head and tail nodes are correctly attached
        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == NodeNum - 1)
        {
            // If the current step is less than the total steps, verify the step
            if (CurrentStep < TotalSteps - 1)
            {
                if (PNode != null)
                {
                    JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
                    if (PNodeINFO.JointID == CurrentStep)
                    {
                        Debug.Log("Step Verified 1");

                        // Track the current state of the list
                        stateTracker.TrackState();
                        stateTracker.TrackHeadNTailState();
                        stateTracker.TrackPNodeState();

                        CurrentStep++;

                        // Disable and hide the verify button temporarily
                        VerifyStep.interactable = false;
                        VerifyStep.GetComponent<Image>().enabled = false;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(false);
                        }

                        yield return new WaitForSeconds(3f);

                        // Re-enable the verify button after a delay
                        VerifyStep.interactable = true;
                        VerifyStep.GetComponent<Image>().enabled = true;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(true);
                        }
                    }
                    else
                    {
                        Debug.Log("PNode not connected correctly");

                        // Disable and hide the verify button, show try again message
                        VerifyStep.interactable = false;
                        VerifyStep.GetComponent<Image>().enabled = false;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(false);
                        }

                        TryAgain.gameObject.SetActive(true);
                        yield return new WaitForSeconds(3f);
                        TryAgain.gameObject.SetActive(false);

                        // Re-enable the verify button and restore the state
                        VerifyStep.interactable = true;
                        VerifyStep.GetComponent<Image>().enabled = true;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(true);
                        }

                        stateTracker.RestoreState();
                        stateTracker.RestoreHeadNTailState();
                        stateTracker.RestorePNodeState();

                        FixedJoint PNodeJoint = PNode.GetComponent<FixedJoint>();
                        Destroy(PNodeJoint);
                        PNodeINFO.JointCreated = false;
                        Debug.Log("FixedJoint on PNode destroyed.");
                    }
                }
            }
            // If the current step is the last step, check if the game is won
            else if (CurrentStep == TotalSteps - 1)
            {
                if (!PNode.activeSelf && FoundStatus || (!FoundStatus || (!FoundStatus && TotalSteps == NodeNum + 1)))
                {
                    Debug.Log("Game won");
                    CurrentStep = 0;

                    objectSpawner.gameObject.SetActive(true);
                    objectSpawner.FixCloneOrder();
                    objectSpawner.gameObject.SetActive(false);

                    YouWon.gameObject.SetActive(true);

                    // Disable and hide the verify button, invoke the game restart
                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);

                    // Hide the try again and you won messages
                    TryAgain.gameObject.SetActive(false);
                    YouWon.gameObject.SetActive(false);

                    CurrentStep = 0;

                    // Re-enable the verify button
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
                    Debug.Log("PNode not deleted");

                    // Disable and hide the verify button, show try again message
                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);
                    TryAgain.gameObject.SetActive(false);

                    // Re-enable the verify button and restore the state
                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestorePNodeState();

                    FixedJoint PNodeJoint = PNode.GetComponent<FixedJoint>();
                    JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
                    Destroy(PNodeJoint);
                    PNodeINFO.JointCreated = false;
                    Debug.Log("FixedJoint on PNode destroyed.");
                }
            }
        }
        else
        {
            Debug.Log("Head or Tail node Not attached");

            // Disable and hide the verify button, show try again message
            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            TryAgain.gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);
            TryAgain.gameObject.SetActive(false);

            // Re-enable the verify button and restore the state
            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();
            stateTracker.RestorePNodeState();

            FixedJoint PNodeJoint = PNode.GetComponent<FixedJoint>();
            JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
            Destroy(PNodeJoint);
            PNodeINFO.JointCreated = false;
            Debug.Log("FixedJoint on PNode destroyed.");
        }
    }

    // Method to start the search verification process
    public void StartVerifySearching()
    {
        Debug.Log("Starting Verification...");
        StartCoroutine(StartSearching());
    }
}
