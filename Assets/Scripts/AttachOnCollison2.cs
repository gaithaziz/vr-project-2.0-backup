using UnityEngine;

/// <summary>
/// This script handles attaching a parent GameObject to a colliding GameObject via a FixedJoint component 
/// when certain conditions are met. It also assigns an ID to the JointINFO component based on the colliding
/// object's name.
/// </summary>
public class AttachOnCollision2 : MonoBehaviour
{
    /// <summary>
    /// Reference to the parent GameObject of this object.
    /// </summary>
    private GameObject parentOfChild;

    /// <summary>
    /// Called when the script instance is being loaded.
    /// Initializes the parentOfChild variable with the parent GameObject of this object.
    /// </summary>
    private void Start()
    {
        parentOfChild = transform.parent.gameObject;
    }

    /// <summary>
    /// Called when this collider/rigidbody has begun touching another rigidbody/collider.
    /// If the colliding object meets specific conditions, a FixedJoint is created between
    /// the parent GameObject and the colliding object.
    /// </summary>
    /// <param name="collision">The collision data associated with this interaction.</param>
    private void OnCollisionEnter(Collision collision)
    {
        // Attempt to get or add the JointINFO component to the parent GameObject.
        JointINFO jointInfo = parentOfChild.GetComponent<JointINFO>();
        if (jointInfo == null)
        {
            jointInfo = parentOfChild.AddComponent<JointINFO>();
        }

        // Proceed if no joint has been created yet, the colliding object has a Rigidbody, 
        // and the colliding object has the tag "StickyObject".
        if (!jointInfo.JointCreated && collision.rigidbody != null && collision.gameObject.CompareTag("StickyObject"))
        {
            // Create a FixedJoint and attach it to the colliding Rigidbody.
            FixedJoint fixedJoint = parentOfChild.AddComponent<FixedJoint>();
            fixedJoint.connectedBody = collision.rigidbody;
            jointInfo.JointCreated = true;

            // Extract the last character from the colliding object's name and attempt to parse it as an ID.
            string objectName = collision.gameObject.name;
            char lastChar = objectName[objectName.Length - 1];
            if (int.TryParse(lastChar.ToString(), out int id))
            {
                jointInfo.JointID = id;
            }
            else
            {
                // Debug.LogWarning("Could not parse ID from " + objectName);
            }
        }
    }
}
