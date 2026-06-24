using System;
using System.Collections.Concurrent;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

public class WebSocketClient : MonoBehaviour
{
    public event Action<string> OnMessageReceived;
    public event Action OnConnected;
    public event Action<string> OnError;

    private ClientWebSocket _ws;
    private ConcurrentQueue<string> _receiveQueue = new ConcurrentQueue<string>();
    private CancellationTokenSource _cts;

    public bool IsConnected => _ws != null && _ws.State == WebSocketState.Open;

    public async void Connect(string url)
    {
        _ws = new ClientWebSocket();
        _cts = new CancellationTokenSource();

        try
        {
            await _ws.ConnectAsync(new Uri(url), _cts.Token);
            OnConnected?.Invoke();
            _ = ReceiveLoop();
        }
        catch (Exception e)
        {
            OnError?.Invoke(e.Message);
        }
    }

    private void Update()
    {
        while (_receiveQueue.TryDequeue(out string message))
        {
            OnMessageReceived?.Invoke(message);
        }
    }

    private async Task ReceiveLoop()
    {
        byte[] buffer = new byte[1024];
        while (_ws.State == WebSocketState.Open && !_cts.Token.IsCancellationRequested)
        {
            var result = await _ws.ReceiveAsync(new ArraySegment<byte>(buffer), _cts.Token);
            if (result.MessageType == WebSocketMessageType.Text)
            {
                string message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                _receiveQueue.Enqueue(message);
            }
        }
    }

    public async Task SendAsync(string message)
    {
        if (!IsConnected) return;

        byte[] bytes = Encoding.UTF8.GetBytes(message);
        await _ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, _cts.Token);
    }

    private async void OnDestroy()
    {
        _cts?.Cancel();
        if (IsConnected)
        {
            await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Scene close", CancellationToken.None);
        }
        _ws?.Dispose();
        _cts?.Dispose();
    }
}
