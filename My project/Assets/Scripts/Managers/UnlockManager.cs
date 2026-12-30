using UnityEngine;
using UnityEngine.UI;

public class UnlockManager : MonoBehaviour
{
    public void TryUnlockProduct(ObjectSpawner objectSpawner)
    {
        if (MoneyManager.Instance.IsMoneyAvailable(objectSpawner.priceToUnlock) && (objectSpawner.isUnlocked == false))
        {
            MoneyManager.Instance.RemoveMoney(objectSpawner.priceToUnlock);
            foreach (var spawner in objectSpawner.SecurityObjectSpawners)
            {
                spawner.isUnlocked = true;
            }
            objectSpawner.isUnlocked = true;
        }
    }
}
