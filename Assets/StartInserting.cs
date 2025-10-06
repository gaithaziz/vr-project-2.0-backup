using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
The `StartInserting` class manages the insertion logic in a linked list simulation within a Unity game. It facilitates different insertion operations (start, middle, end, and enqueue) and validates the correctness of each operation step-by-step.

## Public Variables:
- **TryAgain**: A `TextMeshProUGUI` element for displaying a retry message when the step fails.
- **YouWon**: A `TextMeshProUGUI` element for displaying a success message when the game is won.
- **VerifyStep**: A `Button` for verifying each insertion step.
- **LinkedListGame**: A `Button` to restart or continue the game.
- **linkedListPosition**: An object for determining the position of the node to be inserted.
- **objectSpawner**: An object responsible for spawning and managing the linked list nodes.
- **HeadNode**: The head node of the linked list.
- **TailNode**: The tail node of the linked list.
- **PNode**: A reference node used during insertions.
- **CreateLL**: A GameObject that represents the interface for creating a new linked list.
- **objectSpawnerButton**: A button to trigger the spawning of new nodes.
- **VerifyStepObject**: A GameObject that holds the `VerifyStep` logic.
- **stateTracker**: A script for tracking and restoring the state of the linked list.
- **StartingNodeNum**: Tracks the number of nodes at the start of the operation.
- **counters**: A counter for managing step validation.
- **CurrentStep**: Tracks the current insertion step.

## Methods:
1. **CountNodeNum()**:
   Updates `StartingNodeNum` to the count of objects in `objectSpawner`.

2. **Insertstart()**:
   Handles insertion at the start of the linked list:
   - Validates the connection of new nodes to the head and tail.
   - Tracks or restores the state based on validation results.
   - Displays appropriate messages (`TryAgain` or `YouWon`) and manages UI interaction.

3. **InsertMiddle()**:
   Manages insertion at a specific position in the linked list:
   - Validates the position and connections.
   - Tracks or restores state.
   - Steps through the validation process incrementally.

4. **InsertEnd()**:
   Handles insertion at the end of the linked list:
   - Ensures correct connections between the new node and the tail.
   - Manages UI elements and tracks or restores states.

5. **Enqueue()**:
   Simulates enqueueing in a linked list:
   - Similar to `InsertEnd` but tailored for queue semantics.
   - Tracks the addition of nodes to the queue.

6. **VerifyInsertedPosition()**:
   Determines the type of insertion (start, middle, end, or enqueue) based on the position and invokes the appropriate coroutine.

7. **StartVerifyInsertedPosition()**:
   Public method to start the verification of node insertion.

## Usage:
- The class ensures that each insertion step is performed correctly in the game.
- It leverages `StateTracker` to revert to the previous state if a step fails.
- UI feedback is provided at each step, helping players understand their progress.
*/


public class StartInserting : MonoBehaviour
{
    public TextMeshProUGUI TryAgain, YouWon;
    public Button VerifyStep, LinkedListGame;
    public LinkedListPosition linkedListPosition;
    public ObjectSpawner objectSpawner;
    public GameObject HeadNode, TailNode, PNode, CreateLL , objectSpawnerButton , VerifyStepObject;
    public StateTracker stateTracker;
    private int StartingNodeNum;
    private int counters = 0, CurrentStep = 0;

    public void CountNodeNum()
    {
        StartingNodeNum = objectSpawner.parentCloneObjects.Count;
    }

    

