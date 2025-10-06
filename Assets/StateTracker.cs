using System.Collections.Generic;
using System.Reflection.Emit;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;
using UnityEngine.UIElements;

/*### Documentation for StateTracker Script

This documentation explains the purpose and functionality of each method and variable in the `StateTracker` script. The script is used to track and restore the states of various nodes and their connections in a Unity project.

---

### Variables

#### Public Variables
- `ObjectSpawner objectSpawner`: Reference to the `ObjectSpawner` script for managing spawned objects.
- `GameObject HeadNode, TailNode, PNode, QNode, TopNode`: Game objects representing different nodes in the system.

#### Private Variables
- `List<GameObject> clonedInactiveObjects`: Stores inactive clones of objects for restoration purposes.
- `List<bool> hadFixedJointStates`: Tracks whether each object had a fixed joint.
- `Vector3` and `Quaternion` variables: Store position and rotation for nodes (`HeadNode`, `TailNode`, `PNode`, `QNode`, `TopNode`).
- `JointINFO` variables: Store joint information for nodes.
- `int` variables: Store previous joint IDs for nodes.
- `string` variables: Store names of connected bodies for nodes.
- `FixedJoint` variables: Store references to fixed joints for nodes.
- `bool` variables: Track whether nodes had fixed joints.

---

### Methods

#### Tracking Methods

##### `TrackTopNodeState()`
Tracks the state of the `TopNode`:
-Saves position and rotation.
- Retrieves joint information and connected body name if a fixed joint exists.

##### `TrackHeadNTailState()`
Tracks the states of `HeadNode` and `TailNode`:
-Saves positions and rotations.
- Retrieves joint information and connected body names if fixed joints exist.

##### `TrackPNodeState()`
Tracks the state of the `PNode`:
-Saves position and rotation.
- Retrieves joint information and connected body name if a fixed joint exists.

##### `TrackQNodeState()`
Tracks the state of the `QNode`:
-Saves position and rotation.
- Retrieves joint information and connected body name if a fixed joint exists.

##### `TrackState()`
Tracks the states of all objects in `objectSpawner.parentCloneObjects`:
-Creates inactive clones of objects.
- Tracks whether objects had fixed joints.
- Stores the connected body name of the last node.

---

#### Restoration Methods

##### `RestoreTopNodeState()`
Restores the state of the `TopNode`:
-Repositions and re-rotates the node.
- Restores joint information and reattaches the fixed joint to the correct connected body.

##### `RestoreHeadNTailState()`
Restores the states of `HeadNode` and `TailNode`:
-Repositions and re-rotates the nodes.
- Restores joint information and reattaches fixed joints to the correct connected bodies.

##### `RestorePNodeState()`
Restores the state of the `PNode`:
-Repositions and re-rotates the node.
- Restores joint information and reattaches the fixed joint to the correct connected body.

##### `RestoreQNodeState()`
Restores the state of the `QNode`:
-Repositions and re-rotates the node.
- Restores joint information and reattaches the fixed joint to the correct connected body.

##### `RestoreState()`
Restores the states of all objects in `clonedInactiveObjects`:
-Destroys existing objects in `objectSpawner.parentCloneObjects`.
- Recreates objects from inactive clones.
- Restores fixed joints and reattaches them to the correct connected bodies.
- Ensures proper connections between nodes in the list.

---

### Workflow
1. **Tracking**:
   -Use tracking methods(`TrackTopNodeState`, `TrackHeadNTailState`, etc.) to save the current states of nodes.
   - Call `TrackState` to save the states of all nodes managed by `ObjectSpawner`.

2. **Restoration**:
   -Use restoration methods(`RestoreTopNodeState`, `RestoreHeadNTailState`, etc.) to restore individual node states.
   - Call `RestoreState` to restore the states of all nodes managed by `ObjectSpawner`.

---

### Debugging
- Debug logs are included in methods like `TrackState` and `RestoreState` to help trace the tracking and restoration processes.
- Logs provide information about node connections and actions performed during restoration.

---

### Notes
- Ensure that all nodes have the required components (`JointINFO`, `FixedJoint`, `Rigidbody`) for proper tracking and restoration.
- Handle exceptions or null references when working with dynamic objects to prevent runtime errors.
*/
public class StateTracker : MonoBehaviour
{
    public ObjectSpawner objectSpawner;
    private List<GameObject> clonedInactiveObjects = new List<GameObject>();
    private List<bool> hadFixedJointStates = new List<bool>();
    public GameObject HeadNode, TailNode, PNode, QNode , TopNode;

