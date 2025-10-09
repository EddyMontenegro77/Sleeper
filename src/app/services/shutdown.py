import os
import platform

def handle_shutdown(mode="shutdown"):
    system = platform.system()
    try:
        if system == "Windows":
            if mode == "shutdown":
                os.system("shutdown /s /t 1")
            elif mode == "sleep":
                os.system("powershell.exe -Command \"Add-Type -AssemblyName System.Windows.Forms; [System.Windows.Forms.Application]::SetSuspendState('Suspend', $false, $false)\"")
            elif mode == "hibernate":
                os.system("rundll32.exe powrprof.dll,SetSuspendState 1,1,1")

        elif system == "Darwin":  # macOS
            if mode == "shutdown":
                os.system("osascript -e 'tell app \"System Events\" to shut down'")
            elif mode == "sleep":
                os.system("pmset sleepnow")
            elif mode == "hibernate":
                os.system("pmset hibernatemode 25 && pmset sleepnow")

        elif system == "Linux":
            if mode == "shutdown":
                os.system("shutdown -h now")
            elif mode == "sleep":
                os.system("systemctl suspend")
            elif mode == "hibernate":
                os.system("systemctl hibernate")
        else:
            print(f"Unsupported OS: {system}")

    except Exception as e:
        print(f"Error al ejecutar {mode}: {e}")