using System.Collections.Generic;
using UnityEngine;

public class ObjectCatalogUI : MonoBehaviour
{
    public static ObjectCatalogUI Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    [SerializeField] private List<ObjectData> objects;
    [SerializeField] private ObjectCardUI card;

    private int index;

    private void Start()
    {
        ShowCurrent();
    }

    public void ShowNext()
    {
        if (objects.Count == 0) return;

        index = (index + 1) % objects.Count;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        if (objects.Count > 0)
            card.Setup(objects[index]);
    }
}