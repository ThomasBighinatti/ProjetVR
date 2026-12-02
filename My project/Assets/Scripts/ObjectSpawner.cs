using System;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Transform posToSpawn;


    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<BaseObject>())
        {
            if (!other.GetComponent<BaseObject>().hasExited)
            {
                other.GetComponent<BaseObject>().hasExited = true;
                Instantiate(objectToSpawn, posToSpawn.position, Quaternion.identity);
                ObjectData dataRef = objectToSpawn.GetComponent<BaseObject>().objectData;
                MoneyManager.Instance.RemoveMoney(dataRef.price);
            }
                
        }
    }
}
