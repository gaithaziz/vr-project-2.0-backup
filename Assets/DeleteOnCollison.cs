using System.Collections.Generic;
using UnityEngine;

public class DeleteOnCollision : MonoBehaviour
{
    // Reference to the ObjectSpawner script to manage spawned objects
    public ObjectSpawner objectSpawner;

    // Reference to the LinkedListSize script to update the list size
    public LinkedListSize linkedListSize;

    // Dictionary to store the original positions of objects with the "Permanent" tag
    private Dictionary<GameObject, Vector3> originalPositions = new Dictionary<GameObject, Vector3>();

    void Start()
    {
        // Store original positions for all "Permanent" tagged objects
        GameObject[] permanentObjects = GameObject.FindGameObjectsWithTag("Permanent");
        foreach (GameObject obj in permanentObjects)
        {
            // Check if the object is not already in the dictionary before adding it
            if (!originalPositions.ContainsKey(obj))
            {
                // Store the original position of the object
                originalPositions.Add(obj, obj.transform.position);
            }
        }
    }

    // This method is called when a collision occurs
    private void OnCollisionEnter(Collision collision)
    {
        // Check if objectSpawner reference is null, and find it if necessary
        if (objectSpawner == null)
        {
            objectSpawner = FindObjectOfType<ObjectSpawner>();
        }

        // Check if linkedListSize reference is null, and find it if necessary
        if (linkedListSize == null)
        {
            linkedListSize = FindObjectOfType<LinkedListSize>();
        }

        // Handle objects with CloneID component
        if (collision.gameObject.CompareTag("Permanent"))
        {
            // For "Permanent" tagged objects, return them to their original position and deactivate
            if (originalPositions.TryGetValue(collision.gameObject, out Vector3 originalPosition))
            {
                // Get the FixedJoint and JointINFO components of the collided object
                FixedJoint joint = collision.gameObject.GetComponent<FixedJoint>();
                JointINFO jointInfo = collision.gameObject.GetComponent<JointINFO>();

                // Reset joint information
                jointInfo.JointCreated = false;
                jointInfo.JointID = -1;

                // If the object has a FixedJoint, destroy it
                if (joint != null)
                {
                    Destroy(joint);
                }

                // Reposition the object to its original position and set it inactive
                collision.gameObject.transform.position = originalPosition;
                collision.gameObject.SetActive(false); // Set inactive after repositioning
                Debug.Log("Returned " + collision.gameObject.name + " to its original position and set it inactive.");
            }
        }
        else if (collision.gameObject.CompareTag("StickyObject"))
        {
            // For non-permanent clones, remove them from the lists and destroy the GameObject
            if (objectSpawner != null)
            {
                // Remove the object from the parentCloneObjects list
                objectSpawner.parentCloneObjects.Remove(collision.gameObject);

                // Update the linked list size
                linkedListSize.UpdateCurrentSize();

                // Destroy the object completely
                Destroy(collision.gameObject);
            }
        }
    }
}
