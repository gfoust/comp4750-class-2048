using Godot;
using System;

public delegate void EventHandler(string message);

[Tool]
public partial class Tile : Node2D
{
    private static readonly Color[] colors = {
        Colors.Black,
        Colors.DarkBlue,
        Colors.DarkCyan,
        Colors.CadetBlue,
        Colors.SeaGreen,
        Colors.WebGreen,
        Colors.YellowGreen,
        Colors.DarkKhaki,
        Colors.Goldenrod,
        Colors.Orange,
        Colors.OrangeRed,
        Colors.DarkRed
    };

    private bool busy = false;

    private int power = 4;
    [Export]
    public int Power
    {
        get { return power; }
        set
        {
            power = value;
            updateTile();
        }
    }

    private ColorRect background;
    private Label number;

    public override void _Ready()
    {
        Power = 7;
        GD.Print(Power);

        background = GetNode<ColorRect>("Background");
        number = GetNode<Label>("Background/Number");

        updateTile();
    }

    public override void _Input(InputEvent @event)
    {
        if (busy) return;

        if (@event.IsActionPressed("ui_left"))
        {
            moveTile(0, Position.Y);
        }
        if (@event.IsActionPressed("ui_right"))
        {
            moveTile(360, Position.Y);
        }
        if (@event.IsActionPressed("ui_up"))
        {
            moveTile(Position.X, 0);
        }
        if (@event.IsActionPressed("ui_down"))
        {
            moveTile(Position.X, 360);
        }

    }

    private void moveTile(float x, float y)
    {
        busy = true;
        var tween = CreateTween();
        tween.TweenProperty(this, "position", new Vector2(x, y), 0.3333);
        tween.Finished += onMoveFinished;
    }

    private void onMoveFinished()
    {
        busy = false;
    }

    private void updateTile()
    {
        if (background != null)
        {
            background.Color = colors[power];
            number.Text = Math.Pow(2, power).ToString();
        }
    }
}
