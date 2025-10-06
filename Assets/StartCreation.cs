using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/*
 * Documentation for StartCreation Script:
 *
 * This script is part of a Unity project that manages the creation and verification of nodes for a linked list or stack structure.
 * The script handles the spawning of nodes, verifying the creation steps, and managing the state of the nodes during the game.
 * It also includes functions for tracking the state of nodes, restoring previous states, and managing user feedback (e.g., "Try Again" or "You Won").
 * 
 * Components:
 * - `ObjectSpawner`: Manages the spawning of objects and keeps track of their references.
 * - `LinkedListSize`: Keeps track of the desired size of the linked list or stack.
 * - `TextMeshProUGUI TryAgain, YouWon`: UI elements to display messages to the player.
 * - `Button SpawnButton, LinkedListGame, VerifyStepButton`: UI buttons for interacting with the game.
 * - `GameObject HeadNode, TailNode`: The head and tail nodes of the linked list or stack.
 * - `JointINFO jointINFO`: A custom component that stores information about the joints connecting the nodes.
 * - `StateTracker stateTracker`: A component responsible for tracking and restoring the state of the game objects.
 *
 * Core Functions:
 * 
 * 1. `DeleteAllClones`: 
 *    - This function deletes all spawned clones (nodes) from the scene.
 *    - It clears the references to these clones from the `ObjectSpawner` and updates the linked list size.
 *    - It also prints a debug message indicating that all clones have been deleted.
 *
 * 2. `VerifyStepForLinkedListCreation`: 
 *    - This coroutine verifies if the nodes in the linked list are correctly connected and follow the correct order.
 *    - It checks if the `HeadNode` and `TailNode` are correctly linked with the other nodes.
 *    - If the nodes are correctly linked, the game state is tracked, and the game checks if the desired size has been reached.
 *    - If the step is not verified, the state is restored, and the player is prompted to try again.
 *    - If the player wins (i.e., the list is correctly created), a "You Won" message is displayed.
 *
 * 3. `StartVerifyStepForLinkedListCreation`: 
 *    - This function starts the `VerifyStepForLinkedListCreation` coroutine when called.
 * 
 * 4. `VerifyStepForStacksCreation`: 
 *    - Similar to the linked list verification, this coroutine verifies the creation of a stack.
 *    - It ensures that the nodes are stacked in the correct order, with the `TailNode` being the first node.
 *    - If the step is verified, the game state is tracked, and the player is notified if they have completed the stack creation.
 *    - If the verification fails, the state is restored, and the player is asked to try again.
 * 
 * 5. `StartVerifyStepForStacksCreation`: 
 *    - This function starts the `VerifyStepForStacksCreation` coroutine when called.
 *
 * State Management:
 * - The script uses the `StateTracker` component to track and restore the state of the game objects.
 * - The `TrackState` function is called to save the current state of the nodes (either linked list or stack).
 * - The `RestoreState` function is called to revert the nodes to their previous state if the verification fails.
 * - Additionally, the script tracks the state of the `HeadNode` and `TailNode` using the `TrackHeadNTailState` and `RestoreHeadNTailState` functions, respectively.
 * 
 * UI Management:
 * - The script manages the visibility of UI elements (`TryAgain`, `YouWon`, and `SpawnButton`) based on the game state.
 * - When the player fails to correctly create the linked list or stack, the "Try Again" message is displayed, and the "Spawn" button is hidden.
 * - Once the player succeeds, the "You Won" message is displayed, and the game proceeds to the next step.
 *
 * Debugging:
 * - The script includes several debug messages to help trace the flow of the game and identify any issues with node connections or joint IDs.
 * - These messages are printed to the console to provide feedback on the current state of the game and the verification process.
 *
 * Notes:
 * - The script is designed to work with a linked list or stack structure, depending on the desired game mode.
 * - It is important that the `ObjectSpawner` and `StateTracker` components are properly configured and referenced in the Unity Inspector for the script to function correctly.
 * - The `JointINFO` component is used to store and manage the joint IDs that connect the nodes. This is crucial for verifying the correct order of the nodes.
 * - The game flow is designed to ensure that the player can retry creating the linked list or stack until the correct configuration is achieved.
 */


public class StartCreation : MonoBehaviour
{
   
    public ObjectSpawner objectSpawner;
    public LinkedListSize linkedListSize;
    public TextMeshProUGUI TryAgain , YouWon; 
    public Button SpawnButton , LinkedListGame , VerifyStepButton; 
    public GameObject HeadNode, TailNode , verifyStepObject , insertObject;
    private JointINFO jointINFO;
    public StateTracker stateTracker;

    public void DeleteAllClones()
    {

        
        if (objectSpawner != null)
        {
            
            foreach (GameObject clone in objectSpawner.parentCloneObjects)
            {
                Destroy(clone);
            }

            
            objectSpawner.parentCloneObjects.Clear();
            objectSpawner.parentCloneIDs.Clear();
            linkedListSize.UpdateCurrentSize();

            Debug.Log("All clones have been deleted.");
        }
    }

