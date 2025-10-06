using System.Collections.Generic;
using UnityEngine;
using TMPro;

/// <summary>
/// This script handles spawning, deleting, and managing parent clones in the scene. 
/// It also provides functionality to reorder clones based on specific criteria, 
/// like their position in space.
/// </summary>
public class ObjectSpawner : MonoBehaviour
{
    /// <summary>
    /// Prefab for the parent objects to be spawned.
    /// </summary>
    public GameObject parentPrefab;

    /// <summary>
    /// References to special nodes in the system: HeadNode, TailNode, and NewNode.
    /// </summary>
    public GameObject HeadNode, TailNode, NewNode;

    /// <summary>
    /// Flag to determine if TailNode should be used in certain operations.
    /// </summary>
    public bool useTailNode = true;

    /// <summary>
    /// List of all spawned parent clones.
    /// </summary>
    public List<GameObject> parentCloneObjects = new List<GameObject>();

    /// <summary>
    /// List of IDs corresponding to the spawned parent clones.
    /// </summary>
    public List<int> parentCloneIDs = new List<int>();

    /// <summary>
    /// Counter for assigning unique IDs to clones.
    /// </summary>
    private int cloneCounter = 0;

    /// <summary>
    /// Deletes all spawned clones, clears their references, and resets the system.
    /// Also removes FixedJoints from HeadNode and TailNode if applicable.
    /// </summary>
    public void DeleteAllClones()
    {
        foreach (GameObject clone in parentCloneObjects)
        {
            if (clone != null)
            {
                Destroy(clone);
            }
        }

        parentCloneObjects.Clear();
        parentCloneIDs.Clear();
        cloneCounter = 0;

        // Remove the FixedJoint from HeadNode, if it exists.
        FixedJoint HeadNodeJoint = HeadNode.GetComponent<FixedJoint>();
        Destroy(HeadNodeJoint);

        // Optionally remove the FixedJoint from TailNode, if it's being used.
        if (useTailNode && TailNode != null)
        {
            FixedJoint TailNodeJoint = TailNode.GetComponent<FixedJoint>();
            Destroy(TailNodeJoint);
        }

        Debug.Log("All clones have been deleted.");
    }

    /// <summary>
    /// Spawns a new parent clone at the spawner's position and assigns it a unique ID.
    /// Also sets a random value to a TextMeshProUGUI component in the clone, if available.
    /// </summary>
    public void SpawnParent()
    {
        // Create a new parent clone at the spawner's position.
        GameObject newParent = Instantiate(parentPrefab, transform.position, parentPrefab.transform.rotation);

        // Assign a unique ID to the clone and add it to the tracking lists.
        int cloneID = parentCloneObjects.Count;
        parentCloneIDs.Add(cloneID);
        parentCloneObjects.Add(newParent);

        // Rename the clone for clarity.
        newParent.name = "ParentClone_" + cloneID;

        // Add a CloneID component to store the clone's ID.
        CloneID cloneIDComponent = newParent.AddComponent<CloneID>();
        cloneIDComponent.id = cloneID;

        // Assign a random value to the TextMeshProUGUI component in the clone, if it exists.
        int value = Random.Range(0, 10);
        TextMeshProUGUI valueText = newParent.GetComponentInChildren<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = value.ToString();
        }
        else
        {
            Debug.LogWarning("TextMeshProUGUI component not found in the spawned parent object.");
        }
    }

    /// <summary>
    /// Finds the root node based on the JointID stored in HeadNode's JointINFO.
    /// Renames the root node to "ParentClone_0" for consistency.
    /// </summary>
    /// <returns>The root node GameObject, or null if not found.</returns>
    private GameObject FindRootNode()
    {
        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        int RootNodeID = HeadNodeINFO.JointID;

        string RootNodeName = "ParentClone_" + RootNodeID.ToString();
        for (int i = 0; i < parentCloneObjects.Count; i++)
        {
            GameObject currentObject = parentCloneObjects[i];

            if (currentObject.name == RootNodeName)
            {
                currentObject.name = "ParentClone_" + 0.ToString();
                return currentObject;
            }
        }

        return null;
    }

    /// <summary>
    /// Reorders the clones based on their Z position in descending order.
    /// Updates their JointIDs and names accordingly.
    /// </summary>
    public void FixCloneOrder()
    {
        parentCloneObjects.Sort((a, b) => b.transform.position.z.CompareTo(a.transform.position.z));
        parentCloneIDs.Clear();

        for (int i = 0; i < parentCloneObjects.Count; i++)
        {
            GameObject currentNode = parentCloneObjects[i];
            JointINFO currentNodeINFO = currentNode.GetComponent<JointINFO>();
            currentNodeINFO.JointID = i + 1;

            currentNode.name = "ParentClone_" + i.ToString();
            currentNode.gameObject.SetActive(true);
            CloneID currentNodeID = currentNode.GetComponent<CloneID>();
            currentNodeID.id = i;

            parentCloneIDs.Add(i);
            
        }

        JointINFO HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        HeadNodeINFO.JointID = 0;

        if (useTailNode && TailNode != null)
        {
            JointINFO TailNodeINFO = TailNode.GetComponent<JointINFO>();
            TailNodeINFO.JointID = parentCloneObjects.Count - 1;
        }

        Debug.Log("Clones have been reordered based on their Z position.");
    }

    /// <summary>
    /// Reorders the clones for a stack-like structure, using Y position in descending order.
    /// Updates their JointIDs and names, starting with the bottom node as "ParentClone_0."
    /// </summary>
    public void FixCloneOrderForStack()
    {
        parentCloneObjects.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        parentCloneIDs.Clear();

        for (int i = 0; i < parentCloneObjects.Count; i++)
        {
            GameObject currentNode = parentCloneObjects[i];
            CloneID currentNodeID = currentNode.GetComponent<CloneID>();
            JointINFO currentNodeINFO = currentNode.GetComponent<JointINFO>();

            currentNodeID.id = i;

            if (i < parentCloneObjects.Count - 1)
            {
                currentNodeINFO.JointID = i + 1;
            }
            else
            {
                currentNodeINFO.JointID = -1; 
            }

            currentNode.name = "ParentClone_" + i;
            parentCloneIDs.Add(i);
        }

        Debug.Log("Stack reordered. Top node = ID 0, each node's JointID points to the one below.");
    }


}

/// <summary>
/// Component for storing a unique ID for each clone.
/// </summary>
public class CloneID : MonoBehaviour
{
    /// <summary>
    /// The unique ID of this clone.
    /// </summary>
    public int id;
}
