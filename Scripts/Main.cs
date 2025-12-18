using Godot;

public partial class Main : Node2D
{
    private Control _pauseMenu;
    private Button _resumeButton;
    private Button _quitButton;

    public override void _Ready()
    {
        _pauseMenu = GetNode<Control>("CanvasLayer/PauseMenu");

        // NOTE: path updated to go through CenterContainer
        _resumeButton = _pauseMenu.GetNode<Button>("CenterContainer/Panel/VBoxContainer/ResumeButton");
        _quitButton   = _pauseMenu.GetNode<Button>("CenterContainer/Panel/VBoxContainer/QuitButton");

        // Connect button signals
        _resumeButton.Pressed += OnResumeButtonPressed;
        _quitButton.Pressed   += OnQuitButtonPressed;

        // Start with menu visible and game paused
        _pauseMenu.Visible = true;
        GetTree().Paused   = true;
    }

    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel")) // Esc
            TogglePauseMenu();
    }

    private void TogglePauseMenu()
    {
        bool willPause = !_pauseMenu.Visible;
        _pauseMenu.Visible = willPause;
        GetTree().Paused   = willPause;
    }

    private void OnResumeButtonPressed()
    {
        _pauseMenu.Visible = false;
        GetTree().Paused   = false;
    }

    private void OnQuitButtonPressed()
    {
        GetTree().Quit();
    }
}
