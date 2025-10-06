using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Pop : MonoBehaviour
{
    // UI elements for displaying messages and buttons
    public TextMeshProUGUI TryAgain, YouWon;
    public Button VerifyStep, StacksGame;

    // References to the ObjectSpawner, nodes, and state tracker
    public ObjectSpawner objectSpawner;
    public GameObject TopNode, PNode;
    public StateTracker stateTracker;

    // Variables for tracking the state of the game
    private int StartingNodeNum;
    private int counters = 0, CurrentStep = 0;

    // Method to count the number of nodes in the objectSpawner's list
    public void CountNodeNum()
    {
        StartingNodeNum = objectSpawner.parentCloneObjects.Count;
    }

    // Coroutine to verify the pop operation in steps
    private IEnumerator VerifyPop()
    {
        // Get the JointINFO component of the TopNode
        JointINFO TopNodeINFO = TopNode.GetComponent<JointINFO>();

        // Step 0: Verify if the PNode is correctly disconnected
        if (CurrentStep == 0)
        {
            JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
           

            // If PNode is correctly disconnected (JointID == 0)
            if (PNodeINFO.JointID == 0 && TopNodeINFO.JointID == 0)
            {
                Debug.Log("Step verified 1");

                // Move to next step
                CurrentStep++;

                // Track the state of the game
                stateTracker.TrackState();
                stateTracker.TrackTopNodeState();
                stateTracker.TrackPNodeState();

                // Disable the verify button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Wait for 3 seconds before re-enabling the button
                yield return new WaitForSeconds(3f);

                // Re-enable the verify button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
            else
            {
                Debug.Log("P or Top Node not disconnected correctly");

                // Disable the verify button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Show the "Try Again" message
                TryAgain.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                TryAgain.gameObject.SetActive(false);

                // Restore the previous state
                stateTracker.RestoreState();
                stateTracker.RestoreTopNodeState();
                stateTracker.RestorePNodeState();

                // Destroy the FixedJoint on PNode to reset the connection
                FixedJoint PNodeJOINT = PNode.GetComponent<FixedJoint>();
                Destroy(PNodeJOINT);

                // Re-enable the verify button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
        // Step 1: Verify if the TopNode is correctly connected (JointID == 1)
        else if (CurrentStep == 1)
        {
            // If the TopNode is connected correctly (JointID == 1)
            if (TopNodeINFO.JointID == 1)
            {
                Debug.Log("step verified 2");

                // Move to next step
                CurrentStep++;

                // Track the state of the game
                stateTracker.TrackState();
                stateTracker.TrackTopNodeState();
                stateTracker.TrackPNodeState();

                // Disable the verify button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Wait for 3 seconds before re-enabling the button
                yield return new WaitForSeconds(3f);

                // Re-enable the verify button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
            else
            {
                Debug.Log("TopNode not connected properly");

                // Disable the verify button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Show the "Try Again" message
                TryAgain.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                TryAgain.gameObject.SetActive(false);

                // Restore the previous state
                stateTracker.RestoreState();
                stateTracker.RestoreTopNodeState();
                stateTracker.RestorePNodeState();

                // Re-enable the verify button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
        // Step 2: Verify if the PNode is no longer active (i.e., it was successfully popped)
        else if (CurrentStep == 2)
        {
            // If PNode is not active (successfully popped)
            if (!PNode.activeSelf)
            {
                Debug.Log("Game won");

                // Remove the first object from the objectSpawner's list
                objectSpawner.parentCloneObjects.RemoveAt(0);

                // Fix the order of the clones in the stack
                objectSpawner.FixCloneOrderForStack();
                TopNodeINFO.JointID = 0;

                // Reset the step and counters
                CurrentStep = 0;

                // Show the "You Won" message
                YouWon.gameObject.SetActive(true);

                // Disable the verify button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Trigger the StacksGame button click
                StacksGame.onClick.Invoke();

                // Wait for 3 seconds before hiding the "You Won" message
                yield return new WaitForSeconds(3f);

                // Hide the "You Won" message
                YouWon.gameObject.SetActive(false);

                // Reset the counters and current step
                counters = 0;
                CurrentStep = 0;

                // Re-enable the verify button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }

                // Hide the verify button
                VerifyStep.gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("Top node not connected correctly");

                // Restore the previous state
                stateTracker.RestoreState();
                stateTracker.RestoreTopNodeState();
                stateTracker.RestorePNodeState();

                // Disable the verify button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Show the "Try Again" message
                TryAgain.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                TryAgain.gameObject.SetActive(false);

                // Re-enable the verify button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
    }

    // Method to start the pop verification process
    public void StartVerifyPopPosition()
    {
        StartCoroutine(VerifyPop());
    }
}
