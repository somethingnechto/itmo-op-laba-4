using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D
{
    //гравитация
    private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    //скорость передвижения
    [Export]
    private float _speed = 5.0f;
    //чувствительность мыши
    [Export]
    private float _mouseSensitivity = 0.002f;
    //урон
    [Export]
    private float _damage = 25f;
    //общее количество записок для победы
    [Export]
    private int _totalNotes = 8;

    //массив для названий предметов в инвентаре
    [Export]
    private Godot.Collections.Array<string> _inventory = new Godot.Collections.Array<string>();

    //текст, отвечающий за отображение количества собранных записок
    [Export]
    private Label _itemsNumberLabel;
    //текст окончания игры (победа/поражение)
    [Export]
    private Label _endGameLabel;

    //флаг завершения игры
    private bool _isGameOver = false;

    //количество собранных записок
    private int _notesCount = 0;

    //флаг, отвечающий за возможность перемещения
    public bool IsLocked { get; set; } = false;
    //флаг, показывающий, спрятан ли игрок в укрытии
    public bool IsHidden { get; set; } = false;

    //текущее укрытие, в котором находится игрок
    private IHideable _currentHideable;

    //захватываем курсор экрана и обновляем UI
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;
        UpdateNotesUI();
        if (_endGameLabel != null)
        {
            _endGameLabel.Visible = false;
        }
    }

    //если возможно, движемся при нажатии соответствующих клавиш
    public override void _PhysicsProcess(double delta)
    {
        if (_isGameOver) return;
        Vector3 velocity = Velocity;
        velocity.Y -= _gravity * (float)delta;

        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * _speed;
        velocity.Z = movementDirection.Z * _speed;

        if (IsLocked) velocity = Vector3.Zero;

        Velocity = velocity;
        MoveAndSlide();
    }

    //предмет, который получает RayCast
    private Node _collider;
    //интерфейс взаимодействия, который мы находим кодом
    private IInteractable _interactable;
    //получаем предмет через RayCast и ищем у него или его родителей интерфейс взаимодействия
    public override void _Process(double delta)
    {
        if (_isGameOver) return;
        if (_currentHideable != null)
        {
            GetNode<Label>("CanvasLayer/CameraLabel").Text = "";
            return;
        }
        Label label = GetNode<Label>("CanvasLayer/CameraLabel");
        RayCast3D rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        rayCast.ForceRaycastUpdate();
        _collider = rayCast.GetCollider() as Node;

        if (_collider != null)
        {
            if (_collider is IInteractable a)
            {
                _interactable = a;
                label.Text = GetInteractHint(_interactable, _collider.Name);
            }
            else
            {
                _interactable = _collider.GetParentOfType<IInteractable>();
                if (_interactable != null) label.Text = GetInteractHint(_interactable, _collider.Name);
                else label.Text = "";
            }
        }
        else
        {
            _interactable = null;
            label.Text = "";
        }
    }

    //формирует подсказку в зависимости от интерфейса объекта
    private string GetInteractHint(IInteractable target, string objectName)
    {
        if (target is IDamageable && target is not (IReadable or ICollectible or Door))
        {
            return $"Press 'LMB' to hit {objectName}";
        }
        return $"Press 'E' to interact with {objectName}";
    }

    //реализуем взаимодействие с соответствующими интерфейсами при наведении на них и нажатии клавиш
    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseMotion mouseMotion && !IsLocked)
        {
            RotateY(-mouseMotion.Relative.X * _mouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * _mouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }
        if (@event.IsActionPressed("quit"))
        {
            GetTree().Quit();
        }
        if (_isGameOver) return;
        //если игрок уже в укрытии — выход по клавише interact (E)
        if (_currentHideable != null)
        {
            if (@event.IsActionPressed("interact"))
            {
                _currentHideable.Exit(this);
                _currentHideable = null;
            }
            return;
        }

        if (_interactable != null)
        {
            if (@event.IsActionPressed("interact"))
            {
                //если объект реализует IHideable — входим в него через интерфейс
                if (_interactable is IHideable hideable)
                {
                    hideable.Enter(this);
                    _currentHideable = hideable;
                    return;
                }

                if (_interactable is ICollectible c)
                {
                    c.Collected -= HandleItemCollected;
                    c.Collected += HandleItemCollected;
                }
                _interactable.Interact();
                if (_interactable is IReadable)
                {
                    IsLocked = !IsLocked;
                }
            }
            if (@event.IsActionPressed("attack") && !IsLocked)
            {
                if (_interactable is IDamageable d)
                {
                    d.ReceiveDamage(_damage);
                }
            }
        }
    }

    //при вызове действия подбора предмета помещаем в инвентарь и обновляем текст на экране
    private void HandleItemCollected(Node item)
    {
        if (item is ICollectible c)
        {
            c.Collected -= HandleItemCollected;
        }

        if (item is Note)
        {
            _notesCount++;
            UpdateNotesUI();
            if (_notesCount >= _totalNotes)
            {
                EndGame("Победа! Все записки собраны.");
            }
        }
        else
        {
            _inventory.Add(item.Name);
        }
    }

    //обновляет счётчик собранных записок на экране
    private void UpdateNotesUI()
    {
        if (_itemsNumberLabel != null)
        {
            _itemsNumberLabel.Text = $"{_notesCount}/{_totalNotes}";
        }
    }

    //завершает игру с выводом сообщения и закрывает приложение через 3 секунды
    public async void EndGame(string message)
    {
        if (_isGameOver) return;
        _isGameOver = true;
        if (_endGameLabel != null)
        {
            _endGameLabel.Text = message;
            _endGameLabel.Visible = true;
        }

        await ToSignal(GetTree().CreateTimer(3.0), SceneTreeTimer.SignalName.Timeout);
        GetTree().Quit();
    }
}
