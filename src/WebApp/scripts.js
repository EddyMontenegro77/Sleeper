function updateTimer()
{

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

}

function stopTimer()
{

}

function usePreset(minutes)
{
    updateSetupTime(minutes*60);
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
    const val = selected ? selected.value : null
}

function getSetup()
{
    const hours = parseInt(document.getElementById('hours').value) || 0
    const minutes = parseInt(document.getElementById('minutes').value) || 0
    const seconds = parseInt(document.getElementById('seconds').value) || 0

    return hours * 3600 + minutes * 60 + seconds;
}