import asyncio
from flet import Text
from ..services.timer_utils import calculate_hh_mm_ss


class CountDown(Text):
    def __init__(self, seconds):
        super().__init__(value="00:00:00", size=48, weight="bold")
        self.seconds = seconds
        self.running = False
        self.on_finish = None
        self.on_time_warning = None

    def will_unmount(self):
        self.running = False

    async def update_timer(self):
        if not self.running:
            return

        while self.seconds > 0 and self.running:
            self.value = calculate_hh_mm_ss(self.seconds)

            if self.on_time_warning:
                self.on_time_warning(self.seconds)

            self.update()
            await asyncio.sleep(1)
            self.seconds -= 1

        if self.running and self.seconds <= 0:
            self.value = "00:00:00"
            self.running = False
            self.update()

            if self.on_finish:
                self.on_finish()
