using UnityEngine;

public class PointerScript : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        if (target != null)
        {
            // Update pointer's direction or orientation to point to the target
            Vector3 direction = target.position - transform.position;
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void SetTarget(GameObject newTarget)
    {
        if (newTarget != null)
        {
            target = newTarget.transform;
        }
    }
}
