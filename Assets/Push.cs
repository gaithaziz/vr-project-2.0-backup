using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Push : MonoBehaviour
{
    // UI elements for feedback and interaction
    public TextMeshProUGUI TryAgain, YouWon;
    public Button VerifyStep, StacksGame;

    // Linked list position and object spawner references
    public LinkedListPosition PushPosition;
    public ObjectSpawner objectSpawner;

    // Game objects and state tracker references
    public GameObject objectSpawnerButton, TopNode, CreateStack, VerifyStepObject;
    public StateTracker stateTracker;

    // Variables for tracking node counts and steps
    private int StartingNodeNum;
    private int counters = 0, CurrentStep = 0;

    // Method to count the initial number of nodes in the object spawner
    public void CountNodeNum()
    {
        StartingNodeNum = objectSpawner.parentCloneObjects.Count;
    }

    // Coroutine to verify the push steps in the game
    private IEnumerator VerifyPush()
    {
        // Get the JointINFO component of the TopNode
        JointINFO TopNodeINFO = TopNode.GetComponent<JointINFO>();

        // Step 0: Verify if the new node is correctly connected to the top node
        if (CurrentStep == 0)
        {
            if (objectSpawner.parentCloneObjects.Count > StartingNodeNum && TopNodeINFO.JointID == 0)
            {
                Debug.Log("Step verified 1");
                CurrentStep++;

                // Track the state and top node state
                stateTracker.TrackState();
                stateTracker.TrackTopNodeState();

                // Disable and hide the VerifyStep button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                yield return new WaitForSeconds(3f);

                // Re-enable and show the VerifyStep button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
            else
            {
                Debug.Log("New Node not connected correctly");

                // Disable the VerifyStep button and show TryAgain
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                TryAgain.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                TryAgain.gameObject.SetActive(false);

                // Show the object spawner button and restore the state
                objectSpawnerButton.SetActive(true);
                stateTracker.RestoreState();
                stateTracker.RestoreTopNodeState();

                // Re-enable the VerifyStep button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
        // Step 1: Verify if the spawned node is connected correctly
        else if (CurrentStep == 1)
        {
            GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
            JointINFO SpawnedNodeINFO = SpawnedNode.GetComponent<JointINFO>();

            if (SpawnedNodeINFO.JointID == 0)
            {
                Debug.Log("Step verified 2");

                CurrentStep++;

                // Track the state and top node state
                stateTracker.TrackState();
                stateTracker.TrackTopNodeState();

                // Disable and hide the VerifyStep button temporarily
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                yield return new WaitForSeconds(3f);

                // Re-enable and show the VerifyStep button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
            else
            {
                Debug.Log("New node not connected correctly");

                // Restore the state and top node state
                stateTracker.RestoreState();
                stateTracker.RestoreTopNodeState();

                // Disable the VerifyStep button and show TryAgain
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                TryAgain.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                TryAgain.gameObject.SetActive(false);

                // Re-enable the VerifyStep button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
        // Step 2: Verify if the game is won by checking the node order
        else if (CurrentStep == 2)
        {
            if (TopNodeINFO.JointID == StartingNodeNum)
            {
                // Delete the VerifyStepObject and show the "You Won" message
                DeleteSelf VerifyStepObjectDELETE = VerifyStepObject.GetComponent<DeleteSelf>();
                VerifyStepObjectDELETE.DeleteChild();
                Debug.Log("Game won");
                objectSpawner.FixCloneOrderForStack();

                TopNodeINFO.JointID = 0;
                CurrentStep = 0;

                YouWon.gameObject.SetActive(true);

                // Disable and hide the VerifyStep button
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                // Invoke the StacksGame button click
                StacksGame.onClick.Invoke();

                yield return new WaitForSeconds(3f);

                // Delete the VerifyStep and hide "You Won" message
                DeleteSelf VeriftStepDELETE = VerifyStep.GetComponent<DeleteSelf>();
                VeriftStepDELETE.DeleteChild();
                YouWon.gameObject.SetActive(false);

                counters = 0;
                CurrentStep = 0;

                // Re-enable the VerifyStep button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }

                // Hide the VerifyStep button
                VerifyStep.gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("didn't delete nodes");

                // Disable the VerifyStep button and show TryAgain
                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                TryAgain.gameObject.SetActive(true);
                yield return new WaitForSeconds(3f);
                TryAgain.gameObject.SetActive(false);

                // Restore the state and top node state
                stateTracker.RestoreState();
                stateTracker.RestoreTopNodeState();

                // Re-enable the VerifyStep button
                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
    }

    // Method to start the verification process
    public void StartVerifyPushPosition()
    {
        StartCoroutine(VerifyPush());
    }
}
