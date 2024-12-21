using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StackManager : MonoBehaviour
{
    public GameObject createGroupPanel, peekGroupPanel, pushGroupPanel, popGroupPanel;
    public Button createRandomButton, decreaseSizeButton, increaseSizeButton, confirmCreateButton;
    public TextMeshProUGUI currentSizeText, desiredSizeText;
    public Button peekButton;
    public Button increasePushNodesButton, decreasePushNodesButton, confirmPushButton;
    public TextMeshProUGUI pushNodesText;
    public Button increasePopNodesButton, decreasePopNodesButton, confirmPopButton, clearStackButton;
    public TextMeshProUGUI popNodesText;
    public Toggle createToggle, peekToggle, pushToggle, popToggle;
    public GameObject blockPrefab;
    public GameObject newPrefab;
    public GameObject p;
    public GameObject topPointerPrefab; // Top pointer prefab

    private GameObject topPointer;
    private Stack<GameObject> stack = new Stack<GameObject>();
    private Vector3 spawnPosition = new Vector3(0.189f, 0.989f, 5.895f);
    private int desiredSize = 0;
    private int currentSize = 0;
    private int pushNodes = 0;
    private int popNodes = 0;
    private float pointerLerpTime = 2.0f;  // Slower pointer movement animation
    private float operationDelay = 1.5f;   // Slower general operation delay
    private float pointerLerpTimer = 0f; // Timer for Lerp animation

    void Start()
    {
        // Check if topPointerPrefab is assigned
        if (topPointerPrefab == null)
        {
            Debug.LogError("Top Pointer Prefab is not assigned!");
        }

        // Instantiate and position the top pointer
        topPointer = Instantiate(topPointerPrefab, GetLeftOfSpawnPosition(), Quaternion.identity);
        topPointer.SetActive(false); // Hide it initially

        createRandomButton.onClick.AddListener(CreateRandomStack);
        decreaseSizeButton.onClick.AddListener(DecreaseSize);
        increaseSizeButton.onClick.AddListener(IncreaseSize);
        confirmCreateButton.onClick.AddListener(ConfirmCreate);
        peekButton.onClick.AddListener(Peek);
        increasePushNodesButton.onClick.AddListener(IncreasePushNodes);
        decreasePushNodesButton.onClick.AddListener(DecreasePushNodes);
        confirmPushButton.onClick.AddListener(() => StartCoroutine(PushNodesCoroutine()));
        increasePopNodesButton.onClick.AddListener(IncreasePopNodes);
        decreasePopNodesButton.onClick.AddListener(DecreasePopNodes);
        confirmPopButton.onClick.AddListener(() => StartCoroutine(PopNodesCoroutine()));
        clearStackButton.onClick.AddListener(() => StartCoroutine(ClearStackCoroutine()));
        createToggle.onValueChanged.AddListener(ToggleCreateGroup);
        peekToggle.onValueChanged.AddListener(TogglePeekGroup);
        pushToggle.onValueChanged.AddListener(TogglePushGroup);
        popToggle.onValueChanged.AddListener(TogglePopGroup);

        HideAllGroups();
        UpdateSizeTexts();
        UpdatePushNodesText();
        UpdatePopNodesText();
        InitializeToggles();
    }

    void Update()
    {
        // Update the top pointer position if needed
        if (topPointer != null && pointerLerpTimer < pointerLerpTime)
        {
            pointerLerpTimer += Time.deltaTime;
            float lerpFactor = pointerLerpTimer / pointerLerpTime;
            topPointer.transform.position = Vector3.Lerp(topPointer.transform.position, GetTopPointerPosition(), lerpFactor);
        }
    }

    void HideAllGroups()
    {
        createGroupPanel.SetActive(false);
        peekGroupPanel.SetActive(false);
        pushGroupPanel.SetActive(false);
        popGroupPanel.SetActive(false);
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

    void TogglePeekGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            peekGroupPanel.SetActive(true);
            DeactivateOtherToggles(peekToggle);
        }
    }

    void TogglePushGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            pushGroupPanel.SetActive(true);
            DeactivateOtherToggles(pushToggle);
        }
    }

    void TogglePopGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            popGroupPanel.SetActive(true);
            DeactivateOtherToggles(popToggle);
        }
    }

    void DeactivateOtherToggles(Toggle activeToggle)
    {
        if (createToggle != activeToggle) createToggle.isOn = false;
        if (peekToggle != activeToggle) peekToggle.isOn = false;
        if (pushToggle != activeToggle) pushToggle.isOn = false;
        if (popToggle != activeToggle) popToggle.isOn = false;
    }

    void InitializeToggles()
    {
        createToggle.isOn = false;
        peekToggle.isOn = false;
        pushToggle.isOn = false;
        popToggle.isOn = false;
    }

    void CreateRandomStack()
    {
        StartCoroutine(CreateRandomStackCoroutine());
    }

    IEnumerator CreateRandomStackCoroutine()
    {
        yield return StartCoroutine(ClearStackCoroutine()); // Ensure stack is cleared before creating
        desiredSize = Random.Range(1, 6);
        UpdateSizeTexts();

        for (int i = 0; i < desiredSize; i++)
        {
            Vector3 newPosition = spawnPosition + Vector3.up * (i * 0.33f); // Stack height logic
            GameObject newNode = CreateStackNode(newPosition); // Create node with a separate method
            stack.Push(newNode);
            currentSize++;
            UpdateSizeTexts();
            UpdatePointerPositions();
            yield return new WaitForSeconds(operationDelay); // Adjust this value for animation speed
        }

        UpdatePointerPositions(); // Update pointer positions after creating the stack
    }

    void DecreaseSize()
    {
        if (desiredSize > 0)
        {
            desiredSize--;
            UpdateSizeTexts();
        }
    }

    void IncreaseSize()
    {
        if (desiredSize < 5) // Assuming max size is 5
        {
            desiredSize++;
            UpdateSizeTexts();
        }
    }

    void ConfirmCreate()
    {
        StartCoroutine(ConfirmCreateCoroutine());
    }

    IEnumerator ConfirmCreateCoroutine()
    {
        yield return StartCoroutine(ClearStackCoroutine()); // Ensure stack is cleared before confirming

        // Use the same logic for node creation as in the CreateRandomStackCoroutine
        for (int i = 0; i < desiredSize; i++)
        {
            // Create the node at the correct position based on the index
            Vector3 newPosition = spawnPosition + Vector3.up * (i * 0.33f); // Stack height logic
            GameObject newNode = CreateStackNode(newPosition); // Create node with a separate method
            // Push the created node to the stack
            stack.Push(newNode);
            currentSize++;
            UpdateSizeTexts(); // Update the size text after each creation
            UpdatePointerPositions();
            yield return new WaitForSeconds(operationDelay); // Delay for the node creation animation
        }

        UpdatePointerPositions(); // Update pointer positions after creating the stack
    }

    void Peek()
    {
        if (stack.Count > 0)
        {
            GameObject peekedNode = stack.Peek();
            StartCoroutine(PeekCoroutine(peekedNode));
        }
    }

    IEnumerator PeekCoroutine(GameObject peekedNode)
    {
        Renderer renderer = peekedNode.GetComponent<Renderer>();
        Color originalColor = renderer.material.color;
        renderer.material.color = Color.yellow;
        yield return new WaitForSeconds(operationDelay * 1.5f); // Adjust the delay for the peek effect
        renderer.material.color = originalColor; // Reset color
    }


    void IncreasePushNodes()
    {
        pushNodes++;
        UpdatePushNodesText();
    }

    void DecreasePushNodes()
    {
        if (pushNodes > 0)
        {
            pushNodes--;
            UpdatePushNodesText();
        }
    }

    IEnumerator PushNodesCoroutine()
    {
        for (int i = 0; i < pushNodes; i++)
        {
            StartCoroutine(PushNode());
            yield return new WaitForSeconds(6f); 
        }
    }

    GameObject CreateStackNode(Vector3 position)
    {
        
        GameObject newNode = Instantiate(blockPrefab, position, Quaternion.Euler(90, 0, 0));
        int randomValue = Random.Range(0, 11); 
        newNode.GetComponentInChildren<TextMeshProUGUI>().text = randomValue.ToString();
        return newNode;
        spawnPosition = new Vector3(spawnPosition.x, spawnPosition.y + 0.33f, spawnPosition.z);
    }

    IEnumerator PushNode()
    {
        Vector3 newPosition = Vector3.zero;
        if (stack.Count > 0)
        {
            GameObject topNode = stack.Peek();
            newPosition = topNode.transform.position + new Vector3(0, 0.33f, -0.4f); // Move 0.33f up
        }
        else
        {
            newPosition = spawnPosition;
        }
        yield return new WaitForSeconds(1f); 

        // Create the new node at the calculated position
        GameObject newNode = CreateStackNode(newPosition);

        // Create the helper object near the new node (same logic as before)
        Vector3 helperPosition = newPosition + new Vector3(0, 0, -0.33f); // Helper to the right
        GameObject helperObject = Instantiate(newPrefab, helperPosition, Quaternion.identity);

        // Move both the new node and the helper object to their final positions smoothly
        StartCoroutine(MoveNodesCoroutine(newNode, helperObject));

        // Push the new node onto the stack
        stack.Push(newNode);
        currentSize++;

        // Update the size text
        UpdateSizeTexts();
    }

    IEnumerator MoveNodesCoroutine(GameObject newNode, GameObject helperObject)
    {
        // Wait for a small delay
        yield return new WaitForSeconds(1.5f); // Adjust the time for the desired delay
        GameObject topNode = stack.Peek();
        // Position to move both node and helper to the top position 0.33f above the current top node
        Vector3 targetPosition = topNode.transform.position + new Vector3(0, 0, 0.4f); // Move 0.33f up
        Vector3 targetHelperPosition = targetPosition + new Vector3(0f, 0f, -0.33f); // Keep 0.33f distance between them in the z-axis

        float timeElapsed = 0f;
        float moveDuration = 3f; // Duration of the movement

        // Smoothly move both the new node and the helper object to their target positions
        while (timeElapsed < moveDuration)
        {
            float lerpFactor = timeElapsed / moveDuration;
            newNode.transform.position = Vector3.Lerp(newNode.transform.position, targetPosition, lerpFactor);
            helperObject.transform.position = Vector3.Lerp(helperObject.transform.position, targetHelperPosition, lerpFactor);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        UpdatePointerPositions();

        // Ensure both objects are at their target positions
        newNode.transform.position = targetPosition;
        helperObject.transform.position = targetHelperPosition;
        yield return new WaitForSeconds(1.5f); // Adjust the time for the desired delay
        // Destroy the helper object after the movement is complete
        if (helperObject != null)
        {
            Destroy(helperObject);
        }

        // Update the top pointer position after the node and helper move
        pointerLerpTimer = 0f; // Reset Lerp timer for the pointer
    }



    void IncreasePopNodes()
    {
        popNodes++;
        UpdatePopNodesText();
    }

    void DecreasePopNodes()
    {
        if (popNodes > 0)
        {
            popNodes--;
            UpdatePopNodesText();
        }
    }

    IEnumerator PopNodesCoroutine()
    {
        for (int i = 0; i < popNodes; i++)
        {
            if (stack.Count > 0)
            {
                // Get the current top node and its position
                GameObject poppedNode = stack.Peek();
                Vector3 poppedNodePosition = poppedNode.transform.position;

                // Create the helper object at -0.33f on the z-axis from the top node's position
                Vector3 helperPosition = poppedNodePosition + new Vector3(0, 0, -0.33f);
                GameObject helperObject = Instantiate(p, helperPosition, Quaternion.identity);
                yield return new WaitForSeconds(1f);

                // Move the top pointer down to the previous node (or new position if it's the first pop)
                StartCoroutine(MoveTopPointerCoroutine(poppedNode));

                // Wait for the pointer movement to complete
                yield return new WaitForSeconds(4f);

                // Destroy the helper object and the old top node
                Destroy(helperObject);
                poppedNode = stack.Pop(); // Pop the node from the stack
                Destroy(poppedNode);
                currentSize--;

                // Update the size text
                UpdateSizeTexts();

                // Wait for a short delay before continuing to the next pop operation
                yield return new WaitForSeconds(operationDelay);

                // Update pointers after popping
                UpdatePointerPositions();
            }
        }
    }

    IEnumerator MoveTopPointerCoroutine(GameObject poppedNode)
    {
        Vector3 originalPosition = topPointer.transform.position;
        Vector3 targetPosition = poppedNode.transform.position + new Vector3(0, -0.33f, 0.5f); // Move pointer to the previous node (up the z-axis)
        float time = 0f;
        while (time < pointerLerpTime)
        {
            topPointer.transform.position = Vector3.Lerp(originalPosition, targetPosition, time / pointerLerpTime);
            time += Time.deltaTime;
            yield return null;
        }
        topPointer.transform.position = targetPosition;
    }


    IEnumerator ClearStackCoroutine()
    {
        while (stack.Count > 0)
        {
            GameObject node = stack.Pop();
            Destroy(node);
            currentSize--;
            UpdateSizeTexts();
            yield return new WaitForSeconds(operationDelay); // Adjust this value for animation speed
            UpdatePointerPositions(); // Update pointers after clearing each node
        }
    }

    void UpdatePointerPositions()
    {
        if (currentSize > 0)
        {
            // Update top pointer position to be on the left of the top node
            topPointer.SetActive(true);
            pointerLerpTimer = 0f; // Reset Lerp timer for smooth animation
        }
        else
        {
            // If the stack is empty, move top pointer to the left of the spawn position
            pointerLerpTimer = 0f; // Reset Lerp timer for smooth animation
        }
    }

    Vector3 GetTopPointerPosition()
    {
        if (stack.Count > 0)
        {
            GameObject topNode = stack.Peek();
            return topNode.transform.position + new Vector3(0, 0, 0.5f); // Left of the top node
        }
        else
        {
            return GetLeftOfSpawnPosition(); // Left of the spawn position when the stack is empty
        }
    }

    Vector3 GetLeftOfSpawnPosition()
    {
        return spawnPosition + new Vector3(0, 0, 0.5f); // Left of the spawn position
    }

    void UpdateSizeTexts()
    {
        currentSizeText.text = "Current Size: " + currentSize.ToString();
        desiredSizeText.text = "Desired Size: " + desiredSize.ToString();
    }

    void UpdatePushNodesText()
    {
        pushNodesText.text = "Push Nodes: " + pushNodes.ToString();
    }

    void UpdatePopNodesText()
    {
        popNodesText.text = "Pop Nodes: " + popNodes.ToString();
    }
}
