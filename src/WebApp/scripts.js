document.addEventListener("DOMContentLoaded", () => {
    let ws = null;
    let lastKnownMode = null;

    const hoursInput = document.getElementById('hours');
    const minutesInput = document.getElementById('minutes');
    const secondsInput = document.getElementById('seconds');

    const params = new URLSearchParams(window.location.search);
    document.getElementById('server-input').value = params.get("server");

    document.getElementsByName('actions').forEach(radio => {
        radio.addEventListener('change', () => {
            lastKnownMode = radio.value;
            autoUpdateDesktop();
        });
    });


    [hoursInput, minutesInput, secondsInput].forEach(input => {
        input.addEventListener('input', autoUpdateDesktop);
    });

    window.connectToServer = function() {
        const serverInput = (document.getElementById('server-input')?.value.trim() || "localhost:8000");
        const wsUrl = `ws://${serverInput}/ws/web`;

        try {
            ws = new WebSocket(wsUrl);

            ws.onopen = () => {
                console.log('Connected to server');
                const connectBtn = document.getElementById('connect-btn');
                connectBtn.disabled = true;
                connectBtn.textContent = 'Connected';
                updateConnectionStatus(true);
            };

            ws.onmessage = (e) => {
                const data = JSON.parse(e.data);
                if (data.type === 'timer_update') {
                    updateTimerDisplay(data.data.seconds);

                    if (data.data.mode !== lastKnownMode) {
                        const modeRadio = document.querySelector(`input[value="${data.data.mode}"]`);
                        if (modeRadio && !modeRadio.checked) {
                            modeRadio.checked = true;
                            lastKnownMode = data.data.mode;
                        }
                    }

                    updateTimerWarning(data);
                } else if (data.type === 'error') {
                    alert(data.message);
                }
            };

            ws.onerror = (e) => {
                console.error('WebSocket Error:', e);
                updateConnectionStatus(false);
            };

            ws.onclose = () => {
                console.log('Disconnected from server');
                updateConnectionStatus(false);
            };

        } catch (e) {
            console.log('Failed to connect to server', e);
            alert('Failed to connect to server');
        }
    };

    window.startTimer = function() {
        sendMessage({ type: 'start_timer' });
    };

    window.stopTimer = function() {
        sendMessage({ type: 'stop_timer' });
        updateTimerDisplay(0)
    };

    window.updateTimer = function() {
        const seconds = getSetup();
        const mode = getSelectedAction();
        sendMessage({ type: 'set_timer', seconds: seconds, mode: mode });
    };

    window.usePreset = function(minutes) {
        updateSetupTime(minutes * 60);
    };

    window.adjustTimer = function(minutes) {
        sendMessage({ type: 'adjust_timer', minutes: minutes });
    };

    window.pickTime = function() {
        const secondsUntilPickTime = getSecondsUntilPickTime();
        updateSetupTime(secondsUntilPickTime);
    };

    function updateConnectionStatus(connected) {
        const statusEl = document.getElementById('connection-status');
        if (connected) {
            statusEl.textContent = 'Connected';
            statusEl.className = 'connected';
        } else {
            statusEl.textContent = 'Disconnected';
            statusEl.className = 'disconnected';
        }
    }

    function sendMessage(message) {
        if (ws && ws.readyState === WebSocket.OPEN) {
            ws.send(JSON.stringify(message));
        } else {
            alert('Not connected to server');
        }
    }

    function updateTimerWarning(data) {
        const timerElement = document.getElementById('timer');
        const running = data.data.running;
        const seconds = data.data.seconds;
        const timerClassList = timerElement.classList;

        if (running && seconds <= 60) {
            timerClassList.add("warningRed");
            timerClassList.remove("warningYellow");
        } else if (running && seconds <= 300) {
            timerClassList.add("warningYellow");
            timerClassList.remove("warningRed");
        } else {
            timerClassList.remove("warningRed");
            timerClassList.remove("warningYellow");
        }
    }

    function updateTimerDisplay(seconds) {
        let hours, minutes, secs;
        if (seconds > 0) {
            hours = Math.floor(seconds / 3600);
            minutes = Math.floor((seconds % 3600) / 60);
            secs = seconds % 60;
        }
        else{
            hours = 0
            minutes = 0
            secs = 0;
        }

        document.getElementById('timer').textContent =
            `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
    }

    function updateSetupTime(seconds) {
        document.getElementById('hours').value = Math.floor(seconds / 3600);
        document.getElementById('minutes').value = Math.floor((seconds % 3600) / 60);
        document.getElementById('seconds').value = seconds % 60;

        autoUpdateDesktop()
    }

    function autoUpdateDesktop() {
        const seconds = getSetup();
        const mode = getSelectedAction();
        sendMessage({ type: 'set_timer', seconds: seconds, mode: mode });
    }

    function getPickTime() {
        return document.getElementById('pick-time').value;
    }

    function getSecondsUntilPickTime() {
        const pickTime = getPickTime();
        if (!pickTime) return null;

        const now = new Date();
        const [pickHours, pickMinutes] = pickTime.split(':').map(Number);

        let target = new Date();
        target.setHours(pickHours, pickMinutes, 0, 0);
        if (target <= now) target.setDate(target.getDate() + 1);

        return Math.floor((target - now) / 1000);
    }

    function getSelectedAction() {
        const actionRadios = document.getElementsByName('actions');
        const selected = Array.from(actionRadios).find(radio => radio.checked);
        return selected ? selected.value : 'shutdown';
    }

    function getSetup() {
        const hours = parseInt(document.getElementById('hours').value) || 0;
        const minutes = parseInt(document.getElementById('minutes').value) || 0;
        const seconds = parseInt(document.getElementById('seconds').value) || 0;
        return hours * 3600 + minutes * 60 + seconds;
    }
});