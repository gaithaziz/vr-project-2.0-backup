using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    public Button linkedlist;
    public Button GameMode;
    public Button stack;
    public Button queue;
    public Canvas mainCanvas;
    public AudioSource audioSource1;
    public AudioSource audioSource2;
    public AudioSource audioSource3;
    public GameObject list;
    public GameObject node;
    public GameObject pointer;
    public GameObject newpointer;
    public GameObject head;
    public GameObject tail;
    public GameObject nulling;
    public GameObject stack1;
    public GameObject node1;
    public GameObject top1;
    public GameObject pointer1;
    public GameObject queue1;
    public GameObject front;
    public GameObject rear;
    public GameObject nullingy;



    void Start()
    {
        // Add listeners to the buttons
        linkedlist.onClick.AddListener(() => StartCoroutine(HandleButtonClick("linkedlist")));
        stack.onClick.AddListener(() => StartCoroutine(HandleButtonClick("stack")));
        queue.onClick.AddListener(() => StartCoroutine(HandleButtonClick("queue")));
        GameMode.onClick.AddListener(() => StartCoroutine(HandleButtonClick("Game mode omar 1")));
    }

    IEnumerator HandleButtonClick(string sceneName)
    {
        mainCanvas.enabled = false;

        // Step 2: Wait for a few seconds (for other operations)
        yield return new WaitForSeconds(1.5f); // Adjust the delay as needed
        if (sceneName == "linkedlist")
        {
            audioSource1.Play();

            yield return new WaitForSeconds(2.0f);
            GameObject listy = Instantiate(list, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(8.0f);
            Destroy(listy);
            yield return new WaitForSeconds(8.0f);
            GameObject nody = Instantiate(node, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(1.2f);
            GameObject pointy = Instantiate(pointer, new Vector3(0.744f, 0.93f, 6.3817f), Quaternion.identity);
            yield return new WaitForSeconds(4.0f);
            GameObject newy = Instantiate(newpointer, new Vector3(0.744f, 0.71f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(7.0f);
            Destroy(nody);
            Destroy(pointy);
            Destroy(newy);
            yield return new WaitForSeconds(1.0f);
            GameObject heady = Instantiate(head, new Vector3(0.744f, 1.23f, 6.2417f), Quaternion.identity);
            GameObject taily = Instantiate(tail, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(5.0f);
            Destroy(heady);
            Destroy(taily);
            yield return new WaitForSeconds(1.0f);
            GameObject nully = Instantiate(nulling, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(7.0f);
            Destroy(nully);
            yield return new WaitForSeconds(1.5f);
            GameObject listyy = Instantiate(list, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(12.0f);
            Destroy(listyy);
            // Wait for the audio to play before re-enabling the canvas or loading the scene
            //yield return new WaitForSeconds(audioSource.clip.length);


            // Step 3: Re-enable the canvas
            //mainCanvas.enabled = true;
        }
        else if (sceneName == "stack")
        {
            audioSource2.Play();

            GameObject stacky = Instantiate(stack1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(10.0f);
            Destroy(stacky);
            yield return new WaitForSeconds(6.0f);
            GameObject nody = Instantiate(node1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(1.2f);
            GameObject pointy = Instantiate(pointer1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.Euler(90f, 0f, 0f));
            yield return new WaitForSeconds(2.5f);
            GameObject newy = Instantiate(newpointer, new Vector3(0.744f, 0.71f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(3.0f);
            Destroy(nody);
            Destroy(pointy);
            Destroy(newy);
            GameObject topy = Instantiate(top1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(9.0f);
            Destroy(topy);
            GameObject stacky1 = Instantiate(stack1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(13.0f);
            Destroy(stacky1);
        }
        else if (sceneName == "queue")
        {
            audioSource3.Play();
            GameObject queuey = Instantiate(queue1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(10.0f);
            Destroy(queuey);
            yield return new WaitForSeconds(5.0f);
            GameObject nody = Instantiate(node, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(1.5f);
            GameObject pointy = Instantiate(pointer, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(3.5f);
            GameObject newy = Instantiate(newpointer, new Vector3(0.744f, 0.71f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(4.0f);
            Destroy(nody);
            Destroy(pointy);
            Destroy(newy);
            GameObject fronty = Instantiate(front, new Vector3(0.744f, 1.23f, 6.2417f), Quaternion.identity);
            GameObject reary = Instantiate(rear, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.Euler(-180f, 0f, 0f));
            yield return new WaitForSeconds(6.0f);
            Destroy(fronty);
            Destroy(reary);
            GameObject nully = Instantiate(nullingy, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(4.5f);
            Destroy(nully);
            GameObject queuey1 = Instantiate(queue1, new Vector3(0.744f, 0.93f, 6.4417f), Quaternion.identity);
            yield return new WaitForSeconds(12.0f);
            Destroy(queuey1);
        }
        LoadScene(sceneName);
    }

    void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
