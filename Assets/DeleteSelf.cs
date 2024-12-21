using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Deletes a specified child GameObject from a list of parent objects managed by an ObjectSpawner.
/// </summary>
public class DeleteSelf : MonoBehaviour
{
    /// <summary>
    /// Reference to the ObjectSpawner component that manages the list of parent objects.
    /// </summary>
    public ObjectSpawner Objectspawner;

    /// <summary>
    /// The name of the child GameObject to be deleted from each parent object.
    /// </summary>
    public string ChildToBeDeleted;

    /// <summary>
    /// Deletes the specified child GameObject from each parent object in the ObjectSpawner's list.
    /// </summary>
    public void DeleteChild()
    {
        // Iterate through each parent object managed by the ObjectSpawner.
        foreach (GameObject ParentObject in Objectspawner.parentCloneObjects)
        {
            // Find the child GameObject with the specified name.
            Transform childToDelete = ParentObject.transform.Find(ChildToBeDeleted);

            // If the child exists, destroy it.
            if (childToDelete != null)
            {
                Destroy(childToDelete.gameObject);
            }
        }
    }
}
