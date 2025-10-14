# Sleeper

**Sleeper** is a desktop application built with **Flet** and **FastAPI** that allows scheduling and controlling timers remotely via a synchronized web interface. It includes automatic **QR code generation** to easily connect the web client to the local server.

---

## Features

- **Desktop App**  
  Built with Flet, Sleeper works on Windows.

- **Web Client Integration**  
  Access the timer remotely through a local network web interface (`sleeper-web`) with automatic IP detection.

- **QR Code Support**  
  Generate a QR code that encodes the connection URL, allowing instant connection from mobile devices.

- **Remote Timer Control**  
  - Start, stop, and update timers from both the desktop app and web client.
  - Adjust timer using preset minutes or specific target times.

- **Synchronized Timer**  
  Real-time updates between desktop and web clients using WebSocket communication.

- **Timer Modes**  
  Supports multiple actions (e.g., shutdown, custom scripts) triggered when the timer ends.

- **User-Friendly Interface**  
  - Input fields for hours, minutes, and seconds with automatic synchronization.
  - Visual countdown display with warning indicators for remaining time.

- **Safe Shutdown Handling**  
  Handles WebSocket disconnections gracefully and prevents abrupt window closures without cleanup.

---

## Dependencies

Before running the app, make sure the following Python packages are installed (or use the provided `requirements.txt`):

- `flet>=0.28.3`
- `fastapi[standard]>=0.115.0`
- `uvicorn[standard]>=0.37.0`
- `websockets>=12.0`
- `qrcode[pil]>=7.4.2`
- `Pillow>=10.0.0`

---


## Installation

### 1. **Clone the repository:**

```
git clone https://github.com/EddyMontenegro77/Sleeper.git
cd Sleeper
```

### 2. **(Optional) Create a virtual environment:**
```
python -m venv .venv
```
### 3. **Activate Virtual environment**

**Windows:**
```
.venv\Scripts\activate
```

**Linux/macOS:**
```
source .venv/bin/activate
```
### 4. **Usage**

Use the installer o run the following command:
```
python src/main.py
```
- The desktop app will start along with the FastAPI web server.
- Scan the QR code or navigate to the URL shown to open the web client (sleeper-web) in a browser.
- Enter **ONLY** the remote IP and port (8000) in the server input if it is not done automatically and press "Connect". 
- Control the timer from either the desktop app or the web client. Changes are synchronized in real-time.

**Note:** The web client connects via your local IP. Ensure that your mobile device is on the same network.

### 5. **Build**

For building just run ```build.bat```. Make sure to have Visual Studio and "Desktop development with C++" workload installed and
turn on developer mode with ```start ms-settings:developers``` in Windows and check the box to enable it.

## Sleeper Interface
![Sleeper Desktop standard interface](https://i.imgur.com/NXDIXa2.png "Sleeper Interface")

## Sleeper Counting
![Sleeper Desktop counting 5 min](https://i.imgur.com/TlhBBKZ.png "Sleeper Counting")

## Sleeper Web Client (Local Remote Controller)
![Sleeper Web Client working as Remote Controller](https://i.imgur.com/9zRUjEx.png, "Sleeper Web Client working as Remote Controller")