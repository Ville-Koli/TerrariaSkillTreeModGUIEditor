using System;
using System.Security.Cryptography;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class BranchRemovalPopup : MonoBehaviour
{
    [SerializeField] private UIDocument document;

    public UnityEvent events;

    private string amount = "";

    public void SetAmount(string amount)
    {
        this.amount = amount + "?";
    }

    public void Popup()
    {
        gameObject.SetActive(true);
    }


    public void OnEnable()
    {
        document.rootVisualElement.RegisterCallback<ClickEvent>(
            (e) =>
            {
                gameObject.SetActive(false);
            }
        );

        Button deletionButton = document.rootVisualElement.Q<Button>("delete");
        Button closeButton = document.rootVisualElement.Q<Button>("close");
        Label amountLabel = document.rootVisualElement.Q<Label>("amount");
        amountLabel.text = amount;

        deletionButton.RegisterCallback<ClickEvent>(
            (e) =>
            {
                events.Invoke();
            }
        );
        closeButton.RegisterCallback<ClickEvent>(
            (e) =>
            {
                gameObject.SetActive(false);
            }
        );
    }
}