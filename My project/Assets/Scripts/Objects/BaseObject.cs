using System;
using UnityEngine;

public class BaseObject : MonoBehaviour
{
    public ObjectData objectData;
    public bool hasExited;

    private void OnEnable()
    {
        GameManager.Instance.onDayEnd += AutoDestroy;
    }

    private void OnDisable()
    {
        GameManager.Instance.onDayEnd -= AutoDestroy;
    }


    private void AutoDestroy()
    {
        Destroy(gameObject);
    }
}
