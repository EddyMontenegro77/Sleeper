using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using Sleeper.Application.Interfaces.Connection;
using Sleeper.Application.Interfaces.System;
using Sleeper.Domain.Entities.System;
using Sleeper.Domain.Enums.System;

namespace Sleeper;

public partial class MainWindow : Window
{
    private readonly ITaskSchedulerService _scheduler;
    private readonly string? _connectionUrl;

    public MainWindow(IConnectionService connection, ITaskSchedulerService scheduler)
    {
        InitializeComponent();
        Icon = (ImageSource)FindResource("SleeperIcon");
        _scheduler = scheduler;
        _connectionUrl = connection.GetConnectionUrl();
        DataContext = new { ConnectionUrl = _connectionUrl };
        OpenConnectionButton.IsEnabled = !string.IsNullOrWhiteSpace(_connectionUrl);
        ActionComboBox.ItemsSource = Enum.GetValues<SystemActionKind>();
        ActionComboBox.SelectedItem = SystemActionKind.Shutdown;
        RemainingTimeText.Text = FormatTime(_scheduler.GetRemainingTime());
        _scheduler.RemainingTimeChanged += OnRemainingTimeChanged;
        Closed += (_, _) => _scheduler.RemainingTimeChanged -= OnRemainingTimeChanged;
    }

    private void OnRemainingTimeChanged(TimeSpan remaining) =>
        Dispatcher.InvokeAsync(() =>
        {
            RemainingTimeText.Text = FormatTime(remaining);
            UpdateRunningControls();
        });

    private static string FormatTime(TimeSpan remaining)
    {
        var totalSeconds = Math.Max(0, (long)remaining.TotalSeconds);
        return $"{totalSeconds / 3600:00}:{totalSeconds % 3600 / 60:00}:{totalSeconds % 60:00}";
    }

    private void Schedule_Click(object sender, RoutedEventArgs e)
    {
        if (!TryGetDuration(out var seconds))
            return;

        if (ActionComboBox.SelectedItem is not SystemActionKind kind)
        {
            ShowError("Select a valid action.");
            return;
        }

        RunCommand(() => _scheduler.ScheduleTask(new SystemAction(kind), seconds), "Timer scheduled.");
    }

    private bool TryGetDuration(out long seconds)
    {
        seconds = 0;
        var selectedDate = TargetDatePicker.SelectedDate;
        var targetHours = TargetHoursTextBox.Text;
        var targetMinutes = TargetMinutesTextBox.Text;
        if (selectedDate is not null || targetHours.Length > 0 || targetMinutes.Length > 0)
        {
            var selectedTime = $"{targetHours}:{targetMinutes}";
            if (selectedDate is null
                || targetHours.Length != 2
                || targetMinutes.Length != 2
                || !TimeSpan.TryParseExact(selectedTime, @"hh\:mm", CultureInfo.InvariantCulture, out var timeOfDay))
            {
                ShowError("Select a target date and enter the time using the hour and minute fields (HH:MM).");
                return false;
            }

            var target = selectedDate.Value.Date.Add(timeOfDay);
            var remainingSeconds = (target - DateTime.Now).TotalSeconds;
            if (remainingSeconds <= 0 || remainingSeconds > 604800)
            {
                ShowError("The target date and time must be in the future and within 7 days.");
                return false;
            }

            seconds = (long)Math.Ceiling(remainingSeconds);
            var duration = TimeSpan.FromSeconds(seconds);
            HoursTextBox.Text = ((int)duration.TotalHours).ToString("00", CultureInfo.InvariantCulture);
            MinutesTextBox.Text = duration.Minutes.ToString("00", CultureInfo.InvariantCulture);
            SecondsTextBox.Text = duration.Seconds.ToString("00", CultureInfo.InvariantCulture);
            return true;
        }

        var durationText = string.Join(':',
            HoursTextBox.Text.PadLeft(2, '0'),
            MinutesTextBox.Text.PadLeft(2, '0'),
            SecondsTextBox.Text.PadLeft(2, '0'));
        if (TryParseDuration(durationText, out seconds))
            return true;

        ShowError("Enter a duration between 00:00:01 and 168:00:00 in HH:MM:SS format.");
        return false;
    }

    private void Pause_Click(object sender, RoutedEventArgs e) =>
        RunCommand(_scheduler.Pause, "Timer paused.");

    private void Resume_Click(object sender, RoutedEventArgs e) =>
        RunCommand(_scheduler.Resume, "Timer resumed.");

    private void Cancel_Click(object sender, RoutedEventArgs e) =>
        RunCommand(_scheduler.Cancel, "Timer cancelled.");

    private void Preset_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button
            && int.TryParse(button.Tag?.ToString(), NumberStyles.None, CultureInfo.InvariantCulture, out var seconds))
        {
            var duration = TimeSpan.FromSeconds(seconds);
            HoursTextBox.Text = ((int)duration.TotalHours).ToString("00", CultureInfo.InvariantCulture);
            MinutesTextBox.Text = duration.Minutes.ToString("00", CultureInfo.InvariantCulture);
            SecondsTextBox.Text = duration.Seconds.ToString("00", CultureInfo.InvariantCulture);
        }
    }

    private void Duration_PreviewTextInput(object sender, TextCompositionEventArgs e) =>
        e.Handled = e.Text.Any(character => !char.IsDigit(character));

    private void QuickAdjust_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button
            || !long.TryParse(button.Tag?.ToString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out var seconds))
        {
            ShowError("The timer adjustment is invalid.");
            return;
        }

        RunCommand(() => _scheduler.Adjust(seconds), "Timer adjusted.");
    }

    private static bool TryParseDuration(string? value, out long totalSeconds)
    {
        totalSeconds = 0;
        var parts = value?.Split(':');
        if (parts is not { Length: 3 }
            || parts[0].Length is < 2 or > 3
            || parts[1].Length != 2
            || parts[2].Length != 2
            || !int.TryParse(parts[0], NumberStyles.None, CultureInfo.InvariantCulture, out var hours)
            || !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out var minutes)
            || !int.TryParse(parts[2], NumberStyles.None, CultureInfo.InvariantCulture, out var seconds)
            || hours is < 0 or > 168
            || minutes is < 0 or > 59
            || seconds is < 0 or > 59)
        {
            return false;
        }

        totalSeconds = hours * 3600L + minutes * 60L + seconds;
        return totalSeconds is > 0 and <= 604800;
    }

    private void RunCommand(Action command, string successMessage)
    {
        try
        {
            command();
            StatusText.Text = successMessage;
            UpdateRunningControls();
        }
        catch (Exception ex)
        {
            ShowError(ex.Message);
        }
    }

    private void UpdateRunningControls() =>
        QuickAdjustmentsPanel.Visibility = _scheduler.IsRunning ? Visibility.Visible : Visibility.Collapsed;

    private void ShowError(string message)
    {
        StatusText.Text = message;
        MessageBox.Show(this, message, "Sleeper", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void OpenConnection_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_connectionUrl))
        {
            ShowError("The web controller URL is unavailable.");
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(_connectionUrl) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            ShowError($"Could not open the web controller: {ex.Message}");
        }
    }
}
