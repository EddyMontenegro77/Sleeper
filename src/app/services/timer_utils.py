def calculate_hh_mm_ss(seconds):
    if seconds <= 0:
        return "00:00:00"
    else:
        hours = seconds // 3600
        remaining_seconds = seconds % 3600
        minutes = remaining_seconds // 60
        remaining_seconds = seconds % 60

        return "{:02d}:{:02d}:{:02d}".format(hours, minutes, remaining_seconds)

def calculate_preset(minutes):
    if minutes <= 0:
        return "00", "00", "00"
    hours = minutes // 60
    mins = minutes % 60
    return f"{hours:02d}", f"{mins:02d}"

def get_hh_mm_ss(seconds):
    if seconds <= 0:
        return "00", "00", "00"
    else:
        hours = seconds // 3600
        remaining_seconds = seconds % 3600
        minutes = remaining_seconds // 60
        remaining_seconds = seconds % 60

        return f"{hours:02d}", f"{minutes:02d}", f"{remaining_seconds:02d}"
