using System;
using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Transform posToSpawn;
    public int priceToUnlock;
    
    public bool isUnlocked = false;

    private void StartDay()
    {
        if (isUnlocked)
        {
            Instantiate(objectToSpawn, posToSpawn.position, Quaternion.identity);
        }
    }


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