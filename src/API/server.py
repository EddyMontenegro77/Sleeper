from fastapi import FastAPI, WebSocket
from starlette.middleware.cors import CORSMiddleware
import json
import uvicorn

from starlette.websockets import WebSocketDisconnect

app = FastAPI()

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

web_clients: set[WebSocket] = set()
desktop_client: WebSocket = None

current_timer_state = {
    "seconds": 0,
    "running": False,
    "mode": "shutdown"
}

@app.get("/")
async def root():
    return {
        "message": "Sleeper API",
        "desktop_connected": desktop_client is not None,
        "web_clients": len(web_clients)
    }

@app.websocket("/ws/desktop")
async def desktop_websocket(websocket: WebSocket):
    """
    Websocket endpoint for Desktop client
    Desktop client -> Server -> WebApp Client
    :param websocket:
    :return:
    """
    global desktop_client
    await websocket.accept()

    if desktop_client is not None:
        await websocket.send_json({
            "type": "error",
            "message": "Desktop client already connected"
        })
        await websocket.close()
        return

    desktop_client = websocket
    print("Desktop client connected")

    try:
        while True:
            data = await websocket.receive_text()
            message = json.loads(data)

            # Desktop sends timer updates
            if message.get("type") == "timer_update":
                current_timer_state["seconds"] = message.get("seconds", 0)
                current_timer_state["running"] = message.get("running", False)
                current_timer_state["mode"] = message.get("mode", "shutdown")

                # Broadcast to all webclients
                await broadcast_to_web_clients({
                    "type": "timer_update",
                    "seconds": current_timer_state,
                })
    except WebSocketDisconnect:
        print("Desktop client disconnected")
    finally:
        desktop_client = None

@app.websocket("/ws/web")
async def web(websocket: WebSocket):
    """
    Websocket endpoint for Web clients
    WebApp client -> Server -> Desktop client
    :param websocket:
    :return:
    """
    await websocket.accept()
    web_clients.add(websocket)
    print(f"Web client connected. Total: {len(web_clients)}")

    # Request for current timer state upon connection
    await websocket.send_json({
        "type": "timer_update",
        "data": current_timer_state
    })

    try:
        while True:
            data = await websocket.receive_text()
            message = json.loads(data)

            # Web client sends commands
            if desktop_client:
                command_type = message.get("type")

                if command_type == "set_timer":
                    seconds = message.get("seconds", 0)
                    mode = message.get("mode", "shutdown")

                    await desktop_client.send_json({
                        "type": "set_timer",
                        "seconds": seconds,
                        "mode": mode
                    })

                elif command_type == "start_timer":
                    await desktop_client.send_json({
                        "type": "start_timer"
                    })

                elif command_type == "stop_timer":
                    await desktop_client.send_json({
                        "type": "stop_timer"
                    })

                elif command_type == "shutdown":
                    mode = message.get("mode", "shutdown")
                    await desktop_client.send_json({
                        "type": "shutdown",
                        "mode": mode
                    })

                elif command_type == "adjust_timer":
                    minutes = message.get("minutes", 0)
                    await desktop_client.send_json({
                        "type": "adjust_timer",
                        "minutes": minutes
                    })

            else:
                await websocket.send_json({
                    "type": "error",
                    "message": "Desktop client not connected"
                })

    except WebSocketDisconnect:
        print(f"Web client disconnected. Total: {len(web_clients) - 1}")
    finally:
        web_clients.discard(websocket)

async def broadcast_to_web_clients(message: dict):
    disconnected = set()

    for client in web_clients:
        try:
            await client.send_json(message)
        except:
            disconnected.add(client)

    for client in disconnected:
        web_clients.discard(client)

@app.get("/status")
async def get_status():
    return {
        "desktop_connected": desktop_client is not None,
        "web_clients_count": len(web_clients),
        "timer_state": current_timer_state
    }


if __name__ == "__main__":
    uvicorn.run(app, host="0.0.0.0", port=8000)