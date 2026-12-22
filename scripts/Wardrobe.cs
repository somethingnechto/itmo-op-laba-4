using Godot;
using System;

[GlobalClass]
public partial class Wardrobe : StaticBody3D, IHideable
{
    //точка внутри шкафа, куда перемещается игрок
    [Export]
    private Marker3D _hidePoint;
    //точка выхода перед шкафом
    [Export]
    private Marker3D _exitPoint;
    //UI слой с подсказкой клавиши выхода
    [Export]
    private CanvasLayer _exitHintLayer;

    //состояние занятости укрытия
    public bool IsOccupied { get; private set; } = false;
    //ссылка на спрятанного игрока
    private Player _hiddenPlayer;

    public override void _Ready()
    {
        if (_exitHintLayer != null)
        {
            _exitHintLayer.Visible = false;
        }
    }

    //при взаимодействии через IInteractable заходим в шкаф
    public void Interact()
    {
        //основной вход/выход вызывается через Enter/Exit из Player,
        //но метод нужен для соблюдения контракта IInteractable
    }

    //перемещает игрока внутрь шкафа и блокирует движение
    public void Enter(Player player)
    {
        if (IsOccupied || player == null) return;

        _hiddenPlayer = player;
        IsOccupied = true;
        player.IsLocked = true;
        player.IsHidden = true;

        if (_hidePoint != null)
        {
            player.GlobalPosition = _hidePoint.GlobalPosition;
            player.GlobalRotation = new Vector3(0, _hidePoint.GlobalRotation.Y, 0);
            Camera3D camera = player.GetNode<Camera3D>("Camera3D");
            if (camera != null)
            {
                camera.Rotation = Vector3.Zero;
            }
        }

        if (_exitHintLayer != null)
        {
            _exitHintLayer.Visible = true;
        }
    }

    //возвращает игрока в точку выхода и восстанавливает управление
    public void Exit(Player player)
    {
        if (!IsOccupied || player == null) return;

        if (_exitPoint != null)
        {
            player.GlobalPosition = _exitPoint.GlobalPosition;
            player.GlobalRotation = new Vector3(0, _exitPoint.GlobalRotation.Y, 0);
        }

        player.IsLocked = false;
        player.IsHidden = false;
        IsOccupied = false;
        _hiddenPlayer = null;

        if (_exitHintLayer != null)
        {
            _exitHintLayer.Visible = false;
        }
    }
}
