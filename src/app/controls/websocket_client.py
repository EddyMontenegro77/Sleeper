import asyncio
import json
import websockets
from websockets.exceptions import ConnectionClosed
from ..services import handle_shutdown

class WebSocketClient:
    def __init__(self, timer_instance, url ="ws://localhost:8000/ws/desktop"):
        self.timer_instance = timer_instance
        self.url = url
        self.websocket = None
        self.running = False

    async def connect(self):
        try:
            self.websocket = await websockets.connect(self.url)
            self.running = True
            print("Desktop client connected to server")
            return True
        except Exception as e:
            print(f"Failed to connect to server: {e}")
            return False

    async def send_timer_update(self):
        if self.running and self.websocket:
            try:
                await self.websocket.send(json.dumps({
                    "type": "timer_update",
                    "seconds": self.timer_instance.countdown.seconds,
                    "running": self.timer_instance.running,
                    "mode": self.timer_instance.shutdown_mode,
                }))
            except Exception as e:
                print(f"Failed to send timer update: {e}")

    async def listen_for_commands(self):
        while self.running:
            try:
                message = await self.websocket.recv()
                data = json.loads(message)
                await self.handle_command(data)
            except ConnectionClosed:
                print("Connection closed")
                self.running = False
                break
            except Exception as e:
                print(f"Failed to handle command: {e}")
                break

    async def handle_command(self, data):
        command_type = data.get("type")

        if command_type == "set_timer":
            seconds = data.get("seconds")
            mode = data.get("mode", "shutdown")

            self.timer_instance.set_time_from_seconds(seconds)
            self.timer_instance.shutdown_mode = mode
            self.timer_instance.action_radio.value = mode
            self.timer_instance.action_radio.update()

        elif command_type == "start_timer":
            if not self.timer_instance.running:
                self.timer_instance.start_timer()

        elif command_type == "stop_timer":
            if self.timer_instance.running:
                self.timer_instance.stop_timer()

        elif command_type == "shutdown":
            mode = data.get("mode", "shutdown")
            handle_shutdown(mode=mode)

        elif command_type == "adjust_timer":
            minutes = data.get("minutes", 0)
            self.timer_instance.adjust_running_timer(minutes)

    async def timer_update_loop(self):
        """Periodically send timer updates"""
        while self.running:
            await self.send_timer_update()
            await asyncio.sleep(1)

    async def run(self):
        """Main run loop"""
        if await self.connect():
            # Run both tasks concurrently
            await asyncio.gather(
                self.listen_for_commands(),
                self.timer_update_loop()
            )

    async def disconnect(self):
        """Disconnect from server"""
        self.running = False
        if self.websocket:
            await self.websocket.close()
            print("Disconnected from server")