    private IEnumerator VerifyStepForLinkedListCreation()
    {
        int counter = objectSpawner.parentCloneObjects.Count;
        int desiredSize = linkedListSize.GetSize();
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();
        Debug.Log("Head node joint ID:" + HeadNodeINFO.JointID);
        

        if (HeadNodeINFO.JointID == 0 && TailNodeINFO.JointID == objectSpawner.parentCloneObjects.Count - 1)
        {

            if (counter > desiredSize)
            {
                Debug.Log("STOP");
                Debug.Log($"Counter: {counter}");
                Debug.Log($"Desired size: {desiredSize}");
            }
            else
            {
                if (counter > 1) 
                {
                    GameObject node1 = objectSpawner.parentCloneObjects[counter - 2];
                    GameObject node2 = objectSpawner.parentCloneObjects[counter - 1];

                    jointINFO = node1.GetComponent<JointINFO>();

                    if (node2.name.Length > 0) 
                    {
                        char lastChar = node2.name[node2.name.Length - 1];  
                        int node2_ID = int.Parse(lastChar.ToString());  

                        if (jointINFO != null)
                        {
                            int jointID = jointINFO.JointID;
                            Debug.Log($"JointID: {jointID}");
                            Debug.Log($"Node2 ID: {node2_ID}");

                            if (jointID == node2_ID)
                            {
                                Debug.Log("Step verified");


                                stateTracker.TrackState();
                                stateTracker.TrackHeadNTailState();

                                if (counter == desiredSize)
                                {
                                    Debug.Log("Game finished");



                                    YouWon.gameObject.SetActive(true);
                                    Debug.Log("You Won text active");
                                    LinkedListGame.onClick.Invoke();

                                    yield return new WaitForSeconds(4f);

                                    YouWon.gameObject.SetActive(false);

                                    insertObject.gameObject.SetActive(true);
                                    verifyStepObject.gameObject.SetActive(false);

                                }
                            }
                            else
                            {
                          
                                Debug.Log("Try again 1");

                                TryAgain.gameObject.SetActive(true);
                                SpawnButton.gameObject.SetActive(false);

                                yield return new WaitForSeconds(3f);

                                TryAgain.gameObject.SetActive(false);

                                SpawnButton.gameObject.SetActive(true);

                                Debug.Log("Calling RestoreState");

                                stateTracker.RestoreState();
                                stateTracker.RestoreHeadNTailState();
                                
                                Debug.Log("RestoreState called successfully");


                            }
                        }
                        else
                        {
                            
                            Debug.Log("Try again 2");

                            TryAgain.gameObject.SetActive(true);
                            SpawnButton.gameObject.SetActive(false);

                            yield return new WaitForSeconds(3f);

                           
                            TryAgain.gameObject.SetActive(false);


                            SpawnButton.gameObject.SetActive(true);

                            Debug.Log("Calling RestoreState");

                            stateTracker.RestoreState();
                            stateTracker.RestoreHeadNTailState();

                            Debug.Log("RestoreState called successfully");




                        }
                    }
                    else
                    {
                        
                        Debug.Log("Node2 name is empty.");

                        TryAgain.gameObject.SetActive(true);
                        SpawnButton.gameObject.SetActive(false);

                        yield return new WaitForSeconds(3f);

                        TryAgain.gameObject.SetActive(false);

                        SpawnButton.gameObject.SetActive(true);

                        Debug.Log("Calling RestoreState");

                        stateTracker.RestoreState();
                        stateTracker.RestoreHeadNTailState();

                        Debug.Log("RestoreState called successfully");



                    }
                }
                else if (counter == 1)
                {
                    Debug.Log("Step verified");

                    stateTracker.TrackState();
                    stateTracker.TrackHeadNTailState();
                    
                }
            }
        }
        else
        {
            
            Debug.Log("Try again 3");

            

            TryAgain.gameObject.SetActive(true);
            SpawnButton.gameObject.SetActive(false);

            yield return new WaitForSeconds(3f);

            TryAgain.gameObject.SetActive(false);

            SpawnButton.gameObject.SetActive(true);

            Debug.Log("Calling RestoreState");

            stateTracker.RestoreState();
            stateTracker.RestoreHeadNTailState();

            if(objectSpawner.parentCloneObjects.Count == 0)
            {
                FixedJoint tailNodeJoint = TailNode.GetComponent<FixedJoint>();
                if (tailNodeJoint != null)
                {
                    Destroy(tailNodeJoint);
                    TailNodeINFO.JointCreated = false;
                    Debug.Log("FixedJoint on TailNode destroyed.");
                }

                FixedJoint HeadNodeJoint = HeadNode.GetComponent<FixedJoint>();
                if (HeadNodeJoint != null)
                {

                    Destroy(HeadNodeJoint);
                    HeadNodeINFO.JointCreated = false;
                    Debug.Log("FixedJoint on HeadNode destroyed.");
                }
            }
            else
            {
                FixedJoint tailNodeJoint = TailNode.GetComponent<FixedJoint>();
                Destroy(tailNodeJoint);
                TailNodeINFO.JointCreated = false;
                Debug.Log("FixedJoint on TailNode destroyed.");

                FixedJoint HeadNodeJoint = HeadNode.GetComponent<FixedJoint>();
                Destroy(HeadNodeJoint);
                HeadNodeINFO.JointCreated = false;
                Debug.Log("FixedJoint on HeadNode destroyed.");
                
            }
                

            Debug.Log("RestoreState called successfully");




        }
    }

    
    public void StartVerifyStepForLinkedListCreation()
    {
        StartCoroutine(VerifyStepForLinkedListCreation());
    }

