using Godot;
using System;

[GlobalClass]
public partial class Bed : StaticBody3D, IHideable
{
    //точка под кроватью
    [Export]
    private Marker3D _hidePoint;
    //точка выхода рядом с кроватью
    [Export]
    private Marker3D _exitPoint;
    //высота камеры игрока под кроватью
    [Export]
    private float _underBedCameraHeight = 0.25f;
    //наклон камеры по оси X (в градусах) под кроватью
    [Export]
    private float _underBedCameraPitchDeg = -5.0f;
    //UI слой с подсказкой клавиши выхода
    [Export]
    private CanvasLayer _exitHintLayer;

    public bool IsOccupied { get; private set; } = false;
    private float _defaultCameraHeight;

    public override void _Ready()
    {
        if (_exitHintLayer != null)
        {
            _exitHintLayer.Visible = false;
        }
    }

    public void Interact()
    {
    }

    //перемещает игрока под кровать и опускает камеру
    public void Enter(Player player)
    {
        if (IsOccupied || player == null) return;

        IsOccupied = true;
        player.IsLocked = true;
        player.IsHidden = true;

        if (_hidePoint != null)
        {
            player.GlobalPosition = _hidePoint.GlobalPosition;
            player.GlobalRotation = new Vector3(0, _hidePoint.GlobalRotation.Y, 0);
        }

        Camera3D camera = player.GetNode<Camera3D>("Camera3D");
        if (camera != null)
        {
            _defaultCameraHeight = camera.Position.Y;
            camera.Position = new Vector3(camera.Position.X, _underBedCameraHeight, camera.Position.Z);
            camera.Rotation = new Vector3(Mathf.DegToRad(_underBedCameraPitchDeg), 0, 0);
        }

        if (_exitHintLayer != null)
        {
            _exitHintLayer.Visible = true;
        }
    }

    //возвращает игрока из-под кровати и восстанавливает высоту камеры
    public void Exit(Player player)
    {
        if (!IsOccupied || player == null) return;

        Camera3D camera = player.GetNode<Camera3D>("Camera3D");
        if (camera != null)
        {
            camera.Position = new Vector3(camera.Position.X, _defaultCameraHeight, camera.Position.Z);
            camera.Rotation = Vector3.Zero;
        }

        if (_exitPoint != null)
        {
            player.GlobalPosition = _exitPoint.GlobalPosition;
            player.GlobalRotation = new Vector3(0, _exitPoint.GlobalRotation.Y, 0);
        }

        player.IsLocked = false;
        player.IsHidden = false;
        IsOccupied = false;

        if (_exitHintLayer != null)
        {
            _exitHintLayer.Visible = false;
        }
    }
}
