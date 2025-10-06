using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.Properties;
using UnityEngine;
using UnityEngine.UI;

/*
The `LinkedListDelete` class manages the deletion operations in a linked list simulation within a Unity game. It provides functionality to handle deletion at the start, middle, end, or as part of a dequeue operation, ensuring that every step is validated and the user is provided with feedback.

## Public Variables:
- **TryAgain**: A `TextMeshProUGUI` element to display a retry message when a step fails.
- **YouWon**: A `TextMeshProUGUI` element to display a success message when the game is completed successfully.
- **VerifyStep**: A `Button` for verifying each deletion step.
- **LinkedListGame**: A `Button` to restart or continue the game.
- **linkedListPosition**: An object responsible for determining the position of the node to be deleted.
- **objectSpawner**: Manages the spawning and order of the linked list nodes.
- **HeadNode**: The head node of the linked list.
- **TailNode**: The tail node of the linked list.
- **PNode**: A helper node used during deletion.
- **QNode**: Another helper node used for validation during deletion.
- **CreateLL**: A `GameObject` representing the linked list creation interface.
- **NodeToBeDeleted**: Tracks the node currently being deleted.
- **stateTracker**: Tracks and restores the state of the linked list.
- **StartingNodeNum**: The number of nodes at the beginning of the operation.
- **counters**: Keeps track of the progress in step validation.
- **CurrentStep**: Tracks the current step in the deletion process.
- **TotalSteps**: The total number of steps required for the current operation.

## Public Methods:
1. **CountStartingNodeNum()**:
   Sets `StartingNodeNum` to the number of nodes in `objectSpawner`.

2. **GetNodeToBeDeleted()**:
   Retrieves the node to be deleted based on the position from `linkedListPosition`.

3. **GetFirstNode()**:
   Sets `NodeToBeDeleted` to the first node in the linked list.

4. **StartVerifyDeletingPosition()**:
   Initiates the deletion process by calling the appropriate deletion coroutine based on the node's position.

## Private Coroutines:
1. **DeleteStart()**:
   Handles deletion at the beginning of the linked list:
   - Validates connections and updates the linked list state.
   - Restores state if validation fails.
   - Provides feedback to the user (`TryAgain` or `YouWon`).

2. **DeleteMiddle()**:
   Manages deletion of a node in the middle of the linked list:
   - Validates connections of nodes around the deleted node.
   - Ensures the linked list structure is maintained correctly.
   - Tracks or restores the state as needed.

3. **DeleteEnd()**:
   Handles deletion at the end of the linked list:
   - Verifies connections of the tail node and its preceding node.
   - Ensures the last node is properly removed and the state is updated.

4. **Dequeue()**:
   Simulates a dequeue operation:
   - Validates the removal of the first node and adjusts the head node.
   - Tracks or restores the state as needed.

5. **VerifyDeletingPosition()**:
   Determines the appropriate deletion operation based on the position of the node and invokes the corresponding coroutine.

## Usage:
- The class facilitates interactive deletion operations in the linked list simulation.
- It ensures that every step is validated, and any errors are handled by restoring the previous state.
- User feedback is provided through UI elements (`TryAgain`, `YouWon`) to guide the player.
- The `stateTracker` component ensures that the linked list maintains its integrity throughout the game.
*/


public class LinkedListDelete : MonoBehaviour
{
    public TextMeshProUGUI TryAgain, YouWon;
    public Button VerifyStep, LinkedListGame;
    public DeletePosition linkedListPosition;
    public ObjectSpawner objectSpawner;
    public GameObject HeadNode, TailNode, PNode, QNode, CreateLL;
    private GameObject NodeToBeDeleted;
    public StateTracker stateTracker;
    private int StartingNodeNum;
    private int counters = 0, CurrentStep = 0, TotalSteps;



    public void CountStartingNodeNum()
    {
        StartingNodeNum = objectSpawner.parentCloneObjects.Count;
    }

    public void GetNodeToBeDeleted()
    {
        NodeToBeDeleted = objectSpawner.parentCloneObjects[linkedListPosition.GetPosition()];
    }

    public void GetFirstNode()
    {
        NodeToBeDeleted = objectSpawner.parentCloneObjects[0];
    }

