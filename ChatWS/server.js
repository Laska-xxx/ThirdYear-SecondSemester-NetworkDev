const WebSocket = require("ws");

const PORT = 8080;

const wss = new WebSocket.Server({port: PORT});

console.log(`Сервер запущен на порту ${PORT}`);

function broadcastSystemMessage(text) 
{
    const payload = JSON.stringify({ senderId: "system", text: text });
    wss.clients.forEach(function each(client) 
    {
        if (client.readyState === WebSocket.OPEN) 
        {
            client.send(payload);
        }
    });
}

wss.on("connection", function connection(ws) 
{
    console.log("Новый клиент подключился!");

    broadcastSystemMessage("Someone connected to this chat");

    ws.on('message', function incoming(data) {
        console.log('Получено сообщение: %s', data);
        
        wss.clients.forEach(function each(client) {
            if (client.readyState === WebSocket.OPEN) {
                client.send(data.toString());
            }
        });
    });

    ws.on("close", function close() 
    {
        console.log("Клиент отключился!");
        broadcastSystemMessage("Someone disconnected from this chat");
    });

    ws.on("error", (err) => console.error("WS error ", err));
});
