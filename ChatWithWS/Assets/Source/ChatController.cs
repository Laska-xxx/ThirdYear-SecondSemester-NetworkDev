using UnityEngine;

public class ChatController : MonoBehaviour
{
    [SerializeField] private WebSocketClient networkClient;
    [SerializeField] private ChatView chatView;
    [SerializeField] private string serverUrl = "ws://localhost:8080";

    [Header("Text colors")]
    [SerializeField] private Color youColor;
    [SerializeField] private Color otherColor;
    [SerializeField] private Color systemColor;

    private string _localClientId;

    private void Start()
    {
        _localClientId = System.Guid.NewGuid().ToString();

        networkClient.OnMessageReceived += HandleIncomingMessage;
        networkClient.OnConnected += () => Debug.Log("Успешно подключено к серверу чата!");
        networkClient.OnError += (err) => Debug.LogError($"Ошибка сети: {err}");

        chatView.OnSendRequested += HandleSendRequest;

        networkClient.Connect(serverUrl);
    }

    private async void HandleSendRequest(string rawText)
    {
        ChatMessage msg = new ChatMessage { senderId = _localClientId, text = rawText };
        string json = JsonUtility.ToJson(msg);

        chatView.ClearInput();
        await networkClient.SendAsync(json);
    }

    private void HandleIncomingMessage(string rawJson)
    {
        ChatMessage msg = JsonUtility.FromJson<ChatMessage>(rawJson);

        if (msg.senderId == "system")
        {
            string sysHex = ColorUtility.ToHtmlStringRGBA(systemColor);

            string systemMessage = $"<color=#{sysHex}><size={80}%>{msg.text}</size></color>";

            chatView.AppendMessage(systemMessage);
            return;
        }

        bool isMe = msg.senderId == _localClientId;

        string prefix = isMe ? "You" : "Other";
        Color targetColor = isMe ? youColor : otherColor;

        string hexColor = ColorUtility.ToHtmlStringRGBA(targetColor);
        string formattedMessage = $"<color=#{hexColor}>{prefix}: {msg.text}</color>";

        chatView.AppendMessage(formattedMessage);
    }
}