    private IEnumerator VerifyStepForStacksCreation()
    {
        int counter = objectSpawner.parentCloneObjects.Count;
        int desiredSize = linkedListSize.GetSize();
        JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();
        
        if (TailNodeINFO.JointID == 0)
        {

            if (counter > desiredSize)
            {
                Debug.Log("STOP");
                Debug.Log($"Counter: {counter}");
                Debug.Log($"Desired size: {desiredSize}");
            }
            else
            {
                if (counter > 1)
                {
                    GameObject node1 = objectSpawner.parentCloneObjects[counter - 2];
                    GameObject node2 = objectSpawner.parentCloneObjects[counter - 1];

                    jointINFO = node1.GetComponent<JointINFO>();

                    if (node2.name.Length > 0)
                    {
                        char lastChar = node2.name[node2.name.Length - 1];
                        int node2_ID = int.Parse(lastChar.ToString());

                        if (jointINFO != null)
                        {
                            int jointID = jointINFO.JointID;
                            Debug.Log($"JointID: {jointID}");
                            Debug.Log($"Node2 ID: {node2_ID}");

                            if (jointID == node2_ID)
                            {
                                Debug.Log("Step verified");


                                stateTracker.TrackState();
                                stateTracker.TrackHeadNTailState();

                                if (counter == desiredSize)
                                {
                                    Debug.Log("Game finished");



                                    YouWon.gameObject.SetActive(true);
                                    LinkedListGame.onClick.Invoke();

                                    yield return new WaitForSeconds(3f);

                                    YouWon.gameObject.SetActive(false);

                                }

                            }
                            else
                            {

                                Debug.Log("Try again 1");

                                TryAgain.gameObject.SetActive(true);
                                SpawnButton.gameObject.SetActive(false);

                                yield return new WaitForSeconds(3f);

                                TryAgain.gameObject.SetActive(false);

                                SpawnButton.gameObject.SetActive(true);

                                Debug.Log("Calling RestoreState");

                                stateTracker.RestoreState();
                                stateTracker.RestoreTopNodeState();

                                Debug.Log("RestoreState called successfully");


                            }
                        }
                        else
                        {

                            Debug.Log("Try again 2");

                            TryAgain.gameObject.SetActive(true);
                            SpawnButton.gameObject.SetActive(false);

                            yield return new WaitForSeconds(3f);


                            TryAgain.gameObject.SetActive(false);


                            SpawnButton.gameObject.SetActive(true);

                            Debug.Log("Calling RestoreState");

                            stateTracker.RestoreState();
                            stateTracker.RestoreTopNodeState();

                            Debug.Log("RestoreState called successfully");




                        }
                    }
                    else
                    {

                        Debug.Log("Node2 name is empty.");

                        TryAgain.gameObject.SetActive(true);
                        SpawnButton.gameObject.SetActive(false);

                        yield return new WaitForSeconds(3f);

                        TryAgain.gameObject.SetActive(false);

                        SpawnButton.gameObject.SetActive(true);

                        Debug.Log("Calling RestoreState");

                        stateTracker.RestoreState();
                        stateTracker.RestoreTopNodeState();

                        Debug.Log("RestoreState called successfully");



                    }
                }
                else if (counter == 1)
                {
                    Debug.Log("Step verified");

                    stateTracker.TrackState();
                    stateTracker.TrackTopNodeState();

                }
            }
        }
        else
        {

            Debug.Log("Try again 3");



            TryAgain.gameObject.SetActive(true);
            SpawnButton.gameObject.SetActive(false);

            yield return new WaitForSeconds(3f);

            TryAgain.gameObject.SetActive(false);

            SpawnButton.gameObject.SetActive(true);

            Debug.Log("Calling RestoreState");

            stateTracker.RestoreState();
            stateTracker.RestoreTopNodeState();

            if (objectSpawner.parentCloneObjects.Count == 0)
            {
                FixedJoint tailNodeJoint = TailNode.GetComponent<FixedJoint>();
                if (tailNodeJoint != null)
                {
                    Destroy(tailNodeJoint);
                    TailNodeINFO.JointCreated = false;
                    Debug.Log("FixedJoint on TailNode destroyed.");
                }

               
            }
            else
            {
                FixedJoint tailNodeJoint = TailNode.GetComponent<FixedJoint>();
                Destroy(tailNodeJoint);
                TailNodeINFO.JointCreated = false;
                Debug.Log("FixedJoint on TailNode destroyed.");

                

            }


            Debug.Log("RestoreState called successfully");




        }
    }

    public void StartVerifyStepForStacksCreation()
    {

        StartCoroutine(VerifyStepForStacksCreation());

    }

}
