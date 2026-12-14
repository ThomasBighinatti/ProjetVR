using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

public class ObjectSpawner : MonoBehaviour
{
    [SerializeField] private GameObject objectToSpawn;
    [SerializeField] private Transform posToSpawn;
    public List<ObjectSpawner> SecurityObjectSpawners;
    public int priceToUnlock;
    
    public bool isUnlocked = false;

    private void OnEnable()
    {
        GameManager.Instance.onDayStart += StartDay;
    }

    private void OnDisable()
    {
        GameManager.Instance.onDayStart -= StartDay;
    }

    private void StartDay()
    {
        if (isUnlocked)
        {
            if (!CommandManager.instance.listPossibleObjects.Contains(objectToSpawn.GetComponent<BaseObject>().objectData) && objectToSpawn.GetComponent<BaseObject>() is not SecurityObject)
            {
                CommandManager.instance.listPossibleObjects.Add(objectToSpawn.GetComponent<BaseObject>().objectData);
            }
            Instantiate(objectToSpawn, posToSpawn.position, Quaternion.identity);
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<BaseObject>() )
        {
            if (!other.GetComponent<BaseObject>().hasExited && other.GetComponent<BaseObject>().objectData == objectToSpawn.GetComponent<BaseObject>().objectData)
            {
                other.GetComponent<BaseObject>().hasExited = true;
                Instantiate(objectToSpawn, posToSpawn.position, Quaternion.identity);
                ObjectData dataRef = objectToSpawn.GetComponent<BaseObject>().objectData;
                MoneyManager.Instance.RemoveMoney(dataRef.price);
            }
        }
    }
}