    private IEnumerator Insertstart()
    {
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();
        Debug.Log("CurrentStep: " + CurrentStep);
        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == StartingNodeNum - 1 && CurrentStep != 2)
        {
            if (CurrentStep == 0)
            {
                Debug.Log("YOOO");

                if (StartingNodeNum + 1 == objectSpawner.parentCloneObjects.Count)
                {
                    Debug.Log("Step verified 10");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState(); 
                    
                    CurrentStep++;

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
                    Debug.Log("Didn’t spawn node or New node is not connected");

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

                    objectSpawnerButton.SetActive(true);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }

               
            }
            else if (CurrentStep == 1)
            {
                
                GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                JointINFO SpawnedNodeINFO = SpawnedNode.GetComponent<JointINFO>();

                if (SpawnedNodeINFO.JointID == 0)
                {
                    Debug.Log("Step verified 11");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("Didn’t spawn node or New node is not connected");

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

                    TryAgain.gameObject.SetActive(false);
                }

                
            }

            
        }
        else if(HeadNodeINFO.JointID == StartingNodeNum && TailNodeINFO.JointID == StartingNodeNum - 1)
        {


            if (CurrentStep == 2)
            {
                
                    
                    Debug.Log("Game won");

                    GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                    Transform ChildTransform = SpawnedNode.transform.Find("New");

                    if (ChildTransform != null)
                    {
                        GameObject Child = ChildTransform.gameObject;
                        Destroy(Child);
                    }


                    YouWon.gameObject.SetActive(true);

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }



                    CreateLL.SetActive(true);
                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);


                    TryAgain.gameObject.SetActive(false);
                    YouWon.gameObject.SetActive(false);

