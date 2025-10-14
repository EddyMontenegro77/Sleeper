import flet as ft
import multiprocessing
import uvicorn
import time
import socket
import os
import sys
from app.controls import Timer
from API.server import app as fastapi_app
from app.services.network_utilities import get_local_ip
from app.services.qr_utilities import generate_qr_file


def run_api_server():
    """Run FastAPI server in a separate process"""
    if getattr(sys, 'frozen', False):
        sys.stdout = open(os.devnull, 'w')
        sys.stderr = open(os.devnull, 'w')
    uvicorn.run(fastapi_app, host="0.0.0.0", port=8000, log_level="warning")

def wait_for_server(host, port, timeout=5):
    start = time.time()
    while time.time() - start < timeout:
        try:
            with socket.create_connection((host, port), timeout=1):
                return True
        except OSError:
            time.sleep(0.1)
    return False

def main(page: ft.Page):
    page.title = "Sleeper"
    page.window.center()
    page.scroll = ft.ScrollMode.AUTO

    page.window.width = 1000
    page.window.height = 800
    page.window.min_width = 800
    page.window.min_height = 600
    page.window.resizable = True

    title = ft.Text(
        value="Sleeper",
        size=50,
        weight="bold"
    )

    timer = Timer(page)
    timer_control = timer.build()

    # Get IP and gen QR
    local_ip = get_local_ip()

    # Check if API is up
    if wait_for_server(local_ip, 8000):
        print("API Server ready")

    query_param = f"server={local_ip}:8000"
    url = f"http://{local_ip}:8000/sleeper-web?{query_param}"

    # Handle paths for both development and frozen exe
    if getattr(sys, 'frozen', False):
        # Running as compiled exe
        base_dir = sys._MEIPASS  # ← PyInstaller extracts files here
    else:
        # Running in normal Python
        base_dir = os.path.dirname(os.path.abspath(__file__))

    base_dir = os.path.dirname(os.path.abspath(__file__))
    assets_dir = os.path.join(base_dir, "assets")
    os.makedirs(assets_dir, exist_ok=True)
    qr_filename = os.path.join(assets_dir, "sleeper_web_QR.png")
    generate_qr_file(url, qr_filename)

    page.window.icon = os.path.join(assets_dir, "sleeper_icon.ico")

    qr_container = ft.Container(
        content=ft.Column(
            [
                ft.Text(
                    "Web Control",
                    size=20,
                    weight="bold",
                    color=ft.Colors.BLACK,
                    text_align=ft.TextAlign.CENTER
                ),
                ft.Container(
                    content=ft.Image(
                        src=qr_filename,
                        width=200,
                        height=200,
                        fit=ft.ImageFit.CONTAIN
                    ),
                    padding=10,
                    bgcolor=ft.Colors.WHITE,
                    border_radius=10,
                ),
                ft.ElevatedButton(
                    text="Open Web Client",
                    icon=ft.Icons.OPEN_IN_BROWSER,
                    url=url,
                    url_target="_blank",
                    height=50,
                    width=200,
                    style=ft.ButtonStyle(
                        text_style=ft.TextStyle(size=16, weight="bold")
                    ),
                ),
                ft.Text(
                    f"Remote URL: {local_ip}:8000/sleeper-web",
                    size=12,
                    color=ft.Colors.GREY_700,
                    text_align=ft.TextAlign.CENTER
                ),
            ],
            spacing=15,
            horizontal_alignment=ft.CrossAxisAlignment.CENTER,
        ),
        padding=20,
        border=ft.border.all(2, ft.Colors.BLUE_GREY_400),
        border_radius=15,
        bgcolor=ft.Colors.BLUE_GREY_50,
    )

    main_content = ft.ResponsiveRow(
        [
            ft.Container(
                content=qr_container,
                col={"sm": 12, "md": 4, "lg": 4},
                alignment=ft.alignment.center,
            ),
            ft.Container(
                content=timer_control,
                col={"sm": 12, "md": 8, "lg": 8},
                alignment=ft.alignment.center,
            ),
        ],
        alignment=ft.MainAxisAlignment.CENTER,
        vertical_alignment=ft.CrossAxisAlignment.START,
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
        ft.Column(
            [
                title,
                main_content
            ],
            horizontal_alignment=ft.CrossAxisAlignment.CENTER,
            spacing=20,
            scroll=ft.ScrollMode.AUTO,
        )
    )


if __name__ == "__main__":
    # Start API server in background process
    multiprocessing.freeze_support() # Required for Windows executable to prevent infinite loops

    if getattr(sys, 'frozen', False):
        if sys.stdout is None:
            sys.stdout = open(os.devnull, 'w')
        if sys.stderr is None:
            sys.stderr = open(os.devnull, 'w')

    api_process = multiprocessing.Process(target=run_api_server, daemon=True)
    api_process.start()

    print("API Server started")
    print("Starting Desktop App...")

    try:
        base_dir = os.path.dirname(os.path.abspath(__file__))
        assets_dir = os.path.join(base_dir, "assets")
        os.makedirs(assets_dir, exist_ok=True)

        # Start Flet App
        ft.app(target=main, assets_dir=assets_dir)
    finally:
        # Clean up API server when app closes
        print("Shutting down API Server...")
        api_process.terminate()
        api_process.join(timeout=3)
        if api_process.is_alive():
            api_process.kill()
        print("Shutdown complete")
