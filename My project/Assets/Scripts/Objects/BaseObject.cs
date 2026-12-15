using System;
using UnityEngine;

public class BaseObject : MonoBehaviour
{
    public ObjectData objectData;
    public bool hasExited;

    private void OnEnable()
    {
        GameManager.Instance.onDayStart += AutoDestroy;
    }

    private void OnDisable()
    {
        GameManager.Instance.onDayStart -= AutoDestroy;
    }


    private void AutoDestroy()
    {
        Destroy(gameObject);
    }
}