    private Vector3 HeadNodePosition, TailNodePosition, PNodePosition, NewNodePosition, QNodePosition , TopNodePosition;
    private Quaternion HeadNodeRotation, TailNodeRotation, PNodeRotation, NewNodeRotation, QNodeRotation , TopNodeRotation;

    private JointINFO HeadNodeINFO, TailNodeINFO, PNodeINFO, NewNodeINFO, QNodeINFO , TopNodeINFO;
    private int PrevHeadNodeJointID, PrevTailNodeJointID, PrevPNodeJointID, PrevNewNodeJointID, PrevQNodeJointID , PrevTopNodeJointID;
    private string HeadNodeConnectedBodyName, TailNodeConnectedBodyName, PNodeConnectedBodyName, NewNodeConnectedBodyName, QNodeConnectedBodyName , TopNodeConnectedBodyName , lastNodeConnectedBodyName;
    private FixedJoint HeadNodeJoint, TailNodeJoint, PNodeJoint, NewNodeJoint, QNodeJoint , TopNodeJoint;

    private bool PNodeHadFixedJoint, NewNodeHadFixedJoint, QNodeHadFixedJoint , TopNodeHadFixedJoint;


    public void TrackTopNodeState()
    {
        TopNodePosition = TopNode.transform.position;
        TopNodeRotation = TopNode.transform.rotation;

        TopNodeINFO = TopNode.GetComponent<JointINFO>();

        TopNodeJoint = TopNode.GetComponent<FixedJoint>();
        TopNodeHadFixedJoint = TopNodeJoint != null;

        PrevTopNodeJointID = TopNodeINFO.JointID;

        if (TopNodeINFO.JointCreated && TopNodeJoint != null)
        {
            TopNodeConnectedBodyName = TopNodeJoint.connectedBody != null ? TopNodeJoint.connectedBody.gameObject.name : null;
        }
    }

    public void RestoreTopNodeState()
    {
        
        TopNode.SetActive(true);
        TopNode.transform.position = TopNodePosition;
        TopNode.transform.rotation = TopNodeRotation;

        TopNodeINFO.JointID = PrevTopNodeJointID;

        
        if (TopNodeHadFixedJoint && TopNodeHadFixedJoint != null)
        {
            TopNodeJoint = TopNode.GetComponent<FixedJoint>();
            if (TopNodeJoint == null)
            {
                TopNodeJoint = TopNode.AddComponent<FixedJoint>();
            }

           
            foreach (GameObject obj in objectSpawner.parentCloneObjects)
            {
                Debug.Log("TopNodeConnectedBodyName: " + TopNodeConnectedBodyName);
                Debug.Log("obj.name: " + obj.name);
                if (TopNodeConnectedBodyName == obj.name)
                {
                    Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
                    if (objRigidbody != null)
                    {
                        TopNodeJoint.connectedBody = objRigidbody;
                    }
                    
                    break;
                }
            }
        }
    }


    public void TrackHeadNTailState()
    {
        HeadNodePosition = HeadNode.transform.position;
        HeadNodeRotation = HeadNode.transform.rotation;
        TailNodePosition = TailNode.transform.position;
        TailNodeRotation = TailNode.transform.rotation;

        HeadNodeINFO = HeadNode.GetComponent<JointINFO>();
        TailNodeINFO = TailNode.GetComponent<JointINFO>();

        HeadNodeJoint = HeadNode.GetComponent<FixedJoint>();
        TailNodeJoint = TailNode.GetComponent<FixedJoint>();

        PrevHeadNodeJointID = HeadNodeINFO.JointID;
        PrevTailNodeJointID = TailNodeINFO.JointID;

        if (HeadNodeJoint != null)
        {
            HeadNodeConnectedBodyName = HeadNodeJoint.connectedBody.gameObject.name;
        }

        if (TailNodeJoint != null)
        {
            TailNodeConnectedBodyName = TailNodeJoint.connectedBody.gameObject.name;
        }
    }

