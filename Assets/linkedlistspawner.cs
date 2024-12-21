using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class LinkedListSpawner : MonoBehaviour
{
    public GameObject searchGroupPanel, createGroupPanel, insertGroupPanel, deleteGroupPanel;

    public Button createRandomButton, decreaseSizeButton, increaseSizeButton, confirmSizeButton;
    public TextMeshProUGUI desiredSizeText, currentSizeText;

    public Button increaseSearchValueButton, decreaseSearchValueButton, performSearchButton;
    public TextMeshProUGUI searchValueText, searchStatusText;

    public Button insertAtTailButton, insertAtHeadButton, increasePositionButton, decreasePositionButton, confirmPositionButton;
    public TextMeshProUGUI positionTextInsert;

    public Button clearListButton, deleteAtPositionButton, increaseDeletePositionButton, decreaseDeletePositionButton;
    public TextMeshProUGUI positionTextDelete;

    public Toggle searchToggle, createToggle, insertToggle, deleteToggle;

    public GameObject dataBlockPrefab;

    public GameObject headPointerPrefab; 
    public GameObject tailPointerPrefab; 
    private GameObject headPointer;
    private GameObject tailPointer;
    private GameObject tempObject;

    public GameObject temporaryPointerPrefab;
    public GameObject temporaryPointerPrefab1;
    private GameObject temporaryPointer;
    public GameObject temporaryObjectPrefab;

    private List<GameObject> spawnedNodes = new List<GameObject>();
    private Vector3 initialSpawnPosition = new Vector3(0.644f, 0.93f, 6.4417f);
    private Vector3 currentSpawnPosition;
    private int desiredSize = 0;
    private int currentSize = 0;
    private int insertAtPosition = 0;
    private int searchValue = 0;
    private bool isBuilding = false;

    void Start()
    {
        currentSpawnPosition = initialSpawnPosition;

        createRandomButton.onClick.AddListener(CreateRandomLinkedList);
        decreaseSizeButton.onClick.AddListener(DecreaseDesiredSize);
        increaseSizeButton.onClick.AddListener(IncreaseDesiredSize);
        confirmSizeButton.onClick.AddListener(() => StartCoroutine(SlowlyBuildLinkedList()));

        increaseSearchValueButton.onClick.AddListener(IncreaseSearchValue);
        decreaseSearchValueButton.onClick.AddListener(DecreaseSearchValue);
        performSearchButton.onClick.AddListener(() => StartCoroutine(SlowSearchForValue()));

        insertAtTailButton.onClick.AddListener(InsertNodeAtTail);
        insertAtHeadButton.onClick.AddListener(InsertNodeAtHead);
        increasePositionButton.onClick.AddListener(IncreasePosition);
        decreasePositionButton.onClick.AddListener(DecreasePosition);
        confirmPositionButton.onClick.AddListener(InsertNodeAtPosition);

        clearListButton.onClick.AddListener(ClearLinkedList);
        deleteAtPositionButton.onClick.AddListener(DeleteNodeAtPosition);
        increaseDeletePositionButton.onClick.AddListener(IncreasePosition);
        decreaseDeletePositionButton.onClick.AddListener(DecreasePosition);

        searchToggle.onValueChanged.AddListener(ToggleSearchGroup);
        createToggle.onValueChanged.AddListener(ToggleCreateGroup);
        insertToggle.onValueChanged.AddListener(ToggleInsertGroup);
        deleteToggle.onValueChanged.AddListener(ToggleDeleteGroup);

        HideAllGroups();

        UpdateSizeTexts();
        UpdateSearchValueText();
        UpdatePositionTextInsert();
        UpdatePositionTextDelete();
        headPointer = Instantiate(headPointerPrefab);
        tailPointer = Instantiate(tailPointerPrefab);

        UpdatePointerPositions();
    }

    void HideAllGroups()
    {
        searchGroupPanel.SetActive(false);
        createGroupPanel.SetActive(false);
        insertGroupPanel.SetActive(false);
        deleteGroupPanel.SetActive(false);
    }

    void ToggleSearchGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            searchGroupPanel.SetActive(true);
            DeactivateOtherToggles(searchToggle);
        }
    }

    void ToggleCreateGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            createGroupPanel.SetActive(true);
            DeactivateOtherToggles(createToggle);
        }
    }

    void ToggleInsertGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            insertGroupPanel.SetActive(true);
            DeactivateOtherToggles(insertToggle);
        }
    }

    void ToggleDeleteGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            deleteGroupPanel.SetActive(true);
            DeactivateOtherToggles(deleteToggle);
        }
    }

    void DeactivateOtherToggles(Toggle activeToggle)
    {
        if (searchToggle != activeToggle) searchToggle.isOn = false;
        if (createToggle != activeToggle) createToggle.isOn = false;
        if (insertToggle != activeToggle) insertToggle.isOn = false;
        if (deleteToggle != activeToggle) deleteToggle.isOn = false;
    }

    void IncreaseDesiredSize()
    {
        desiredSize++;
        UpdateSizeTexts();
    }

    void DecreaseDesiredSize()
    {
        if (desiredSize > 0)
        {
            desiredSize--;
            UpdateSizeTexts();
        }
    }

    void IncreasePosition()
    {
        if (insertAtPosition < spawnedNodes.Count)
        {
            insertAtPosition++;
            UpdatePositionTextInsert();
            UpdatePositionTextDelete();
        }
    }

    void DecreasePosition()
    {
        if (insertAtPosition > 0)
        {
            insertAtPosition--;
            UpdatePositionTextInsert();
            UpdatePositionTextDelete();
        }
    }

    void ConfirmPosition()
    {
        InsertNodeAtPosition();
    }

    IEnumerator SlowlyBuildLinkedList()
    {
        if (isBuilding || currentSize == desiredSize) yield break;
        isBuilding = true;

        while (currentSize < desiredSize)
        {
            SpawnLinkedListNode(Random.Range(0, 10));
            yield return new WaitForSeconds(1.2f);
            UpdatePointerPositions();

        }

        while (currentSize > desiredSize)
        {
            DeleteLastNode();
            yield return new WaitForSeconds(1.0f);
            UpdatePointerPositions();

        }

        isBuilding = false;
        UpdateSizeTexts();
    }

    void SpawnLinkedListNode(int value)
    {
        GameObject dataBlock = Instantiate(dataBlockPrefab, currentSpawnPosition, Quaternion.identity);
        TextMeshProUGUI valueText = dataBlock.GetComponentInChildren<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = value.ToString();
        }
        spawnedNodes.Insert(spawnedNodes.Count, dataBlock);

        currentSpawnPosition -= new Vector3(0f, 0f, 0.33f);
        UpdateTailPosition();
        UpdatePointerPositions();
        currentSize++;
    }

    void DeleteLastNode()
    {
        if (spawnedNodes.Count > 0)
        {
            GameObject lastNode = spawnedNodes[spawnedNodes.Count - 1];
            Destroy(lastNode);
            spawnedNodes.RemoveAt(spawnedNodes.Count - 1);

            currentSpawnPosition += new Vector3(0f, 0f, 0.33f);
            UpdateTailPosition();

            currentSize--;
            UpdateSizeTexts();
        }
    }

    void CreateRandomLinkedList()
    {
        ClearLinkedList();
        desiredSize = Random.Range(1, 7);
        StartCoroutine(SlowlyBuildLinkedList());
        UpdatePointerPositions();

    }

    void ClearLinkedList()
    {
        foreach (GameObject node in spawnedNodes)
        {
            Destroy(node);
        }
        spawnedNodes.Clear();
        currentSize = 0;
        currentSpawnPosition = initialSpawnPosition;
        UpdatePointerPositions();
        UpdateTailPosition();
        UpdateSizeTexts();
    }

    void InsertNodeAtTail()
    {
        int tailPosition = spawnedNodes.Count; // Assuming nodes is your list/array of nodes
        insertAtPosition = tailPosition;
        InsertNodeAtPosition();
        UpdateTailPosition();
        UpdateSizeTexts();
    }

    void InsertNodeAtHead()
    {
        int headPosition = 0;
        insertAtPosition = headPosition;
        InsertNodeAtPosition();
        UpdateSizeTexts();
        UpdateTailPosition();
    }

    IEnumerator ShiftNodesRightAndInsertNewHead()
    {
        float shiftDistance = 0.33f;

        for (int i = 0; i < spawnedNodes.Count; i++)
        {
            GameObject node = spawnedNodes[i];
            Vector3 newPosition = node.transform.position - new Vector3(0f, 0f, shiftDistance);
            while (Vector3.Distance(node.transform.position, newPosition) > 0.01f)
            {
                node.transform.position = Vector3.Lerp(node.transform.position, newPosition, Time.deltaTime * 5f);
                yield return null;
            }
            node.transform.position = newPosition;
        }

        GameObject newHeadNode = Instantiate(dataBlockPrefab, initialSpawnPosition, Quaternion.identity);
        TextMeshProUGUI valueText = newHeadNode.GetComponentInChildren<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = Random.Range(0, 10).ToString();
        }
        UpdatePointerPositions();

        spawnedNodes.Insert(0, newHeadNode);

        currentSpawnPosition -= new Vector3(0f, 0f, 0.33f);
        UpdateTailPosition();
        UpdateSizeTexts();
    }

    void InsertNodeAtPosition()
    {
        if (insertAtPosition < 0 || insertAtPosition > spawnedNodes.Count)
        {
            Debug.LogError("Invalid position.");
            return;
        }

        // Spawn temporary pointer below the head node
        Vector3 headPosition = spawnedNodes[0].transform.position;
        temporaryPointer = Instantiate(temporaryPointerPrefab, headPosition - new Vector3(0f, 0.5f, 0f), Quaternion.identity);

        // Start the temporary pointer traversal coroutine
        StartCoroutine(TraverseNodesToInsert(insertAtPosition));
        
    }

    // Coroutine for temporary pointer traversal
    IEnumerator TraverseNodesToInsert(int position)
    {
        for (int i = 0; i < position; i++)
        {
            GameObject currentNode = spawnedNodes[i];
            Vector3 targetPosition = currentNode.transform.position - new Vector3(0f, 0.22f, 0f); // Below the current node

            // Smoothly move the temporary pointer to the current node
            yield return StartCoroutine(SmoothMovePointer(temporaryPointer, targetPosition, 0.8f));

            // Pause for 2 seconds at each node
            yield return new WaitForSeconds(2.0f);
        }

        // After reaching the target position, insert the node normally
        StartCoroutine(InsertNodeBelowAndRotate(position));


    }

    IEnumerator InsertNodeBelowAndRotate(int position)
    {
        float spawnOffset = 0.33f;

        // Step 1: Spawn the new node below the intended position
        Vector3 spawnPosition = initialSpawnPosition - new Vector3(0f, spawnOffset, position * spawnOffset);
        GameObject newNode = Instantiate(dataBlockPrefab, spawnPosition, Quaternion.identity);

        // Set random value on the new node
        TextMeshProUGUI valueText = newNode.GetComponentInChildren<TextMeshProUGUI>();
        if (valueText != null)
        {
            valueText.text = Random.Range(0, 10).ToString();
        }

        // Step 2: Insert the new node into the list
        spawnedNodes.Insert(position, newNode);

        // Start handling the new node with a temporary object
        StartCoroutine(HandleNewNodeWithTemporaryObject(newNode));
        yield return new WaitForSeconds(1.9f);

        // Step 3: Smoothly rotate the new node to point to the next node
        if (position < spawnedNodes.Count - 1)
        {
            GameObject nextNode = spawnedNodes[position + 1];
            Vector3 directionToNextNode = (nextNode.transform.position - newNode.transform.position).normalized;
            Quaternion targetRotationNewNode = Quaternion.LookRotation(directionToNextNode) * Quaternion.Euler(0, -180, 180);
            StartCoroutine(SmoothRotate(newNode, targetRotationNewNode));
        }
        yield return new WaitForSeconds(1.9f);

        // Step 4: Shift nodes right and then apply smooth rotations
        yield return StartCoroutine(ShiftNodesRight(position + 1));
        UpdateTailPosition();
        // Rotate both nodes by -30 degrees on the x-axis
        if (position > 0)
        {
            GameObject previousNode = spawnedNodes[position - 1];
            StartCoroutine(SmoothRotate(previousNode, Quaternion.Euler(-40f, 0f, 0f)));
        }
        StartCoroutine(SmoothRotate(newNode, Quaternion.Euler(40f, 0f, 0f)));
        yield return new WaitForSeconds(1.9f);

        // Lift the new node up and reset rotations to 0
        Vector3 liftedPosition = newNode.transform.position + new Vector3(0f, spawnOffset, 0f);
        StartCoroutine(SmoothMovePointer(newNode, liftedPosition, 0.8f));

        // Reset rotations to 0 degrees on the x-axis
        if (position > 0)
        {
            GameObject previousNode = spawnedNodes[position - 1];
            StartCoroutine(SmoothRotate(previousNode, Quaternion.identity));
        }
        StartCoroutine(SmoothRotate(newNode, Quaternion.Euler(0, 0, 0)));
        yield return new WaitForSeconds(1.9f);

        // Continue with the flattening process
        StartCoroutine(FlattenLinkedListAfterDelay());

        // Step 5: Smoothly rotate the previous node to point to the new node
        if (position > 0)
        {
            GameObject previousNode = spawnedNodes[position - 1];
            Vector3 directionToNewNode = (newNode.transform.position - previousNode.transform.position).normalized;
            Quaternion targetRotationPrevNode = Quaternion.LookRotation(directionToNewNode) * Quaternion.Euler(0, 180, 0);
            StartCoroutine(SmoothRotate(previousNode, Quaternion.Euler(0, 0, 0)));
        }

        UpdateTailPosition();
        UpdateSizeTexts();
    }


    IEnumerator HandleNewNodeWithTemporaryObject(GameObject newNode)
    {
        // Step 1: Spawn the temporary object below the new node
        Vector3 spawnPosition = new Vector3(newNode.transform.position.x, newNode.transform.position.y - 0.33f, newNode.transform.position.z); // Spawn below the node
        GameObject tempObject = Instantiate(temporaryObjectPrefab, spawnPosition, Quaternion.identity);

        yield return new WaitForSeconds(3f);

        // Step 2: Destroy the temporary object
        Destroy(tempObject);

        // Step 3: Start the flattening coroutine after destroying the object
        //StartCoroutine(FlattenLinkedListAfterDelay());
    }


    IEnumerator SmoothRotate(GameObject node, Quaternion targetRotation)
    {
        float rotationSpeed = 3f;
        while (Quaternion.Angle(node.transform.rotation, targetRotation) > 0.1f)
        {
            node.transform.rotation = Quaternion.Lerp(node.transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            yield return null;
        }
        node.transform.rotation = targetRotation;
    }


    IEnumerator ShiftNodesRight(int startIndex)
    {
        float shiftAmount = 0.33f;
        float duration = 0.8f; // Adjust duration for how long the movement should take
        float elapsedTime = 0f;

        // Store the initial positions and target positions of all nodes
        List<Vector3> startPositions = new List<Vector3>();
        List<Vector3> targetPositions = new List<Vector3>();

        for (int i = startIndex; i < spawnedNodes.Count; i++)
        {
            GameObject node = spawnedNodes[i];
            startPositions.Add(node.transform.position);
            targetPositions.Add(node.transform.position - new Vector3(0f, 0f, shiftAmount));
        }

        // Move all nodes simultaneously over the specified duration
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / duration); // Progress ranges from 0 to 1

            for (int i = startIndex; i < spawnedNodes.Count; i++)
            {
                GameObject node = spawnedNodes[i];
                Vector3 startPos = startPositions[i - startIndex];
                Vector3 targetPos = targetPositions[i - startIndex];

                node.transform.position = Vector3.Lerp(startPos, targetPos, progress);
            }

            yield return null; // Wait for the next frame
        }

        // Ensure all nodes are exactly at their target positions after the movement finishes
        for (int i = startIndex; i < spawnedNodes.Count; i++)
        {
            GameObject node = spawnedNodes[i];
            node.transform.position = targetPositions[i - startIndex];
        }

        // Destroy the temporary pointer after the flattening is over
        /*if (temporaryPointer != null)
        {
            Destroy(temporaryPointer);
        }*/
    }



    IEnumerator FlattenLinkedListAfterDelay()
    {
        yield return new WaitForSeconds(3f);

        float zPosition = initialSpawnPosition.z;

        for (int i = 0; i < spawnedNodes.Count; i++)
        {
            GameObject node = spawnedNodes[i];
            Vector3 targetPosition = new Vector3(initialSpawnPosition.x, initialSpawnPosition.y, zPosition);


            while (Vector3.Distance(node.transform.position, targetPosition) > 0.01f)
            {
                node.transform.position = Vector3.Lerp(node.transform.position, targetPosition, Time.deltaTime * 3f);
                yield return null;
            }

            node.transform.position = targetPosition;
            // Destroy the temporary pointer after the flattening is over
            if (temporaryPointer != null)
            {
                Destroy(temporaryPointer);
            }

            Quaternion targetRotation = Quaternion.identity;
            while (Quaternion.Angle(node.transform.rotation, targetRotation) > 0.1f)
            {
                node.transform.rotation = Quaternion.Slerp(node.transform.rotation, targetRotation, Time.deltaTime * 3f);
                yield return null;
            }
            node.transform.rotation = targetRotation;

            zPosition -= 0.33f;
        }

        UpdatePointerPositions();
        UpdateTailPosition();


    }




    void DeleteNodeAtPosition()
    {
        if (insertAtPosition < 0 || insertAtPosition >= spawnedNodes.Count)
        {
            Debug.LogError("Invalid position.");
            return;
        }

        // Case 1: Deleting the head node (position 0)
        if (insertAtPosition == 0)
        {
            StartCoroutine(SmoothDeleteNodeAtPositionZero());
        }
        // Case 2: Deleting any other node
        else
        {
            StartCoroutine(SmoothDeleteNodeAtPosition(insertAtPosition));
        }

        UpdateTailPosition();
        UpdateSizeTexts();
    }

    IEnumerator SmoothDeleteNodeAtPositionZero()
    {
        // Step 2: If there are no nodes to delete, return early
        if (spawnedNodes.Count == 0)
        {
            Debug.Log("No nodes to delete.");
            yield break;
        }

        // Step 3: Instantiate a temporary pointer and move it to the target node
        GameObject pointer = Instantiate(temporaryPointerPrefab, new Vector3(0.644f, 0.6f, 6.4417f), Quaternion.identity);
        GameObject headNode = spawnedNodes[0];

        // Step 4: Smoothly move the pointer to the node's position
        Vector3 headNodePosition = headNode.transform.position;
        headNodePosition.y -= 0.22f;
        yield return StartCoroutine(SmoothMovePointer(pointer, headNodePosition, 0.8f));

        // Step 5: Pause for 1.5 seconds at the node before deletion
        yield return new WaitForSeconds(1.5f);

        // Step 6: Delete the node and remove it from the list
        Destroy(headNode);
        spawnedNodes.RemoveAt(insertAtPosition);
        yield return new WaitForSeconds(1.5f);
        // Step 7: Shift the remaining nodes to the left
        yield return StartCoroutine(ShiftNodesLeftFromPosition(insertAtPosition));
        

        // Step 8: Update the tail position and other details
        currentSpawnPosition += new Vector3(0f, 0f, 0.33f);
        UpdateTailPosition();
        UpdateSizeTexts();

        // Step 9: Destroy the pointer after deletion is complete
        Destroy(pointer);
    }

    IEnumerator SmoothDeleteNodeAtPosition(int position)
    {
        // Step 1: If no nodes exist, return
        if (spawnedNodes.Count == 0)
        {
            Debug.Log("No nodes to delete.");
            yield break;
        }

        // Step 2: Instantiate two pointers
        GameObject pointer = Instantiate(temporaryPointerPrefab, new Vector3(0.644f, 0.6f, 6.4417f), Quaternion.identity);
        GameObject previousPointer = Instantiate(temporaryPointerPrefab1, new Vector3(0.644f, 0.6f, 6.4417f), Quaternion.identity);

        // Step 3: Traverse both pointers from the head to the target nodes
        for (int i = 0; i <= position; i++)
        {
            // Get the current node's position
            Vector3 currentNodePosition = spawnedNodes[i].transform.position;
            currentNodePosition.y -= 0.22f;

            // Move the pointer up to the node to delete
            yield return StartCoroutine(SmoothMovePointer(pointer, currentNodePosition, 0.8f));

            if (i < position)
            {
                // Move the previous pointer up to the node before the one to delete
                yield return StartCoroutine(SmoothMovePointer(previousPointer, currentNodePosition, 0.8f));
            }

        }

        // Step 4: Pause for 1.5 seconds before deletion
        yield return new WaitForSeconds(1.5f);

        // Step 5: Delete the node and remove it from the list
        GameObject nodeToDelete = spawnedNodes[position];
        Destroy(nodeToDelete);
        spawnedNodes.RemoveAt(position);

        yield return new WaitForSeconds(1.5f);

        // Step 6: Shift remaining nodes to the left
        yield return StartCoroutine(ShiftNodesLeftFromPosition(position));

        // Step 7: Update the tail position and other UI elements
        currentSpawnPosition += new Vector3(0f, 0f, 0.33f);
        UpdateTailPosition();
        UpdateSizeTexts();
        yield return new WaitForSeconds(1.5f);
        // Step 8: Destroy the temporary pointers
        Destroy(pointer);
        Destroy(previousPointer);
    }

    IEnumerator ShiftNodesLeftFromPosition(int position)
    {
        float shiftDistance = 0.33f;
        float moveSpeed = 5f; // Speed at which nodes will shift

        // Store the target positions for each node
        List<Vector3> targetPositions = new List<Vector3>();

        for (int i = position; i < spawnedNodes.Count; i++)
        {
            GameObject node = spawnedNodes[i];
            Vector3 newPosition = node.transform.position + new Vector3(0f, 0f, shiftDistance);
            targetPositions.Add(newPosition);
        }

        // Move all nodes towards their target positions simultaneously
        bool anyNodeMoving = true;
        while (anyNodeMoving)
        {
            anyNodeMoving = false; // Assume all nodes have reached their target positions initially

            for (int i = position; i < spawnedNodes.Count; i++)
            {
                GameObject node = spawnedNodes[i];
                Vector3 targetPosition = targetPositions[i - position];

                // Smoothly move the node towards its target position
                if (Vector3.Distance(node.transform.position, targetPosition) > 0.01f)
                {
                    node.transform.position = Vector3.Lerp(node.transform.position, targetPosition, Time.deltaTime * moveSpeed);
                    anyNodeMoving = true; // If any node is still moving, keep looping
                }
                else
                {
                    // Snap to the target position if close enough
                    node.transform.position = targetPosition;
                }
            }

            yield return null; // Wait until the next frame
        }

        UpdateTailPosition();
    }

    IEnumerator SlowSearchForValue()
    {
        foreach (GameObject node in spawnedNodes)
        {
            TextMeshProUGUI valueText = node.GetComponentInChildren<TextMeshProUGUI>();
            if (valueText != null)
            {
                int nodeValue;
                if (int.TryParse(valueText.text, out nodeValue))
                {
                    node.GetComponent<Renderer>().material.color = Color.yellow;
                    yield return new WaitForSeconds(1f); 

                    if (nodeValue == searchValue)
                    {
                        node.GetComponent<Renderer>().material.color = Color.cyan;
                        searchStatusText.text = "Node with value " + searchValue + " found.";
                        yield break;
                    }
                    else
                    {
                        node.GetComponent<Renderer>().material.color = Color.white;
                    }
                }
            }
        }

        searchStatusText.text = "Node with value " + searchValue + " not found.";
    }

    void UpdateSizeTexts()
    {
        desiredSizeText.text = "Desired Size: " + desiredSize;
        currentSizeText.text = "Current Size: " + spawnedNodes.Count;
    }

    void UpdateSearchValueText()
    {
        searchValueText.text = "Search Value: " + searchValue;
    }

    void UpdatePositionTextInsert()
    {
        positionTextInsert.text = "Insert Position: " + insertAtPosition;
    }

    void UpdatePositionTextDelete()
    {
        positionTextDelete.text = "Delete Position: " + insertAtPosition;
    }

    void UpdateTailPosition()
    {
        if (spawnedNodes.Count > 0)
        {
            GameObject tailNode = spawnedNodes[spawnedNodes.Count - 1];
            Vector3 tailNodePosition = Vector3.zero;  

            if (tailNode != null && tailNode.activeInHierarchy)
            {
                tailNodePosition = tailNode.transform.position;  
            }
            else
            {
                Debug.Log("Tail node is null or inactive");
            }

            Debug.Log("tailNodePosition: " + tailNodePosition);
            Vector3 tailTargetPosition = new Vector3(tailNodePosition.x, tailNodePosition.y - 0.22f, tailNodePosition.z);
            StartCoroutine(SmoothMovePointer(tailPointer, tailTargetPosition, 0.8f));
        }
        else
        {
            tailPointer.transform.position = new Vector3(0.644f, 0.6f, 6.4417f);
        }
    }

    void IncreaseSearchValue()
    {
        searchValue++;
        UpdateSearchValueText();
    }

    void DecreaseSearchValue()
    {
        searchValue--;
        UpdateSearchValueText();
    }

    void UpdatePointerPositions()
    {
        if (spawnedNodes.Count > 0)
        {
            GameObject headNode = spawnedNodes[0];
            Vector3 headTargetPosition = new Vector3(0.644f, 0.93f, 6.4417f) + new Vector3(0f, 0.33f, 0f); 

            StartCoroutine(SmoothMovePointer(headPointer, headTargetPosition, 0.8f));
        }
        else
        {
            headPointer.transform.position = new Vector3(0.644f, 1.26f, 6.4417f);
        }

        UpdateTailPosition();
    }


    IEnumerator SmoothMovePointer(GameObject pointer, Vector3 targetPosition, float duration)
    {
        float elapsedTime = 0f;
        Vector3 startingPosition = pointer.transform.position;

        while (elapsedTime < duration)
        {
            pointer.transform.position = Vector3.Lerp(startingPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        pointer.transform.position = targetPosition; 
    }


}