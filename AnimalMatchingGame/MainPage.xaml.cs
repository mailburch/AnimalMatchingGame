namespace AnimalMatchingGame;

public partial class MainPage : ContentPage
{
    // Timer
    private IDispatcherTimer _timer;
    private double _elapsed;

    // Flip/match state
    private Label _first, _second;
    private bool _busy;

    // 8 pairs = 16 tiles
    private readonly string[] _baseEmojis =
    {
        "🐶","🐱","🐭","🐹","🐰","🦊","🐻","🐼"
    };

    public MainPage()
    {
        InitializeComponent();
        SetupTimer();
        SetupGame();
    }

    // --- Timer setup ---
    private void SetupTimer()
    {
        _timer = Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromMilliseconds(100);
        _timer.Tick += TimerTick; // if designer didn't offer, this works fine
    }

    private void TimerTick(object? sender, EventArgs e)
    {
        _elapsed += 0.1;
        timeLabel.Text = $"Time: {_elapsed:F1}";
    }

    // --- Game setup / reset ---
    private void SetupGame()
    {
        PlayAgainButton.IsVisible = false;
        _elapsed = 0;
        timeLabel.Text = "Time: 0.0";
        _first = null;
        _second = null;
        _busy = false;

        _timer?.Start();

        gameGrid.Children.Clear();

        // Make pairs and shuffle
        var list = new List<string>(_baseEmojis.Concat(_baseEmojis));
        var rnd = new Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rnd.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }

        // Build 4x4 grid of face-down tiles
        int idx = 0;
        for (int r = 0; r < 4; r++)
        {
            for (int c = 0; c < 4; c++)
            {
                var emoji = list[idx++];

                var lbl = new Label
                {
                    Text = "?",                      // face-down
                    FontSize = 48,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    BackgroundColor = Colors.LightGray,
                    TextColor = Colors.Black,
                    WidthRequest = 70,
                    HeightRequest = 70
                };

                // Store the real emoji here (string)
                lbl.AutomationId = emoji;

                Grid.SetRow(lbl, r);
                Grid.SetColumn(lbl, c);

                var tap = new TapGestureRecognizer();
                tap.Tapped += Label_Tapped;
                lbl.GestureRecognizers.Add(tap);

                gameGrid.Children.Add(lbl);
            }
        }
    }

    // --- Tap / flip logic ---
    private async void Label_Tapped(object? sender, TappedEventArgs e)
    {
        if (_busy) return;
        if (sender is not Label lbl) return;

        // If already revealed or already matched (no recognizers), ignore
        if (lbl.Text != "?") return;

        // Reveal: flip to show its stored emoji
        lbl.Text = lbl.AutomationId;

        if (_first is null)
        {
            _first = lbl;
            return;
        }

        if (_second is null && lbl != _first)
        {
            _second = lbl;
            _busy = true;

            if (_first.AutomationId == _second.AutomationId)
            {
                // Match: keep revealed, mark visually, and stop future taps
                _first.BackgroundColor = Colors.LightGreen;
                _second.BackgroundColor = Colors.LightGreen;
                _first.GestureRecognizers.Clear();
                _second.GestureRecognizers.Clear();
            }
            else
            {
                // Not a match: brief pause, flip both back down
                await Task.Delay(600);
                _first.Text = "?";
                _second.Text = "?";
            }

            _first = null;
            _second = null;
            _busy = false;

            if (AllMatched())
            {
                _timer.Stop();
                PlayAgainButton.IsVisible = true;
            }
        }
    }

    private bool AllMatched()
    {
        // All labels must be revealed (i.e., not "?")
        foreach (var child in gameGrid.Children)
        {
            if (child is Label lbl && lbl.Text == "?")
                return false;
        }
        return true;
    }

    // Button click (works even if designer didn't auto-generate)
    private void PlayAgainButton_Clicked(object sender, EventArgs e)
    {
        SetupGame();
    }
}
