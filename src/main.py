import flet as ft
from app.controls import Timer
import multiprocessing
import uvicorn
from API.server import app as fastapi_app
import time


def run_api_server():
    """Run FastAPI server in a separate process"""
    uvicorn.run(fastapi_app, host="0.0.0.0", port=8000, log_level="warning")


def main(page: ft.Page):
    page.title = "Sleeper"
    page.window.center()
    page.scroll = ft.ScrollMode.AUTO

    title = ft.Text(
        value="Sleeper",
        size=50,
        weight="bold"
    )

    # Wait a bit for API server to start
    time.sleep(2)

    timer = Timer(page)
    timer_control = timer.build()

    # Handle window close event
    async def on_window_close(e):
        """Clean up WebSocket connection on close"""
        if hasattr(timer, 'ws_client'):
            await timer.ws_client.disconnect()
        page.window_destroy()

    page.window_prevent_close = True
    page.on_window_event = lambda e: (
        page.run_task(on_window_close, e)
        if e.data == "close"
        else None
    )

    page.add(
        ft.Column(
            [
                title,
                timer_control
            ],
            horizontal_alignment=ft.CrossAxisAlignment.CENTER,
            spacing=5
        )
    )


if __name__ == "__main__":
    # Start API server in background process
    api_process = multiprocessing.Process(target=run_api_server, daemon=True)
    api_process.start()

    print("API Server started")
    print("Starting Desktop App...")

    try:
        # Start Flet app
        ft.app(target=main)
    finally:
        # Clean up API server when app closes
        print("Shutting down API Server...")
        api_process.terminate()
        api_process.join(timeout=3)
        if api_process.is_alive():
            api_process.kill()
        print("Shutdown complete")