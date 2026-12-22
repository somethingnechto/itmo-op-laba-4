using Godot;
using System;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    //родительская нода
    private Node3D _parentNode;
    //текущая выбранная видимая цель
    public Node3D CurrentTarget { get; private set; }

    //луч для проверки прямой видимости (чтобы не видеть сквозь стены)
    [Export]
    private RayCast3D _lineOfSightRay;

    //список тел внутри зоны обнаружения
    private Godot.Collections.Array<Node3D> _detectedBodies = new Godot.Collections.Array<Node3D>();

    public override void _Ready()
    {
        _parentNode = GetParent<Node3D>();
        if (GetNodeOrNull<CollisionShape3D>("CollisionShape3D") != null)
        {
            BodyEntered += OnBodyEntered;
            BodyExited += OnBodyExited;

            Godot.Collections.Array<Node3D> overlappingBodies = GetOverlappingBodies();
            for (int i = 0; i < overlappingBodies.Count; i++)
            {
                OnBodyEntered(overlappingBodies[i]);
            }
        }
    }

    //добавляем в список только игрока или разрушаемые объекты (кроме самого себя)
    private void OnBodyEntered(Node3D body)
    {
        if (body == _parentNode) return;

        if (body is Player || body is IDamageable || body.GetParentOfType<IDamageable>() != null)
        {
            if (!_detectedBodies.Contains(body))
            {
                _detectedBodies.Add(body);
            }
        }
    }

    //убираем объект при выходе из зоны
    private void OnBodyExited(Node3D body)
    {
        _detectedBodies.Remove(body);
    }

    //проверяет линию обзора до кандидата через RayCast3D
    private bool HasLineOfSight(Node3D candidate)
    {
        if (_lineOfSightRay == null) return true;

        //направляем луч от позиции призрака к центру кандидата
        Vector3 targetPoint = candidate.GlobalPosition + Vector3.Up * 0.8f;
        _lineOfSightRay.TargetPosition = _lineOfSightRay.ToLocal(targetPoint);
        _lineOfSightRay.ForceRaycastUpdate();

        if (!_lineOfSightRay.IsColliding()) return true;

        Node collider = _lineOfSightRay.GetCollider() as Node;
        //если первый коллайдер на пути — сам кандидат или его дочерний узел, препятствий нет
        return collider == candidate || candidate.IsAncestorOf(collider);
    }

    //определяет видимую цель (приоритет у игрока, затем ближайший IDamageable)
    public override void _Process(double delta)
    {
        Player visiblePlayer = null;
        Node3D closestDamageable = null;
        float closestDist = float.MaxValue;

        for (int i = 0; i < _detectedBodies.Count; i++)
        {
            Node3D body = _detectedBodies[i];
            if (!IsInstanceValid(body)) continue;

            if (body is Player player)
            {
                //если игрок в укрытии или за стеной — не видим его
                if (player.IsHidden) continue;
                if (HasLineOfSight(player))
                {
                    visiblePlayer = player;
                }
            }
            else if (body is IDamageable)
            {
                if (!HasLineOfSight(body)) continue;
                float dist = GlobalPosition.DistanceTo(body.GlobalPosition);
                if (dist < closestDist)
                {
                    closestDist = dist;
                    closestDamageable = body;
                }
            }
        }

        CurrentTarget = visiblePlayer != null ? visiblePlayer : closestDamageable;
    }
}
