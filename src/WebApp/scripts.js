let ws = null

function connectToServer()
{
    const serverInput = document.getElementById('serverInput')
    const wsUrl = `ws://${serverInput}/ws/web`

    try
    {
        ws = new WebSocket(wsUrl);
        ws.onopen = () => {
            console.log('Connected to server');
            updateConnectionStatus(true)
        }

        ws.onmessage = (e) => {
            const data = JSON.parse(e.data)
            if (data.type === 'timer_update')
            {
                updateTimerDisplay(data.data.seconds)
                updateSetupTime(data.data.seconds)

                const modeRadio = document.querySelector(`input[value="${data.data.mode}"]`)
                if (modeRadio) modeRadio.checked = true

                updateTimerWarning(data)

            }
            else if (data.type === 'error')
            {
                alert(data.message)
            }
        }

        ws.onerror = (e) => {
            console.error('WebSocket Error: ', e)
            updateConnectionStatus(false)
        }

        ws.onclose = () => {
            console.log('Disconnected from server');
            updateConnectionStatus(false);
        }

    }
    catch (e){
        console.log('Failed to connect to server', e);
        alert('Failed to connect to server')
    }
}

function updateConnectionStatus(connected) {
    const statusEl = document.getElementById('connection-status');
    if (connected) {
        statusEl.textContent = 'Connected';
        statusEl.className = 'connected';
    }
    else
    {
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

function updateTimerWarning(data)
{
    const timerElement = document.getElementById('timer')
    const running = data.data.running
    const seconds = data.data.seconds
    const timerClassList = timerElement.classList

    if (running && seconds <= 60)
    {
        timerClassList.add("warningRed")
        if (timerClassList.contains("warningYellow"))
            timerClassList.remove("warningYellow")
    }
    else if (running && seconds <= 300)
    {
        timerClassList.add("warningYellow")
        if (timerClassList.contains("warningRed"))
            timerClassList.remove("warningRed")
    }
    else
    {
        if (timerClassList.contains("warningRed"))
            timerClassList.remove("warningRed")
        if (timerClassList.contains("warningYellow"))
            timerClassList.remove("warningYellow")
    }
}

function updateTimerDisplay(seconds)
{
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);
    const secs = seconds % 60;
    document.getElementById('timer').textContent = `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}:${String(secs).padStart(2, '0')}`
}

function updateTimer()
{
    const seconds = getSetup();
    const mode = getSelectedAction();

    sendMessage({
        type: 'set_timer',
        seconds: seconds,
        mode: mode
    });
}

// Update setup inputs
function updateSetupTime(seconds)
{
    const hoursInput = document.getElementById('hours')
    const minutesInput = document.getElementById('minutes')
    const secondInput = document.getElementById('seconds')

    const hours = Math.floor(seconds / 3600)
    const minutes = Math.floor((seconds % 3600) / 60)
    const secs = seconds % 60

    hoursInput.value = hours
    minutesInput.value = minutes
    secondInput.value = secs

}

function startTimer()
{
    sendMessage({ type: 'start_timer' });
}

function stopTimer()
{
    sendMessage({ type: 'stop_timer' });
}

function usePreset(minutes)
{
    updateSetupTime(minutes*60);
}

function adjustTimer(minutes)
{
    sendMessage({
        type: 'adjust_timer',
        minutes: minutes
    });
}

function getPickTime()
{
    const pickTimeInput = document.getElementById('pick-time')
    return pickTimeInput.value
}

function getSecondsUntilPickTime() {
    const pickTime = getPickTime()

    if (!pickTime) return null

    const now = new Date()

    const [pickHours, pickMinutes] = pickTime.split(':').map(Number)

    let target = new Date();
    target.setHours(pickHours, pickMinutes, 0, 0)

    // If target time passed : use tomorrow
    if (target <= now) {
        target.setDate(target.getDate() + 1)
    }

    // Difference of seconds
    return Math.floor((target - now) / 1000)
}

function pickTime()
{
    const secondsUntilPickTime = getSecondsUntilPickTime()
    updateSetupTime(secondsUntilPickTime);
}

function getSelectedAction()
{
    const actionRadios = document.getElementsByName('actions')
    const selected = Array.from(actionRadios).find(radio => radio.checked)
    return selected ? selected.value : 'shutdown'
}

function getSetup()
{
    const hours = parseInt(document.getElementById('hours').value) || 0
    const minutes = parseInt(document.getElementById('minutes').value) || 0
    const seconds = parseInt(document.getElementById('seconds').value) || 0

    return hours * 3600 + minutes * 60 + seconds;
}