                    counters = 0;
                    CurrentStep = 0;

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }

                    VerifyStep.gameObject.SetActive(false);

                CreateLL.gameObject.SetActive(true);
                VerifyStepObject.gameObject.SetActive(false);

            }
        }
        else
        {
            Debug.Log("Head and Tail nodes are not attached");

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

    private IEnumerator InsertMiddle()
    {
        int InsertingPosition = linkedListPosition.GetPosition();
        int TotalSteps = 4 + InsertingPosition;
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == StartingNodeNum - 1)
        {
            if (CurrentStep == 0)
            {
                if (StartingNodeNum + 1 == objectSpawner.parentCloneObjects.Count)
                {
                    Debug.Log("Step verified 1");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("Didn’t spawn object");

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

                    objectSpawnerButton.SetActive(true);

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }

                
            }
            else if (CurrentStep > 0 && CurrentStep <= InsertingPosition)
            {
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();
                if (PNodeINFO.JointID == counters)
                {
                    Debug.Log("Step verified 2");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;
                    counters++;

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
                    Debug.Log("PROBLEM");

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
            else if (TotalSteps - 3 == CurrentStep)
            {
                
                GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                JointINFO SpawnedNodeINFO = SpawnedNode.GetComponent<JointINFO>();
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();

                if (SpawnedNodeINFO.JointID == InsertingPosition && PNodeINFO.JointID == InsertingPosition - 1)
                {
                    Debug.Log("Step verified 3");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("Wrong connected node");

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
            else if (TotalSteps - 2 == CurrentStep)
            {
                GameObject NodeBeforeNew = objectSpawner.parentCloneObjects[InsertingPosition - 1];
                JointINFO NodeBeforeNewINFO = NodeBeforeNew.GetComponent<JointINFO>();
                JointINFO PNodeINFO = PNode.GetComponent<JointINFO>();

                if (NodeBeforeNewINFO.JointID == StartingNodeNum && PNodeINFO.JointID == counters - 1)
                {
                    Debug.Log("Step verified 4");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("The node that the PNode points to is wrongly connected");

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
            else if (TotalSteps - 1 == CurrentStep)
            {
                if (!PNode.activeSelf)
                {
                    CurrentStep++;
                    Debug.Log("Game won");
                    GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                    Transform ChildTransform = SpawnedNode.transform.Find("New");

                    if (ChildTransform != null)
                    {
                        GameObject Child = ChildTransform.gameObject;
                        Destroy(Child);
                    }
                  


                    objectSpawner.gameObject.SetActive(true);
                    objectSpawner.FixCloneOrder();
                    objectSpawner.gameObject.SetActive(false);

                    YouWon.gameObject.SetActive(true);

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }



                    CreateLL.SetActive(true);
                    LinkedListGame.onClick.Invoke();

                    yield return new WaitForSeconds(3f);

                    
                    YouWon.gameObject.SetActive(false);

                    counters = 0;
                    CurrentStep = 0;

                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }

                    VerifyStep.gameObject.SetActive(false);

                    CreateLL.gameObject.SetActive(true);
                    VerifyStepObject.gameObject.SetActive(false);
                }
                else
                {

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
            Debug.Log("Head and Tail nodes are not attached");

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

    private IEnumerator InsertEnd()
    {
        int InsertingPosition = StartingNodeNum;
        int TotalSteps = 5 + InsertingPosition;
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();

        

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 2 && CurrentStep <= StartingNodeNum + 1)
        {
            if (CurrentStep == 0)
            {
                if (StartingNodeNum + 1 == objectSpawner.parentCloneObjects.Count)
                {
                    Debug.Log("Step verified 21");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("Didn’t spawn object");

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


                    objectSpawnerButton.SetActive(true);

                    TryAgain.gameObject.SetActive(false);
                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }

                
            }
            else if (CurrentStep > 0 && CurrentStep <= InsertingPosition) 
            {

                JointINFO PNodeINFO = PNode.gameObject.GetComponent<JointINFO>();

                if (PNodeINFO.JointID == CurrentStep - 1) 
                {
                    Debug.Log("Step verified 22");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("PNode not attached correctly");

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

                    objectSpawnerButton.SetActive(true);

                    TryAgain.gameObject.SetActive(false);
                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }

            }
            else if(CurrentStep == StartingNodeNum + 1)
            {

                GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                GameObject LastNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 2];
                JointINFO SpawnedNodeINFO = SpawnedNode.gameObject.GetComponent<JointINFO>();
                JointINFO LastNodeINFO = LastNode.gameObject.GetComponent<JointINFO>();
                JointINFO PNodeINFO = PNode.gameObject.GetComponent<JointINFO>();

                if (SpawnedNodeINFO.JointCreated == false && LastNodeINFO.JointID == StartingNodeNum && PNodeINFO.JointID == StartingNodeNum - 1 )
                {
                    Debug.Log("Step verified 23");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    stateTracker.TrackPNodeState();

                    CurrentStep++;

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
                    Debug.Log("Tail node or Pnode issue");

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

        else if(HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 1 && (CurrentStep == StartingNodeNum + 2 || CurrentStep == StartingNodeNum + 3)) // Bug
        {
            JointINFO PNodeINFO = PNode.gameObject.GetComponent<JointINFO>();

            if (PNode.activeSelf && CurrentStep == StartingNodeNum + 2 && PNodeINFO.JointID == StartingNodeNum - 1)
            {
                Debug.Log("Step verified 24");

                stateTracker.TrackState();
                stateTracker.TrackHeadNTailState();
                stateTracker.TrackPNodeState();

                CurrentStep++;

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
            else if (!PNode.activeSelf && CurrentStep == StartingNodeNum + 3)
            {
                CurrentStep++;
                Debug.Log("Game won");

                GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                Transform ChildTransform = SpawnedNode.transform.Find("New");

                if (ChildTransform != null)
                {
                    GameObject Child = ChildTransform.gameObject;
                    Destroy(Child);
                }

                objectSpawner.gameObject.SetActive(true);
                objectSpawner.FixCloneOrder();
                objectSpawner.gameObject.SetActive(false);

                YouWon.gameObject.SetActive(true);

                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }



                CreateLL.SetActive(true);
                LinkedListGame.onClick.Invoke();

                yield return new WaitForSeconds(3f);

                TryAgain.gameObject.SetActive(false);
                YouWon.gameObject.SetActive(false);

                counters = 0;
                CurrentStep = 0;

                VerifyStep.interactable = true;
                VerifyStep.GetComponent<Image>().enabled = true;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(true);
                }

                VerifyStep.gameObject.SetActive(false);

                CreateLL.gameObject.SetActive(true);
                VerifyStepObject.gameObject.SetActive(false);
            }
            else
            {
                Debug.Log("PNode not attached correctly or not deleted");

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

                objectSpawnerButton.SetActive(true);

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
            Debug.Log("Head and Tail nodes are not attached or object didnt spawn");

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

    private IEnumerator Enqueue()
    {
        int InsertingPosition = StartingNodeNum;
        int TotalSteps = 5 + InsertingPosition;
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();

        

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 2 && CurrentStep <= StartingNodeNum + 1)
        {
            if (CurrentStep == 0)
            {
                if (StartingNodeNum + 1 == objectSpawner.parentCloneObjects.Count)
                {
                    Debug.Log("Step verified 21");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();

                    CurrentStep++;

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
                    Debug.Log("Didn’t spawn object");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();

                    VerifyStep.interactable = false;
                    VerifyStep.GetComponent<Image>().enabled = false;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(false);
                    }

                    TryAgain.gameObject.SetActive(true);



                    yield return new WaitForSeconds(3f);

                    TryAgain.gameObject.SetActive(false);


                    objectSpawnerButton.SetActive(true);

                    TryAgain.gameObject.SetActive(false);
                    VerifyStep.interactable = true;
                    VerifyStep.GetComponent<Image>().enabled = true;
                    foreach (Transform child in VerifyStep.transform)
                    {
                        child.gameObject.SetActive(true);
                    }
                }

                
            }
            else if(CurrentStep == 1)
            {

                GameObject SpawnedNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
                JointINFO SpawnedNodeINFO = SpawnedNode.gameObject.GetComponent<JointINFO>();
                GameObject LastNode = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 2];
                JointINFO LastNodeINFO = LastNode.gameObject.GetComponent<JointINFO>();

                if (SpawnedNodeINFO.JointCreated == false && LastNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 1)
                {
                    Debug.Log("Step verified 23");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();


                    CurrentStep++;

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
                    Debug.Log("Didn’t spawn object");

                    stateTracker.RestoreState();
                    stateTracker.RestoreHeadNTailState();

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

        else if(HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == StartingNodeNum && CurrentStep == 2)
        {
            
            
                DeleteSelf VerifyStepObjectDELETE = VerifyStepObject.gameObject.GetComponent<DeleteSelf>();
                VerifyStepObjectDELETE.DeleteChild();
                CurrentStep++;
                Debug.Log("Game won");

                objectSpawner.gameObject.SetActive(true);
                objectSpawner.FixCloneOrder();
                objectSpawner.gameObject.SetActive(false);

                YouWon.gameObject.SetActive(true);

                VerifyStep.interactable = false;
                VerifyStep.GetComponent<Image>().enabled = false;
                foreach (Transform child in VerifyStep.transform)
                {
                    child.gameObject.SetActive(false);
                }



                CreateLL.SetActive(true);
                foreach (Transform child in CreateLL.transform)
                {
                    child.gameObject.SetActive(false);
                }

                LinkedListGame.onClick.Invoke();

                yield return new WaitForSeconds(3f);

                TryAgain.gameObject.SetActive(false);
                YouWon.gameObject.SetActive(false);

                counters = 0;
                CurrentStep = 0;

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
            Debug.Log("Head and Tail nodes are not attached");

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();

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



    private IEnumerator VerifyInsertedPosition()
    {
        int InsertingPosition = -1;
        if (linkedListPosition != null)
        {
            InsertingPosition = linkedListPosition.GetPosition();
        }

        if (InsertingPosition > 0 && InsertingPosition < StartingNodeNum)
        {
            yield return StartCoroutine(InsertMiddle());
        }

        else if (InsertingPosition == 0)
        {
            yield return StartCoroutine(Insertstart());
        }
        else if(linkedListPosition != null)
        {
            yield return StartCoroutine(InsertEnd());
        }
        else
        {
            yield return StartCoroutine(Enqueue());
        }



    }


    public void StartVerifyInsertedPosition()
    {
        Debug.Log("Starting Verification...");
        StartCoroutine(VerifyInsertedPosition());
    }
}
