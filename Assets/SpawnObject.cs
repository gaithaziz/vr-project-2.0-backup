using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class SpawnObject : MonoBehaviour
{

    public GameObject Object;
    public Vector3 SpawnLocation;
    public void SpawnIt()
    {

        Instantiate(Object, SpawnLocation, transform.rotation);
        Object.SetActive(true);
    }

    
}
