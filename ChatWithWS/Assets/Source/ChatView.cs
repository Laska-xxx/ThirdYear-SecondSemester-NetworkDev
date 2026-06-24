using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChatView : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputField;
    [SerializeField] private TextMeshProUGUI chatDisplay;
    [SerializeField] private Button sendButton;

    public event Action<string> OnSendRequested;

    private void Awake()
    {
        sendButton.onClick.AddListener(HandleSendClick);
    }

    public void AppendMessage(string formattedMessage)
    {
        chatDisplay.text += $"\n{formattedMessage}";
    }

    public void ClearInput()
    {
        inputField.text = string.Empty;
    }

    private void HandleSendClick()
    {
        if (!string.IsNullOrEmpty(inputField.text))
        {
            OnSendRequested?.Invoke(inputField.text);
        }
    }
}
