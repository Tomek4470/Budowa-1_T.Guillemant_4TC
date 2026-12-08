using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Threading;

namespace minutnik;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _timer;
    private bool _isWorkPhase = true;
    private bool _isRunning;
    private int _remainingSeconds;
    private int _elapsedSeconds;
    private int _completedCycles;
    private readonly List<string> _history = new();

    public MainWindow()
    {
        InitializeComponent();

        _remainingSeconds = GetDurationSeconds(isWorkPhase: true);
        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += OnTimerTick;

        WorkDurationInput.ValueChanged += (_, _) => OnDurationChanged(isWorkPhase: true);
        BreakDurationInput.ValueChanged += (_, _) => OnDurationChanged(isWorkPhase: false);
        UpdateDisplay();
    }

    private void StartPauseButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_isRunning)
        {
            _timer.Stop();
            _isRunning = false;
            StatusText.Text = "Minutnik wstrzymany.";
        }
        else
        {
            _isRunning = true;
            _timer.Start();
            StatusText.Text = _isWorkPhase
                ? "Praca w toku. Przerwa rozpocznie się sama."
                : "Przerwa w toku.";
        }

        StartPauseButton.Content = _isRunning ? "Pauza" : "Wznów";
    }

    private void ResetButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _timer.Stop();
        _isRunning = false;
        _isWorkPhase = true;
        _elapsedSeconds = 0;
        _remainingSeconds = GetDurationSeconds(isWorkPhase: true);
        _completedCycles = 0;
        StartPauseButton.Content = "Rozpocznij";
        StatusText.Text = "Gotowy do pracy.";
        UpdateDisplay();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _remainingSeconds--;
        _elapsedSeconds++;

        if (_remainingSeconds <= 0)
        {
            CompletePhase();
            return;
        }

        UpdateDisplay();
    }

    private void OnDurationChanged(bool isWorkPhase)
    {
        if (_isWorkPhase != isWorkPhase)
        {
            return;
        }

        _remainingSeconds = Math.Max(0, GetDurationSeconds(isWorkPhase) - _elapsedSeconds);
        if (_remainingSeconds == 0)
        {
            CompletePhase();
            return;
        }

        UpdateDisplay();
    }

    private void CompletePhase()
    {
        _elapsedSeconds = 0;

        if (_isWorkPhase)
        {
            _isWorkPhase = false;
            _remainingSeconds = GetDurationSeconds(isWorkPhase: false);
            StatusText.Text = "Przerwa rozpoczęła się automatycznie.";
        }
        else
        {
            _timer.Stop();
            _isRunning = false;
            _isWorkPhase = true;
            _completedCycles++;
            _history.Add($"{DateTime.Now:HH:mm} — cykl {_completedCycles}");
            HistoryList.ItemsSource = _history.ToArray();
            _remainingSeconds = GetDurationSeconds(isWorkPhase: true);
            StartPauseButton.Content = "Rozpocznij";
            StatusText.Text = "Cykl ukończony. Gotowy do pracy.";
        }

        UpdateDisplay();
    }

    private int GetDurationSeconds(bool isWorkPhase)
    {
        var minutes = isWorkPhase ? WorkDurationInput.Value : BreakDurationInput.Value;
        return (int)(minutes ?? (isWorkPhase ? 25 : 5)) * 60;
    }

    private void UpdateDisplay()
    {
        var minutes = _remainingSeconds / 60;
        var seconds = _remainingSeconds % 60;
        TimeText.Text = $"{minutes:00}:{seconds:00}";
        PhaseLabel.Text = _isWorkPhase ? "CZAS NA PRACĘ" : "CZAS NA PRZERWĘ";
        CycleCountText.Text = _completedCycles.ToString();
        CycleLabel.Text = GetCycleLabel(_completedCycles);
    }

    private static string GetCycleLabel(int count)
    {
        var lastTwoDigits = count % 100;
        if (lastTwoDigits is >= 12 and <= 14)
        {
            return "ukończonych cykli";
        }

        return (count % 10) switch
        {
            1 => "ukończony cykl",
            >= 2 and <= 4 => "ukończone cykle",
            _ => "ukończonych cykli"
        };
    }
}