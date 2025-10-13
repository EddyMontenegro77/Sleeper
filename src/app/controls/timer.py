from flet import (
    Column, Row, Text, TimePicker, ElevatedButton,
    CrossAxisAlignment, TextField, ButtonStyle, TextStyle, IconButton, Icons,
    MainAxisAlignment, Colors, Radio, RadioGroup
)
from flet.core.page import Page
from datetime import datetime, time as dt_time, timedelta
from .countdown import CountDown
from ..services import calculate_preset, get_hh_mm_ss, handle_shutdown
from .websocket_client import WebSocketClient


class Timer:
    def __init__(self, page: Page):
        self.page = page
        self.selected_time = None
        self.running = False
        self.shutdown_mode = "shutdown"

        self.countdown = CountDown(0)
        self.countdown.on_time_warning = self.handle_time_warning
        self.countdown.on_finish = self.handle_timer_finish

        self.time_picker = TimePicker(
            confirm_text="Accept",
            cancel_text="Cancel",
            help_text="Pick the time you want the device to turn off",
            on_change=self.handle_time_pick,
        )

        # Open TimePicker
        self.time_button = ElevatedButton(
            "Pick time",
            icon=Icons.ACCESS_TIME,
            height=60,
            width=200,
            style=ButtonStyle(
                text_style=TextStyle(size=18, weight="bold")
            ),
            on_click=lambda _: page.open(self.time_picker),
        )

        # TextFields for hours, minutes, seconds
        self.hours_input = TextField(
            value="00",
            text_align="center",
            width=80,
            height=60,
            text_size=24,
            max_length=2,
            keyboard_type="number",
            hint_text="HH",
            on_change=self.validate_number_input
        )

        self.minutes_input = TextField(
            value="00",
            text_align="center",
            width=80,
            height=60,
            text_size=24,
            max_length=2,
            keyboard_type="number",
            hint_text="MM",
            on_change=self.validate_number_input
        )

        self.seconds_input = TextField(
            value="00",
            text_align="center",
            width=80,
            height=60,
            text_size=24,
            max_length=2,
            keyboard_type="number",
            hint_text="SS",
            on_change=self.validate_number_input
        )

        # Time inputs row
        self.time_inputs_row = Row(
            [
                Column([self.hours_input, Text("Hours", size=12)],
                       horizontal_alignment=CrossAxisAlignment.CENTER),
                Text(":", size=30, weight="bold"),
                Column([self.minutes_input, Text("Minutes", size=12)],
                       horizontal_alignment=CrossAxisAlignment.CENTER),
                Text(":", size=30, weight="bold"),
                Column([self.seconds_input, Text("Seconds", size=12)],
                       horizontal_alignment=CrossAxisAlignment.CENTER),
            ],
            alignment=MainAxisAlignment.CENTER,
            spacing=10
        )

        # Adjusting time btns
        self.quick_adjust_buttons = Row(
            [
                ElevatedButton(
                    "10",
                    icon=Icons.REMOVE_CIRCLE,
                    on_click=lambda _: self.adjust_running_timer(-10),
                    bgcolor=Colors.RED_400,
                    color=Colors.WHITE,
                    height=40,
                    width=70
                ),
                ElevatedButton(
                    "5",
                    icon=Icons.REMOVE_CIRCLE,
                    on_click=lambda _: self.adjust_running_timer(-5),
                    bgcolor=Colors.ORANGE_400,
                    color=Colors.WHITE,
                    height=40,
                    width=70
                ),
                ElevatedButton(
                    "1",
                    icon=Icons.REMOVE_CIRCLE,
                    on_click=lambda _: self.adjust_running_timer(-1),
                    bgcolor=Colors.DEEP_ORANGE_400,
                    color=Colors.WHITE,
                    height=40,
                    width=70
                ),
                ElevatedButton(
                    "1",
                    icon=Icons.ADD_CIRCLE,
                    on_click=lambda _: self.adjust_running_timer(1),
                    bgcolor=Colors.LIGHT_GREEN_400,
                    color=Colors.WHITE,
                    height=40,
                    width=70
                ),
                ElevatedButton(
                    "5",
                    icon=Icons.ADD_CIRCLE,
                    on_click=lambda _: self.adjust_running_timer(5),
                    bgcolor=Colors.GREEN_400,
                    color=Colors.WHITE,
                    height=40,
                    width=70
                ),
                ElevatedButton(
                    "10",
                    icon=Icons.ADD_CIRCLE,
                    on_click=lambda _: self.adjust_running_timer(10),
                    bgcolor=Colors.GREEN_600,
                    color=Colors.WHITE,
                    height=40,
                    width=70
                ),
            ],
            alignment=MainAxisAlignment.CENTER,
            spacing=5,
            visible=False  # Oculto por defecto
        )

        # Circular btn Start/Stop (toggle)
        self.start_stop_button = IconButton(
            icon=Icons.PLAY_CIRCLE,
            icon_size=60,
            icon_color=Colors.GREEN,
            tooltip="Start",
            on_click=self.toggle_timer
        )

        self.presets = Row(
            spacing=10,
            alignment=MainAxisAlignment.CENTER
        )
        self.create_presets([5, 10, 30, 60])

        # Radio btns for shutdown mode
        self.action_radio = RadioGroup(
            content=Row(
                [
                    Radio(value="shutdown", label="Shutdown"),
                    Radio(value="sleep", label="Sleep"),
                    Radio(value="hibernate", label="Hibernate"),
                ],
                alignment=MainAxisAlignment.CENTER,
                spacing=10
            ),
            value="shutdown",
            on_change=self.change_shutdown_mode
        )

        self.ws_client = WebSocketClient(self)

        # Start WebSocket connection
        page.run_task(self.ws_client.run)

    def adjust_running_timer(self, minutes):
        if not self.running:
            return

        seconds_to_add = minutes * 60
        new_seconds = self.countdown.seconds + seconds_to_add


        # Not allowing negative times
        if new_seconds < 0:
            new_seconds = 10

        self.countdown.seconds = new_seconds

        if self.countdown.on_time_warning:
            self.countdown.on_time_warning(self.countdown.seconds)

    def change_shutdown_mode(self, e):
        self.shutdown_mode = e.control.value

    def handle_time_warning(self, seconds_remaining):
        if seconds_remaining <= 60:
            self.countdown.color = Colors.RED
        elif seconds_remaining <= 300:
            self.countdown.color = Colors.YELLOW
        else:
            self.countdown.color = None

        self.countdown.update()

    def handle_timer_finish(self):
        self.stop_timer()
        handle_shutdown(mode=self.shutdown_mode)

    def validate_number_input(self, e):
        value = e.control.value
        filtered = ''.join(c for c in value if c.isdigit())

        # Limit values depending the field
        if e.control == self.hours_input:
            if filtered and int(filtered) > 23:
                filtered = "23"
        elif e.control in [self.minutes_input, self.seconds_input]:
            if filtered and int(filtered) > 59:
                filtered = "59"

        e.control.value = filtered
        e.control.update()

    def create_presets(self, minutes_list):
        self.presets.controls.clear()
        for m in minutes_list:
            btn = ElevatedButton(
                f"{m} min",
                on_click=lambda e, minutes=m: self.set_preset(minutes)
            )
            self.presets.controls.append(btn)

    def set_preset(self, minutes):
        hours, mins = calculate_preset(minutes)

        self.hours_input.value = hours
        self.minutes_input.value = mins
        self.seconds_input.value = "00"

        self.hours_input.update()
        self.minutes_input.update()
        self.seconds_input.update()

    def calculate_seconds_until_time(self, target_time):
        """
        Calculates remaining seconds until target time.
        If the time already passed it calculates it for tomorrow.

        Args:
            target_time

        Returns:
            int: seconds until target time.
        """
        now = datetime.now()

        target_datetime = datetime.combine(now.date(), target_time)

        # If target time passed
        if target_datetime <= now:
            target_datetime += timedelta(days=1)

        time_difference = target_datetime - now
        seconds_until = int(time_difference.total_seconds())

        return seconds_until

    def set_time_from_seconds(self, total_seconds):
        hours, minutes, seconds = get_hh_mm_ss(total_seconds)

        self.hours_input.value = hours
        self.minutes_input.value = minutes
        self.seconds_input.value = seconds

        self.hours_input.update()
        self.minutes_input.update()
        self.seconds_input.update()

    def toggle_timer(self, e):
        if not self.running:
            self.start_timer()
        else:
            self.stop_timer()

    def start_timer(self):
        try:
            hours = int(self.hours_input.value or 0)
            minutes = int(self.minutes_input.value or 0)
            seconds = int(self.seconds_input.value or 0)

            total_seconds = hours * 3600 + minutes * 60 + seconds

            # Do nothing if time is 0 at initializing
            if total_seconds <= 0:
                return

            self.countdown.seconds = total_seconds
            self.countdown.running = True

            self.start_stop_button.icon = Icons.STOP_CIRCLE
            self.start_stop_button.icon_color = Colors.RED
            self.start_stop_button.tooltip = "Stop"
            self.start_stop_button.update()

            self.hours_input.disabled = True
            self.minutes_input.disabled = True
            self.seconds_input.disabled = True
            self.hours_input.update()
            self.minutes_input.update()
            self.seconds_input.update()

            # Mostrar botones de ajuste rápido
            self.quick_adjust_buttons.visible = True
            self.quick_adjust_buttons.update()

            self.running = True

            self.page.run_task(self.countdown.update_timer)

        except ValueError:
            pass

    def stop_timer(self):
        self.countdown.running = False
        self.countdown.seconds = 0
        self.countdown.value = "00:00:00"
        self.countdown.color = None
        self.countdown.update()

        self.start_stop_button.icon = Icons.PLAY_CIRCLE
        self.start_stop_button.icon_color = Colors.GREEN
        self.start_stop_button.tooltip = "Start"
        self.start_stop_button.update()

        self.hours_input.disabled = False
        self.minutes_input.disabled = False
        self.seconds_input.disabled = False
        self.hours_input.update()
        self.minutes_input.update()
        self.seconds_input.update()

        self.quick_adjust_buttons.visible = False
        self.quick_adjust_buttons.update()

        self.running = False

    def handle_time_pick(self, e):
        self.selected_time = e.control.value

        if self.selected_time:
            seconds_until = self.calculate_seconds_until_time(self.selected_time)

            self.set_time_from_seconds(seconds_until)

            print(f"Time picked: {self.selected_time}")
            print(f"Seconds until that time: {seconds_until}")

    def build(self):
        return Column(
            [
                self.countdown,
                Text("Setup time:", size=16, weight="bold"),
                self.time_inputs_row,
                self.quick_adjust_buttons,
                self.start_stop_button,
                Text("Use a preset:", size=14),
                self.presets,
                Text("Set an specific hour:", size=14),
                self.time_button,
                self.time_picker,
                Text("Action when timer ends:", size=14, weight="bold"),
                self.action_radio,
            ],
            horizontal_alignment=CrossAxisAlignment.CENTER,
            spacing=15
        )