    public IEnumerator DeleteStart()
    {
        TotalSteps = 3;
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 1 && CurrentStep < 1)
        {
            if (CurrentStep == 0)
            {
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();

                if (PNodeINFO.JointID == 0)
                {
                    Debug.Log("Step verified 10");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();
                    stateTracker.TrackQNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }


                    yield return new WaitForSeconds(3f);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
                else
                {
                    Debug.Log("P node was not connected correctly");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
        }
        else if (HeadNodeINFO.JointID == 1 && TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 1 && CurrentStep > 0)
        {
            if (CurrentStep == 1)
            {
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();

                if (PNodeINFO.JointID == 0)
                {
                    Debug.Log("Step verified 11");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();
                    stateTracker.TrackQNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    yield return new WaitForSeconds(3f);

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

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
            else if (CurrentStep == 2)
            {
                if (!PNode.activeSelf && NodeToBeDeleted == null)
                {
                    Debug.Log("Game won");
                    CurrentStep = 0;

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    YouWon.gameObject.SetActive(true);
                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);

                    YouWon.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                    VerifyStep.gameObject.SetActive(false);
                    objectSpawner.FixCloneOrder();
                }
                else
                {
                    Debug.Log("P node was not deleted");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }

        }
        else
        {
            Debug.Log("Head or Tail node Not attached correctly");

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();
            stateTracker.RestoreQNodeState();
            stateTracker.RestorePNodeState();

            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            TryAgain.gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);

            TryAgain.gameObject.SetActive(false);

            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }
        }
    }

    public IEnumerator DeleteMiddle()
    {
        int DeletingPosition = linkedListPosition.GetPosition();
        TotalSteps = 3 + DeletingPosition;
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();

        if (HeadNodeINFO.JointID == 0 && (TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 1 || TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count))
        {
            if (CurrentStep <= DeletingPosition)
            {
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
                JointINFO QNodeINFO = QNode.GetComponent<JointINFO>();

                if (PNodeINFO.JointID == CurrentStep && QNodeINFO.JointID == CurrentStep - 1)
                {
                    Debug.Log("Step verified 1");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();
                    stateTracker.TrackQNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    yield return new WaitForSeconds(3f);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
                else
                {
                    Debug.Log("P or Q node not attached correctly");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
            else if (CurrentStep == TotalSteps - 2)
            {
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
                JointINFO QNodeINFO = QNode.GetComponent<JointINFO>();

                if (PNodeINFO.JointID == DeletingPosition && QNodeINFO.JointID == DeletingPosition - 1)
                {
                    GameObject NodeToBeReconnected = objectSpawner.parentCloneObjects[DeletingPosition - 1];
                    JointINFO NodeToBeReconnectedINFO = NodeToBeReconnected.GetComponent<JointINFO>();

                    if (NodeToBeReconnectedINFO.JointID == DeletingPosition + 1)
                    {
                        Debug.Log("Step verified 2");
                        CurrentStep++;

                        stateTracker.TrackState();
                        stateTracker.TrackHeadNTailState();
                        stateTracker.TrackPNodeState();
                        stateTracker.TrackQNodeState();

                        VerifyStep.interactable = false;
                        VerifyStep.GetComponent<Image>().enabled = false;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(false);
                        }

                        yield return new WaitForSeconds(3f);

                        VerifyStep.interactable = true;
                        VerifyStep.GetComponent<Image>().enabled = true;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(true);
                        }
                    }
                    else
                    {
                        Debug.Log("Node was not reconnected correctly");

                        stateTracker.RestoreState();
                        stateTracker.RestoreHeadNTailState();
                        stateTracker.RestoreQNodeState();
                        stateTracker.RestorePNodeState();

                        VerifyStep.interactable = false;
                        VerifyStep.GetComponent<Image>().enabled = false;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(false);
                        }

                        TryAgain.gameObject.SetActive(true);

                        yield return new WaitForSeconds(3f);

                        TryAgain.gameObject.SetActive(false);

                        VerifyStep.interactable = true;
                        VerifyStep.GetComponent<Image>().enabled = true;
                        foreach (Transform child in VerifyStep.transform)
                        {
                            child.gameObject.SetActive(true);
                        }
                    }
                }
                else
                {
                    Debug.Log("P or Q node not attached correctly");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }

                }
            }
            else if (CurrentStep == TotalSteps - 1)
            {
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
                if (!PNode.activeSelf && NodeToBeDeleted == null && !QNode.activeSelf) // GLITCH
                {
                    Debug.Log("Game won!");
                    CurrentStep = 0;


                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    YouWon.gameObject.SetActive(true);
                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);

                    YouWon.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                    VerifyStep.gameObject.SetActive(false);
                    objectSpawner.FixCloneOrder();
                }
                else
                {
                    Debug.Log("Wrong Node deletion");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
        }
        else
        {
            Debug.Log("Head or Tail node not attached correctly");

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();
            stateTracker.RestoreQNodeState();
            stateTracker.RestorePNodeState();

            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            TryAgain.gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);

            TryAgain.gameObject.SetActive(false);

            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }

        }
    }

    public IEnumerator Dequeue()
    {
        for (int i = objectSpawner.parentCloneObjects.Count - 1; i >= 0; i--)
        {
            if (objectSpawner.parentCloneObjects[i] == null)
            {
                objectSpawner.parentCloneObjects.RemoveAt(i);
            }
        }

        NodeToBeDeleted = objectSpawner.parentCloneObjects[0];
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();
        JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == StartingNodeNum - 1)
        {
            if (CurrentStep == 0)
            {
                if (PNodeINFO.JointID == 0)
                {
                    Debug.Log("Step verified 20");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    yield return new WaitForSeconds(3f);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
                else // glitched and should be removed 
                {
                    Debug.Log("P node not attached correctly");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }

            else
            {
                Debug.Log("Head or Tail node not attached correctly");

                stateTracker.RestoreState();
                stateTracker.RestoreHeadNTailState();
                stateTracker.RestorePNodeState();

                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;

                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }

                TryAgain.gameObject.SetActive(true);

                yield return new WaitForSeconds(3f);

                TryAgain.gameObject.SetActive(false);

                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;

                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }
            }
        }
        else if (HeadNodeINFO.JointID == 1 && TailNodeINFO.JointID == StartingNodeNum - 1)
        {
            if (CurrentStep == 1)
            {
                if (PNodeINFO.JointID == 0)
                {
                    Debug.Log("Step verified 21");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    yield return new WaitForSeconds(3f);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
                else
                {
                    Debug.Log("P or Q or tail node not attached correctly");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
            else if (CurrentStep == 2)
            {
                if (!PNode.activeSelf)
                {
                    Debug.Log("Game won");
                    CurrentStep = 0;

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    YouWon.gameObject.SetActive(true);
                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);

                    YouWon.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }

                    VerifyStep.gameObject.SetActive(false);

                    objectSpawner.FixCloneOrder();
                }
                else
                {
                    Debug.Log("PNode Or FirstNode not deleted");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;

                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
        }
        else
        {
            Debug.Log("Head or tail node not connected properly");

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();
            stateTracker.RestorePNodeState();

            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;

            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            TryAgain.gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);

            TryAgain.gameObject.SetActive(false);

            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;

            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }
        }
    }


    private IEnumerator DeleteEnd()
    {
        int DeletingPosition = linkedListPosition.GetPosition();
        TotalSteps = 2 + DeletingPosition;
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();
        JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
        JointINFO QNodeINFO = QNode.GetComponent<JointINFO>();

        Debug.Log("current step: " + CurrentStep);
        Debug.Log("total steps: " + TotalSteps);

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == DeletingPosition)
        {
            if (CurrentStep <= DeletingPosition)
            {

                if (PNodeINFO.JointID == CurrentStep && QNodeINFO.JointID == CurrentStep - 1)
                {
                    Debug.Log("Step verified 20");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();
                    stateTracker.TrackQNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    yield return new WaitForSeconds(3f);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
                else
                {
                    Debug.Log("P or Q node not attached correctly");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }

        }
        else if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == DeletingPosition - 1)
        {

            if (CurrentStep == TotalSteps - 1)
            {

                if (PNodeINFO.JointID == DeletingPosition && QNodeINFO.JointID == DeletingPosition - 1)
                {
                    Debug.Log("Step verified 21");
                    CurrentStep++;

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();
                    stateTracker.TrackQNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    yield return new WaitForSeconds(3f);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
                else
                {
                    Debug.Log("P or Q or tail node not attached correctly ");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
            else if (CurrentStep == TotalSteps)
            {
                Debug.Log("Correct");

                if (!PNode.activeSelf && !QNode.activeSelf && objectSpawner.parentCloneObjects.Count == DeletingPosition)
                {
                    Debug.Log("Game won");
                    CurrentStep = 0;

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    YouWon.gameObject.SetActive(true);
                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);

                    YouWon.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                    VerifyStep.gameObject.SetActive(false);
                    objectSpawner.FixCloneOrder();
                }
                else
                {
                    Debug.Log("P or Q node not deleted");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();
                    stateTracker.RestoreQNodeState();
                    stateTracker.RestorePNodeState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);

                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }
            }
        }
        else
        {
            Debug.Log("Head or tail node not connected properly");

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();
            stateTracker.RestoreQNodeState();
            stateTracker.RestorePNodeState();

            VerifyStep.interactable = false;
            VerifyStep.GetComponent<Image>().enabled = false;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(false);
            }

            TryAgain.gameObject.SetActive(true);

            yield return new WaitForSeconds(3f);

            TryAgain.gameObject.SetActive(false);

            VerifyStep.interactable = true;
            VerifyStep.GetComponent<Image>().enabled = true;
            foreach (Transform child in VerifyStep.transform)
            {
                child.gameObject.SetActive(true);
            }
        }

    }

    private IEnumerator VerifyDeletingPosition()
    {

        int DeletingPosition = -1;
        if (linkedListPosition != null)
        {
            DeletingPosition  = linkedListPosition.GetPosition();
        }

        if(DeletingPosition == 0)
        {
            Debug.Log("Start delete");
            yield return StartCoroutine(DeleteStart());
        }
        else if(DeletingPosition < StartingNodeNum - 1 && linkedListPosition != null)
        {
            Debug.Log("Middle delete");
            yield return StartCoroutine(DeleteMiddle());
        }
        else if(linkedListPosition != null)
        {
            Debug.Log("End delete");
            yield return StartCoroutine(DeleteEnd());
        }
        else
        {
            Debug.Log("Dequeue starting");
            yield return StartCoroutine(Dequeue());
        }

    }
    public void StartVerifyDeletingPosition()
    {
        Debug.Log("Starting Verification...");
        StartCoroutine(VerifyDeletingPosition());
    }
}