    public void RestoreHeadNTailState()
    {
        HeadNode.SetActive(true);
        TailNode.SetActive(true);

        HeadNode.transform.position = HeadNodePosition;
        HeadNode.transform.rotation = HeadNodeRotation;

        TailNode.transform.position = TailNodePosition;
        TailNode.transform.rotation = TailNodeRotation;

        HeadNodeINFO.JointID = PrevHeadNodeJointID;
        TailNodeINFO.JointID = PrevTailNodeJointID;

        HeadNodeJoint = HeadNode.GetComponent<FixedJoint>();
        if (HeadNodeJoint == null)
        {
            HeadNodeJoint = HeadNode.AddComponent<FixedJoint>();
        }

        TailNodeJoint = TailNode.GetComponent<FixedJoint>();
        if (TailNodeJoint == null)
        {
            TailNodeJoint = TailNode.AddComponent<FixedJoint>();
        }

        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            GameObject obj = objectSpawner.parentCloneObjects[i];

            if (HeadNodeConnectedBodyName == obj.name)
            {
                Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
                if (objRigidbody != null)
                {
                    HeadNodeJoint.connectedBody = objRigidbody;
                }
            }

            if (TailNodeConnectedBodyName == obj.name)
            {
                Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
                if (objRigidbody != null)
                {
                    TailNodeJoint.connectedBody = objRigidbody;
                }
            }
        }
    }

    public void TrackPNodeState()
    {
        PNodePosition = PNode.transform.position;
        PNodeRotation = PNode.transform.rotation;

        PNodeINFO = PNode.GetComponent<JointINFO>();

        PNodeJoint = PNode.GetComponent<FixedJoint>();
        PNodeHadFixedJoint = PNodeJoint != null;

        PrevPNodeJointID = PNodeINFO.JointID;

        if (PNodeINFO.JointCreated && PNodeJoint != null)
        {
            
            PNodeConnectedBodyName = PNodeJoint.connectedBody.gameObject.name;
        }
        else
        {
            PNodeConnectedBodyName = null;
        }
    }

    public void RestorePNodeState()
    {
        PNode.SetActive(true);

        PNode.transform.position = PNodePosition;
        PNode.transform.rotation = PNodeRotation;

        PNodeINFO.JointID = PrevPNodeJointID;

        if (PNodeHadFixedJoint)
        {
            PNodeJoint = PNode.GetComponent<FixedJoint>();
            if (PNodeJoint == null)
            {
                PNodeJoint = PNode.AddComponent<FixedJoint>();
            }
        }

        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            GameObject obj = objectSpawner.parentCloneObjects[i];

            if (PNodeConnectedBodyName == obj.name)
            {
                Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
                if (objRigidbody != null && PNodeJoint != null)
                {
                    PNodeJoint.connectedBody = objRigidbody;
                }
            }
        }
    }

    public void TrackQNodeState()
    {
        QNodePosition = QNode.transform.position;
        QNodeRotation = QNode.transform.rotation;

        QNodeINFO = QNode.GetComponent<JointINFO>();

        QNodeJoint = QNode.GetComponent<FixedJoint>();
        QNodeHadFixedJoint = QNodeJoint != null;

        PrevQNodeJointID = QNodeINFO.JointID;

        if (QNodeINFO.JointCreated && QNodeJoint != null)
        {
            QNodeConnectedBodyName = QNodeJoint.connectedBody.gameObject.name;
        }
        else
        {
            QNodeConnectedBodyName = null;
        }
    }

    public void RestoreQNodeState()
    {
        QNode.SetActive(true);

        QNode.transform.position = QNodePosition;
        QNode.transform.rotation = QNodeRotation;

        QNodeINFO.JointID = PrevQNodeJointID;

        if (QNodeHadFixedJoint)
        {
            QNodeJoint = QNode.GetComponent<FixedJoint>();
            if (QNodeJoint == null)
            {
                QNodeJoint = QNode.AddComponent<FixedJoint>();
            }
        }

        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            GameObject obj = objectSpawner.parentCloneObjects[i];

            if (QNodeConnectedBodyName == obj.name)
            {
                Rigidbody objRigidbody = obj.GetComponent<Rigidbody>();
                if (objRigidbody != null && QNodeJoint != null)
                {
                    QNodeJoint.connectedBody = objRigidbody;
                }
            }
        }
    }

    public void TrackState()
    {
        foreach (GameObject clone in clonedInactiveObjects)
        {
            Destroy(clone);
        }
        clonedInactiveObjects.Clear();
        hadFixedJointStates.Clear();
        lastNodeConnectedBodyName = null;

        if (objectSpawner.parentCloneObjects.Count == 0)
        {
            Debug.Log("No nodes to track in TrackState.");
            return;
        }

        for (int i = 0; i < objectSpawner.parentCloneObjects.Count; i++)
        {
            GameObject obj = objectSpawner.parentCloneObjects[i];
            GameObject clone = Instantiate(obj);
            clone.SetActive(false);
            clone.name = obj.name;
            clonedInactiveObjects.Add(clone);

            bool hadFixedJoint = obj.GetComponent<FixedJoint>() != null;
            hadFixedJointStates.Add(hadFixedJoint);

            if (i == objectSpawner.parentCloneObjects.Count - 1 && hadFixedJoint)
            {
                FixedJoint joint = obj.GetComponent<FixedJoint>();
                lastNodeConnectedBodyName = joint.connectedBody != null ? joint.connectedBody.gameObject.name : null;
            }
        }

        Debug.Log("Tracking completed.");
    }


    public void RestoreState()
    {
        foreach (GameObject obj in objectSpawner.parentCloneObjects)
        {
            Destroy(obj);
        }
        objectSpawner.parentCloneObjects.Clear();

        for (int i = 0; i < clonedInactiveObjects.Count; i++)
        {
            GameObject clone = clonedInactiveObjects[i];
            GameObject newObj = Instantiate(clone);
            newObj.SetActive(true);
            newObj.name = clone.name;

            objectSpawner.parentCloneObjects.Add(newObj);

            if (hadFixedJointStates[i])
            {
                if (newObj.GetComponent<FixedJoint>() == null)
                {
                    FixedJoint fixedJoint = newObj.AddComponent<FixedJoint>();

                    if (i == clonedInactiveObjects.Count - 1)
                    {
                        continue;
                    }
                }
            }
        }

        if (clonedInactiveObjects.Count > 0 && lastNodeConnectedBodyName != null)
        {
            GameObject lastNode = objectSpawner.parentCloneObjects[^1]; 
            FixedJoint lastNodeJoint = lastNode.GetComponent<FixedJoint>();

            if (lastNodeJoint == null)
            {
                lastNodeJoint = lastNode.AddComponent<FixedJoint>();
            }

            GameObject connectedObj = objectSpawner.parentCloneObjects.Find(x => x.name == lastNodeConnectedBodyName);
            if (connectedObj != null)
            {
                Rigidbody objRigidbody = connectedObj.GetComponent<Rigidbody>();
                if (objRigidbody != null)
                {
                    lastNodeJoint.connectedBody = objRigidbody;
                }
            }
        }

        for (int i = 0; i < objectSpawner.parentCloneObjects.Count - 1; i++)
        {
            GameObject FirstNode = objectSpawner.parentCloneObjects[i];
            GameObject SecondNode = objectSpawner.parentCloneObjects[i + 1];
            FixedJoint joint = FirstNode.GetComponent<FixedJoint>();

            if (joint != null)
            {
                joint.connectedBody = SecondNode.GetComponent<Rigidbody>();
            }

            FirstNode.gameObject.SetActive(true);
            CloneID FirstNodeID = FirstNode.GetComponent<CloneID>();
            FirstNodeID.id = i;

            Transform child = FirstNode.transform.Find("New");
            if (child != null)
            {
                Destroy(child.gameObject);
            }
            //FirstNode.gameObject.SetActive(false);

        }

        if (objectSpawner.parentCloneObjects.Count > 0)
        {
            GameObject lastParent = objectSpawner.parentCloneObjects[objectSpawner.parentCloneObjects.Count - 1];
            lastParent.gameObject.SetActive(true);
            Transform lastchild = lastParent.transform.Find("New");
            
            if (lastchild != null)
            {
                Destroy(lastchild.gameObject);
            }
            //lastParent.gameObject.SetActive(false);
            Debug.Log("Restoration completed.");
        }

        
    }



}
