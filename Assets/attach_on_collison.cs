using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// This script handles attaching a FixedJoint between the parent of this object 
/// and another object it collides with, but only under specific conditions.
/// </summary>
public class AttachOnCollision : MonoBehaviour
{
    /// <summary>
    /// Reference to the ObjectSpawner script, which keeps track of all spawned objects and their IDs.
    /// </summary>
    public ObjectSpawner objectSpawner;

    /// <summary>
    /// The parent GameObject of this object. We'll attach the joint to this.
    /// </summary>
    private GameObject parentOfChild;

    /// <summary>
    /// Keeps track of whether a joint has been created and stores related info.
    /// </summary>
    private JointINFO jointInfo;

    /// <summary>
    /// Sets up references to the parent object and its JointINFO component.
    /// If the parent doesn't already have a JointINFO, we add one.
    /// </summary>
    private void Start()
    {
        // Get the parent object of this GameObject.
        parentOfChild = transform.parent.gameObject;

        // Check if the parent already has a JointINFO component.
        jointInfo = parentOfChild.GetComponent<JointINFO>();

        // If not, add one to track joint-related data.
        if (jointInfo == null)
        {
            jointInfo = parentOfChild.AddComponent<JointINFO>();
        }
    }

    /// <summary>
    /// When this object collides with something, check if we need to create a FixedJoint
    /// between the parent and the other object.
    /// </summary>
    /// <param name="collision">Details about what this object collided with.</param>
    private void OnCollisionEnter(Collision collision)
    {
        // Make sure the ObjectSpawner reference is valid.
        if (objectSpawner != null)
        {
            // Get the list of IDs for all spawned objects.
            List<int> parentCloneIDs = objectSpawner.parentCloneIDs;

            // Try to get the CloneID component from the object we collided with.
            CloneID collidedCloneID = collision.gameObject.GetComponent<CloneID>();

            // Only proceed if the collided object has a CloneID and no joint exists yet.
            if (collidedCloneID != null && !jointInfo.JointCreated)
            {
                // Check if the collided object's ID is in the list of valid clone IDs.
                if (parentCloneIDs.Contains(collidedCloneID.id))
                {
                    // Create a FixedJoint on the parent and connect it to the collided object's Rigidbody.
                    FixedJoint fixedJoint = parentOfChild.AddComponent<FixedJoint>();
                    fixedJoint.connectedBody = collision.rigidbody;

                    // Mark the joint as created and store the ID of the object it’s connected to.
                    jointInfo.JointCreated = true;
                    jointInfo.JointID = collidedCloneID.id;

                    // Uncomment this line if you want to debug joint creation.
                    //                    Debug.Log("Fixed Joint created between " + parentOfChild.name + " and " + collision.gameObject.name);
                }
            }
        }
        else
        {
            //debug missing ObjectSpawner references.
                        Debug.LogError("ObjectSpawner not found in the scene.");
        }
    }
}
