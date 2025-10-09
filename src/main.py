import flet as ft
from app.controls import Timer

def main(page: ft.Page):
    page.title = "Sleeper"
    page.window.center()
    page.scroll = ft.ScrollMode.AUTO

    title = ft.Text(
        value="Sleeper",
        size=50,
        weight="bold"
    )

    timer = Timer(page)
    timer_control = timer.build()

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

ft.app(target=main)
