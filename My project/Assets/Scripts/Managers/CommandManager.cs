using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class CommandManager : MonoBehaviour
{
    public static CommandManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(this);
        }
        instance = this; 
    }

    [SerializeField] private float waitForNextCommandTime = 1f;

    public List<ObjectData> listPossibleObjects;
    public TMP_Text commandText;

    private Command currentCommand;
    
    public void TryEndCommand()
    {
        if (GameManager.Instance.State != GameState.Playing)
        {
            return;
        }
        if (ValidateCommand())
        {
            MoneyManager.Instance.AddMoney(currentCommand.totalCommandprofit);
            commandText.text = "La commande est bonne !";
        }
        else
        {
            commandText.text = "Commande ratée...";
        }

        if (GameManager.Instance.State == GameState.Playing)
            StartCoroutine(WaitForNextCommand());
        else Debug.Log("Journée terminée");
        
    }

    private IEnumerator WaitForNextCommand()
    {
        yield return new WaitForSeconds(waitForNextCommandTime);
        commandText.text = "";
        CreateCommand();
    }

    public void CreateCommand()
    { 
        currentCommand = new Command(GenerateRandomCommand());
    }

    private List<ObjectData> GenerateRandomCommand()
    {
        List<ObjectData> listCommand = new List<ObjectData>();
        int taille = Random.Range(3, 6);
        for (int i = 0; i < taille; i++)
        {
            int randomObject = Random.Range(0, listPossibleObjects.Count);
            listCommand.Add(listPossibleObjects[randomObject]);
        }

        List<string> commandToDisplay = new List<string>();
        foreach (var objects in listCommand)
        {
            commandToDisplay.Add(objects.objectID);
        }
        UIManager.instance.UpdateCommandUI(commandToDisplay);
        return listCommand;
    }


    public bool ValidateCommand()
    {
        Carton currentCarton = CartonManager.Instance.currentBox.GetComponentInChildren<Carton>();
        Dictionary<string, int> commandInCarton = currentCarton.listObjectInCarton;
        Dictionary<string, int> commandToDo = currentCommand.objectsIDCount;

        if (!currentCarton.VerifySecurity())
        {
            Debug.Log("La sécurité n'est pas bonne");
            return false;
        }
        
        if (commandInCarton.Count != commandToDo.Count)
        {
            Debug.Log("Commande pas bonne");
            return false;
        }

        foreach (var objects in commandInCarton)
        {
            if (!commandToDo.TryGetValue(objects.Key, out int currentValue) || currentValue != objects.Value)
            {
                Debug.Log("Commande pas bonne");
                return false;
            }
        }
        
        Debug.Log("Commande bien éxécuté !");
        return true;
    }
}
