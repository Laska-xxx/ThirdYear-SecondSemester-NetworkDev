const dgram = require('dgram');
const server = dgram.createSocket('udp4');

const PORT = 7777;
const TICK_RATE = 20;
const SPEED = 5;
const TIMEOUT_MS = 5000;

let players = {};


setInterval(() => {
    const dt = 1 / TICK_RATE;
    const now = Date.now();

    for (let id in players) 
    {
        let p = players[id];

        if (now - p.lastSeen > TIMEOUT_MS) 
        {
            console.log(`Player disconnected (Timeout): ${id}`);
            delete players[id];
            continue;
        }

        if (p.isDead) continue;

        p.x += p.inputX * SPEED * dt;
        p.z += p.inputZ * SPEED * dt;
    }

    const playerArray = Object.keys(players).map(id => 
    ({
        id: id,
        x: players[id].x,
        y: players[id].y,
        z: players[id].z,
        rotY: players[id].rotY,
        hp: players[id].hp,
        isDead: players[id].isDead
    }));

    const state = JSON.stringify({ players: playerArray });

    for (let id in players) 
    {
        server.send(state, players[id].port, players[id].address);
    }

}, 1000 / TICK_RATE);

server.on('message', (msg, rinfo) => 
{
    try 
    {
        const data = JSON.parse(msg.toString());
        const id = data.id;

        if (!id) return;

        if (data.type === 'join') 
        {
            players[id] = 
            {
                id: id,
                x: data.x || 0, 
                y: data.y || 1, 
                z: data.z || 0,
                rotY: data.rotY || 0,
                inputX: 0, inputZ: 0,
                hp: 3,
                isDead: false,
                address: rinfo.address,
                port: rinfo.port,
                lastSeen: Date.now()
            };

        console.log(`Player joined: ${id} at pos X:${data.x} Z:${data.z}`);
        return;
        }

        if (!players[id]) return;

        players[id].lastSeen = Date.now();

        if (data.type === 'input') 
        {
            if (!players[id].isDead) 
            {
                players[id].inputX = data.inputX;
                players[id].inputZ = data.inputZ;
                players[id].rotY = data.rotY;
            }
        }

        if (data.type === 'hit') 
        {
            const targetId = data.targetId;

            if (players[targetId] && !players[targetId].isDead) 
            {
                players[targetId].hp -= 1;

                console.log(`Player ${targetId} hit! HP: ${players[targetId].hp}`);
                
                if (players[targetId].hp <= 0) 
                {
                    players[targetId].hp = 0;
                    players[targetId].isDead = true;

                    console.log(`Player ${targetId} is dead.`);
                }
            }
        }

        if (data.type === 'restart') 
        {
            players[id].hp = 3;
            players[id].isDead = false;
            players[id].x = (Math.random() - 0.5) * 10;
            players[id].z = (Math.random() - 0.5) * 10;
        }

    } 
    catch (e) {}
    
});

server.bind(PORT, () => 
{
    console.log(`3D UDP Server running on port ${PORT}`);
});