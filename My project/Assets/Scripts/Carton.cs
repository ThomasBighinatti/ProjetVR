using System;
using System.Collections.Generic;
using UnityEngine;
using Object = System.Object;

public class Carton : MonoBehaviour
{
    public enum state
    {
        Moving,
        Placing
    }

    public state currentState;

    private Dictionary<ObjectData.Type, int> listTypeObjectCommand = new Dictionary<ObjectData.Type, int>();
    private Dictionary<ObjectData.Type, int> listTypeObjectSecurity = new Dictionary<ObjectData.Type, int>();

    public Dictionary<string , int> listObjectInCarton = new Dictionary<string, int>();
    private List<GameObject> listRefObjectInCarton = new List<GameObject>();
    
    
    
    private void OnTriggerEnter(Collider other)
    {
        SellingObject sellingObject = other.GetComponent<SellingObject>();
        SecurityObject securityObject = other.GetComponent<SecurityObject>();

        
        if (sellingObject != null)
        {
            if (!listObjectInCarton.ContainsKey(sellingObject.objectData.objectID))
            {
                listObjectInCarton.Add(sellingObject.objectData.objectID, 0);
            }
            listObjectInCarton[sellingObject.objectData.objectID]++;
            foreach (var type in sellingObject.objectData.types)
            {
                if (!listTypeObjectCommand.ContainsKey(type))
                {
                    listTypeObjectCommand.Add(type, 0);
                }

                listTypeObjectCommand[type]++;
            }
            listRefObjectInCarton.Add(other.gameObject);

        }
        if (securityObject != null)
        {
            if (!listTypeObjectSecurity.ContainsKey(securityObject.objectData.types[0]))
            {
                listTypeObjectSecurity.Add(securityObject.objectData.types[0],0);
            }
            listTypeObjectSecurity[securityObject.objectData.types[0]]++;
            
            listRefObjectInCarton.Add(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        SellingObject sellingObject = other.GetComponent<SellingObject>();
        SecurityObject securityObject = other.GetComponent<SecurityObject>();

        
        if (sellingObject != null)
        {
            listObjectInCarton[sellingObject.objectData.objectID]--;
            if (listObjectInCarton[sellingObject.objectData.objectID] <= 0)
            {
                listObjectInCarton.Remove(sellingObject.objectData.objectID);
            }
            foreach (var type in sellingObject.objectData.types)
            {
                listTypeObjectCommand[type]--;
                if (listTypeObjectCommand[type] <= 0)
                {
                    listTypeObjectCommand.Remove(type);
                }
            }

            if (listRefObjectInCarton.Contains(other.gameObject))
            {
                listRefObjectInCarton.Remove(other.gameObject);
            }
            
        }
        if (securityObject != null)
        {
            listTypeObjectSecurity[securityObject.objectData.types[0]]--;
            if (listTypeObjectSecurity[securityObject.objectData.types[0]] <= 0)
            {
                listTypeObjectSecurity.Remove(securityObject.objectData.types[0]);
            }
            
            if (listRefObjectInCarton.Contains(other.gameObject))
            {
                listRefObjectInCarton.Remove(other.gameObject);
            }
        }
    }

    public bool VerifySecurity()
    {
        var commandKeys = new HashSet<ObjectData.Type>(listTypeObjectCommand.Keys);
        var securityKeys = new HashSet<ObjectData.Type>(listTypeObjectSecurity.Keys);

        return commandKeys.SetEquals(securityKeys);
    }

    public void RemoveObjectsFromCarton()
    {
        foreach (var objects in listRefObjectInCarton)
        {
           Destroy(objects); 
        }

        listRefObjectInCarton = new List<GameObject>();
        listObjectInCarton = new Dictionary<string, int>();
        listTypeObjectCommand = new Dictionary<ObjectData.Type, int>();
        listTypeObjectSecurity = new Dictionary<ObjectData.Type, int>();
    }
}