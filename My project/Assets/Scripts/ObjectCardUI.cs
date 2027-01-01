using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ObjectCardUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text profitText;
    [SerializeField] private TMP_Text typesText;

    public void Setup(ObjectData data)
    {
        nameText.text = data.objectID;
        priceText.text = $"Prix : {data.price}";
        profitText.text = $"Profit : {data.profit}";
        typesText.text = string.Join(", ", data.types);

        icon.sprite = data.icon;
        icon.enabled = data.icon != null;
    }
}