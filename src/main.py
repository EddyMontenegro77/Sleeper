import flet as ft
import multiprocessing
import uvicorn
import time
from app.controls import Timer
from API.server import app as fastapi_app
from app.services.network_utilities import get_local_ip
from app.services.qr_utilities import generate_png_qr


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

    # Get IP and gen QR
    local_ip = get_local_ip()
    query_param = f"server={local_ip}:8000"
    url = f"http://{local_ip}:8000/sleeper-web?{query_param}"
    qr_data_uri = generate_png_qr(url)

    qr_container = ft.Column(
        [
            ft.Image(src="sleeper_web_QR.png", width=200, height=200),
            ft.TextButton(
                text=f"Open Web Client",
                url=url,
                url_target="_blank",
                style=ft.ButtonStyle(
                    color=ft.Colors.BLUE,
                    overlay_color=ft.Colors.BLUE_100,
                    padding=10,
                ),
            ),
        ],
        spacing=10,
        horizontal_alignment=ft.CrossAxisAlignment.CENTER,
    )

    main_row = ft.Row(
        [
            qr_container,
            timer_control
        ],
        alignment=ft.MainAxisAlignment.CENTER,
        vertical_alignment=ft.CrossAxisAlignment.CENTER,
        spacing=20
    )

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
        ft.Container(
            content=ft.Column(
                [
                    title,
                    main_row
                ],
                horizontal_alignment=ft.CrossAxisAlignment.CENTER,
                spacing=15
            ),
            alignment=ft.alignment.center,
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
        ft.app(target=main, assets_dir="assets")
    finally:
        # Clean up API server when app closes
        print("Shutting down API Server...")
        api_process.terminate()
        api_process.join(timeout=3)
        if api_process.is_alive():
            api_process.kill()
        print("Shutdown complete")