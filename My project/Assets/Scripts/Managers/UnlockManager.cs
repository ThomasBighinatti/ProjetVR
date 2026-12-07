using UnityEngine;

public class UnlockManager : MonoBehaviour
{
    public void TryUnlockProduct(ObjectSpawner objectSpawner)
    {
        if (MoneyManager.Instance.IsMoneyAvailable(objectSpawner.priceToUnlock))
        {
            MoneyManager.Instance.RemoveMoney(objectSpawner.priceToUnlock);
            objectSpawner.isUnlocked = true;
        }
    }
}
