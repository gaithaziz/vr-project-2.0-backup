using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QueueManager : MonoBehaviour
{
    public GameObject createGroupPanel, peekGroupPanel, enqueueGroupPanel, dequeueGroupPanel;
    public Button createRandomButton, decreaseSizeButton, increaseSizeButton, confirmCreateButton;
    public TextMeshProUGUI currentSizeText, desiredSizeText;
    public Button peekFrontButton, peekBackButton;
    public Button increaseEnqueueNodesButton, decreaseEnqueueNodesButton, confirmEnqueueButton;
    public TextMeshProUGUI enqueueNodesText;
    public Button increaseDequeueNodesButton, decreaseDequeueNodesButton, confirmDequeueButton, clearQueueButton;
    public TextMeshProUGUI dequeueNodesText;
    public Toggle createToggle, peekToggle, enqueueToggle, dequeueToggle;
    public GameObject blockPrefab;
    public GameObject newPrefab;
    public GameObject p;
    public GameObject frontPointerPrefab;  // Prefab for the front pointer
    public GameObject rearPointerPrefab;   // Prefab for the rear pointer

    private GameObject frontPointer;
    private GameObject rearPointer;
    private Queue<GameObject> queue = new Queue<GameObject>();
    private Vector3 spawnPosition = new Vector3(0.644f, 0.93f, 6.4417f);
    private int desiredSize = 0;
    private int currentSize = 0;
    private int enqueueNodes = 0;
    private int dequeueNodes = 0;
    private float operationDelay = 1.5f; // Delay between operations
    private float pointerHeight = 0.4f;  // Height of pointers above the queue
    private float pointerMoveSpeed = 2.0f; // Speed of pointer movement

    void Start()
    {
        // Pointer Initialization
        frontPointer = Instantiate(frontPointerPrefab);
        rearPointer = Instantiate(rearPointerPrefab);

        frontPointer.SetActive(false);
        rearPointer.SetActive(false);

        // Button Listeners
        createRandomButton.onClick.AddListener(CreateRandomQueue);
        decreaseSizeButton.onClick.AddListener(DecreaseSize);
        increaseSizeButton.onClick.AddListener(IncreaseSize);
        confirmCreateButton.onClick.AddListener(ConfirmCreate);
        peekFrontButton.onClick.AddListener(PeekFront);
        peekBackButton.onClick.AddListener(PeekBack);
        increaseEnqueueNodesButton.onClick.AddListener(IncreaseEnqueueNodes);
        decreaseEnqueueNodesButton.onClick.AddListener(DecreaseEnqueueNodes);
        confirmEnqueueButton.onClick.AddListener(() => StartCoroutine(EnqueueNodesWithDelay()));
        increaseDequeueNodesButton.onClick.AddListener(IncreaseDequeueNodes);
        decreaseDequeueNodesButton.onClick.AddListener(DecreaseDequeueNodes);
        confirmDequeueButton.onClick.AddListener(() => StartCoroutine(DequeueNode()));
        clearQueueButton.onClick.AddListener(ClearQueue);
        createToggle.onValueChanged.AddListener(ToggleCreateGroup);
        peekToggle.onValueChanged.AddListener(TogglePeekGroup);
        enqueueToggle.onValueChanged.AddListener(ToggleEnqueueGroup);
        dequeueToggle.onValueChanged.AddListener(ToggleDequeueGroup);

        HideAllGroups();
        UpdateSizeTexts();
        UpdateEnqueueNodesText();
        UpdateDequeueNodesText();
        InitializeToggles();
    }

    void HideAllGroups()
    {
        createGroupPanel.SetActive(false);
        peekGroupPanel.SetActive(false);
        enqueueGroupPanel.SetActive(false);
        dequeueGroupPanel.SetActive(false);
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

    void ToggleEnqueueGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            enqueueGroupPanel.SetActive(true);
            DeactivateOtherToggles(enqueueToggle);
        }
    }

    void ToggleDequeueGroup(bool isActive)
    {
        if (isActive)
        {
            HideAllGroups();
            dequeueGroupPanel.SetActive(true);
            DeactivateOtherToggles(dequeueToggle);
        }
    }

    void DeactivateOtherToggles(Toggle activeToggle)
    {
        if (createToggle != activeToggle) createToggle.isOn = false;
        if (peekToggle != activeToggle) peekToggle.isOn = false;
        if (enqueueToggle != activeToggle) enqueueToggle.isOn = false;
        if (dequeueToggle != activeToggle) dequeueToggle.isOn = false;
    }

    void InitializeToggles()
    {
        createToggle.isOn = false;
        peekToggle.isOn = false;
        enqueueToggle.isOn = false;
        dequeueToggle.isOn = false;
    }

    void CreateRandomQueue()
    {
        ClearQueue();
        desiredSize = Random.Range(1, 6);
        UpdateSizeTexts();
        StartCoroutine(CreateQueueWithDelay());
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
        if (desiredSize < 5)
        {
            desiredSize++;
            UpdateSizeTexts();
        }
    }

    void ConfirmCreate()
    {
        ClearQueue();
        StartCoroutine(CreateQueueWithDelay());
    }

    void PeekFront()
    {
        if (queue.Count > 0)
        {
            GameObject frontNode = queue.Peek();
            StartCoroutine(PeekNode(frontNode, Color.blue));
        }
    }

    void PeekBack()
    {
        if (queue.Count > 0)
        {
            GameObject backNode = queue.ToArray()[queue.Count - 1];
            StartCoroutine(PeekNode(backNode, Color.yellow));
        }
    }

    IEnumerator PeekNode(GameObject node, Color peekColor)
    {
        Color originalColor = node.GetComponent<Renderer>().material.color;

        node.GetComponent<Renderer>().material.color = peekColor;

        yield return new WaitForSeconds(2f);

        node.GetComponent<Renderer>().material.color = originalColor;
    }

    void IncreaseEnqueueNodes()
    {
        enqueueNodes++;
        UpdateEnqueueNodesText();
    }

    void DecreaseEnqueueNodes()
    {
        if (enqueueNodes > 0)
        {
            enqueueNodes--;
            UpdateEnqueueNodesText();
        }
    }

    IEnumerator EnqueueNodesWithDelay()
    {
        for (int i = 0; i < enqueueNodes; i++)
        {
            EnqueueNode1();
            yield return new WaitForSeconds(operationDelay);
        }
    }

    void EnqueueNode()
    {
        Quaternion rotation = Quaternion.identity;  

        Vector3 position = spawnPosition + Vector3.back * (currentSize * 0.33f); // Move along z-axis (negative direction)

        GameObject newNode = Instantiate(blockPrefab, position, rotation);

        int randomValue = Random.Range(0, 11);
        newNode.GetComponentInChildren<TextMeshProUGUI>().text = randomValue.ToString();

        queue.Enqueue(newNode);
        currentSize++;

        UpdatePointerPositions();
    }

    void EnqueueNode1()
    {
        Quaternion rotation = Quaternion.identity;  // No rotation applied
        Vector3 position = spawnPosition + new Vector3(0, -0.2f, -0.4f);   // Spawn at the original spawn position

        // Instantiate the new node
        GameObject newNode = Instantiate(blockPrefab, position, rotation);

        // Instantiate the helper object 0.33 units below the new node (y-axis)
        Vector3 helperPosition = position + new Vector3(0, 0.021f, -0.33f);
        GameObject enqueueHelper = Instantiate(newPrefab, helperPosition, Quaternion.identity);

        // Set random value for the node's display text
        int randomValue = Random.Range(0, 11);
        newNode.GetComponentInChildren<TextMeshProUGUI>().text = randomValue.ToString();
        // Start coroutine to move new node and helper to final position
        StartCoroutine(MoveEnqueueNode(newNode, enqueueHelper));

        // Enqueue the new node and update current size
        queue.Enqueue(newNode);
        currentSize++;
    }

    IEnumerator MoveEnqueueNode(GameObject newNode, GameObject enqueueHelper)
    {
        // Get the rear node position if the queue is not empty
        Vector3 targetPosition;
        if (queue.Count > 1)  // Check if there's more than one node
        {
            GameObject rearNode = queue.ToArray()[queue.Count - 1];  // Get the current rear node
            targetPosition = rearNode.transform.position + new Vector3(0, 0, -0.33f);  // Move to -0.33 z-axis
        }
        else
        {
            // If it's the first node, spawn at the default position
            targetPosition = spawnPosition;
        }

        yield return new WaitForSeconds(2f);  // Optional delay for better visualization

        // Correct the target position for the helper to always stay relative to the new node
        Vector3 initialHelperOffset = enqueueHelper.transform.position - newNode.transform.position;
        Vector3 targetHelperPosition = targetPosition + initialHelperOffset;

        float elapsedTime = 0f;
        float moveDuration = 1.5f;  // Duration for smooth animation

        // Smoothly move the new node and helper to their respective target positions
        while (elapsedTime < moveDuration)
        {
            float t = elapsedTime / moveDuration;
            newNode.transform.position = Vector3.Lerp(newNode.transform.position, targetPosition, t);
            enqueueHelper.transform.position = Vector3.Lerp(enqueueHelper.transform.position, targetHelperPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure objects reach their target positions
        newNode.transform.position = targetPosition;
        enqueueHelper.transform.position = targetHelperPosition;

        // Update the rear pointer to be below the new node
        UpdatePointerPositions();
        yield return new WaitForSeconds(1f);
        // Destroy the helper object after it reaches its destination
        Destroy(enqueueHelper);
    }


    void IncreaseDequeueNodes()
    {
        dequeueNodes++;
        UpdateDequeueNodesText();
    }

    void DecreaseDequeueNodes()
    {
        if (dequeueNodes > 0)
        {
            dequeueNodes--;
            UpdateDequeueNodesText();
        }
    }

    IEnumerator DequeueNodesWithDelay()
    {
        for (int i = 0; i < dequeueNodes; i++)
        {
            if (queue.Count > 0)
            {
                GameObject dequeuedNode = queue.Dequeue();
                Destroy(dequeuedNode);
                currentSize--;
                UpdateSizeTexts();
                UpdatePointerPositions(); // Update pointers whenever a node is dequeued
                yield return new WaitForSeconds(operationDelay);
            }
        }
    }
    IEnumerator DequeueNode()
    {
        if (queue.Count == 0)
        {
            yield break;  // Exit if the queue is empty
        }

        // Get the front node
        GameObject frontNode = queue.Dequeue();

        // Spawn the helper object 0.2 units along the positive z-axis from the front node
        Vector3 helperPosition = frontNode.transform.position + new Vector3(0, 0, 0.2f);
        GameObject dequeueHelper = Instantiate(p, helperPosition, Quaternion.identity);

        // Get the next front node position if available
        Vector3 nextFrontPosition = queue.Count > 0
            ? queue.Peek().transform.position + new Vector3(0, pointerHeight, 0)
            : dequeueHelper.transform.position;  // If no next node, helper position is used

        float elapsedTime = 0f;
        float moveDuration = 1.5f;  // Adjust duration for smooth animation

        // Smoothly move the front pointer to the next node position
        Vector3 initialPointerPosition = frontPointer.transform.position;
        while (elapsedTime < moveDuration)
        {
            float t = elapsedTime / moveDuration;
            frontPointer.transform.position = Vector3.Lerp(initialPointerPosition, nextFrontPosition, t);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure pointer reaches the next node position
        frontPointer.transform.position = nextFrontPosition;
        yield return new WaitForSeconds(2f);
        // Destroy the helper object and the dequeued front node
        Destroy(dequeueHelper);
        Destroy(frontNode);

        // Update the size and pointer positions
        currentSize--;
        UpdateSizeTexts();
        UpdatePointerPositions();
    }

    IEnumerator CreateQueueWithDelay()
    {
        for (int i = 0; i < desiredSize; i++)
        {
            EnqueueNode();
            yield return new WaitForSeconds(operationDelay);
        }
    }

    void ClearQueue()
    {
        if (queue.Count == 0) return;

        List<GameObject> nodesToDestroy = new List<GameObject>(queue);
        queue.Clear();

        foreach (GameObject node in nodesToDestroy)
        {
            Destroy(node);
        }

        currentSize = 0;
        UpdateSizeTexts();
        UpdatePointerPositions(); // Update pointers when the queue is cleared
    }

    void UpdatePointerPositions()
    {
        if (queue.Count > 0)
        {
            frontPointer.SetActive(true);
            rearPointer.SetActive(true);

            // Get positions of the front and rear nodes
            GameObject[] nodes = queue.ToArray();
            Vector3 frontNodePosition = nodes[0].transform.position; // Front node
            Vector3 rearNodePosition = nodes[nodes.Length - 1].transform.position; // Rear node

            // Set pointer positions directly above the front and rear nodes
            Vector3 frontPosition = new Vector3(frontNodePosition.x, frontNodePosition.y + pointerHeight, frontNodePosition.z);
            Vector3 rearPosition = new Vector3(rearNodePosition.x, rearNodePosition.y - pointerHeight, rearNodePosition.z);

            // Call coroutine to animate pointer movement
            StartCoroutine(SmoothMovePointers(frontPosition, rearPosition));
        }
        else
        {
            frontPointer.SetActive(false);
            rearPointer.SetActive(false);
        }
    }

    IEnumerator SmoothMovePointers(Vector3 frontPosition, Vector3 rearPosition)
    {
        // Define the speed of the pointer movement
        float pointerMoveSpeed = 5.0f; // Adjust this value to control the speed of the animation

        // Store initial positions of the pointers
        Vector3 initialFrontPosition = frontPointer.transform.position;
        Vector3 initialRearPosition = rearPointer.transform.position;

        // Calculate the time required for the animation
        float animationDuration = 0.5f; // Duration of the animation in seconds
        float elapsedTime = 0f;

        // Smoothly move the front pointer
        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / animationDuration);
            frontPointer.transform.position = Vector3.Lerp(initialFrontPosition, frontPosition, t);
            yield return null;
        }
        frontPointer.transform.position = frontPosition; // Ensure final position is set

        // Reset elapsed time for the rear pointer animation
        elapsedTime = 0f;

        // Smoothly move the rear pointer
        while (elapsedTime < animationDuration)
        {
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / animationDuration);
            rearPointer.transform.position = Vector3.Lerp(initialRearPosition, rearPosition, t);
            yield return null;
        }
        rearPointer.transform.position = rearPosition; // Ensure final position is set
    }


    void UpdateSizeTexts()
    {
        currentSizeText.text = "Current Size: " + currentSize;
        desiredSizeText.text = "Desired Size: " + desiredSize;
    }

    void UpdateEnqueueNodesText()
    {
        enqueueNodesText.text = "Number of Nodes to Enqueue: " + enqueueNodes;
    }

    void UpdateDequeueNodesText()
    {
        dequeueNodesText.text = "Number of Nodes to Dequeue: " + dequeueNodes;
    }
}
