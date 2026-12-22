using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node
{
    //родительская нода
    protected CharacterBody3D _parentNode;
    //цель движения
    protected Node3D _target;
    //скорость движения
    [Export]
    protected float _speed = 3.0f;
    //исходная скорость движения
    private float _originalSpeed;
    //радиус остановки движения вблизи
    [Export]
    protected float _stopRadius = 0.8f;

    //таймер для временного изменения скорости
    private Timer _modifyTimer = new Timer();

    //позиция патрулирования, куда движется объект в случае отсутствия цели
    private Vector3 _fallbackPosition = Vector3.Zero;

    public override void _Ready()
    {
        if (GetParent() is CharacterBody3D p)
        {
            _parentNode = p;
        }
        _originalSpeed = _speed;
        _modifyTimer.Timeout += ReturnSpeed;
        _modifyTimer.OneShot = true;
        AddChild(_modifyTimer);
    }

    //возвращает объекту исходную скорость
    private void ReturnSpeed()
    {
        _speed = _originalSpeed;
    }

    //сеттер запасной позиции (точки патрулирования)
    public void SetFallbackPosition(Vector3 p)
    {
        _fallbackPosition = p;
    }

    //проверяет, дошёл ли объект до точки патрулирования
    public bool IsAtFallbackPosition()
    {
        if (_parentNode == null) return false;
        Vector3 flatDiff = new Vector3(
            _fallbackPosition.X - _parentNode.GlobalPosition.X,
            0,
            _fallbackPosition.Z - _parentNode.GlobalPosition.Z
        );
        return flatDiff.Length() <= _stopRadius;
    }

    //сеттер текущей цели
    public void SetTarget(Node3D target)
    {
        _target = target;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (_parentNode != null)
        {
            Move(_parentNode, _target);
        }
    }

    //двигаем родителя к цели, если ее нет - к точке патрулирования
    private void Move(CharacterBody3D p, Node3D t)
    {
        Vector3 targetPos = t != null ? t.GlobalPosition : _fallbackPosition;
        Vector3 diff = new Vector3(
            targetPos.X - p.GlobalPosition.X,
            0,
            targetPos.Z - p.GlobalPosition.Z
        );

        if (diff.Length() > _stopRadius)
        {
            Vector3 direction = diff.Normalized();
            p.Velocity = new Vector3(direction.X * _speed, 0, direction.Z * _speed);
            p.MoveAndSlide();
        }
        else
        {
            p.Velocity = Vector3.Zero;
        }
    }

    //позволяет на время изменить скорость компонента (используется для замедления)
    public void MultiplySpeed(float multiplier, float time)
    {
        _speed = _originalSpeed * multiplier;
        _modifyTimer.Start(time);
    }
}
