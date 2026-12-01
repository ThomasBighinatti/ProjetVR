using System;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Transform posToSpawn;


    private void OnTriggerExit(Collider other)
    {
        Instantiate(objectToSpawn, posToSpawn.position, Quaternion.identity);
        ObjectData dataRef = objectToSpawn.GetComponent<ObjectData>();
        MoneyManager.Instance.RemoveMoney(dataRef.price);
    }
}
