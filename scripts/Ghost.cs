using Godot;
using System;

[GlobalClass]
public partial class Ghost : CharacterBody3D, IDamageable
{
    //компонент движения
    [Export]
    private MoveComponent _moveComponent;
    //компонент видимости
    [Export]
    private VisibilityComponent _visibilityComponent;
    //зона контакта/атаки вблизи
    [Export]
    private Area3D _attackArea;
    //меш призрака для управления параметром NoDepthTest
    [Export]
    private MeshInstance3D _meshInstance;

    //массив точек для случайного патрулирования (в 3D используем Marker3D)
    [Export]
    private Godot.Collections.Array<Marker3D> _patrolPoints = new Godot.Collections.Array<Marker3D>();

    //параметры замедления при получении урона
    [Export]
    private float _slowMultiplier = 0.4f;
    [Export]
    private float _slowDuration = 3.0f;

    //параметры атаки по разрушаемым предметам
    [Export]
    private float _damage = 25f;
    [Export]
    private float _attackCooldown = 1.5f;

    private float _attackTimer = 0f;
    private RandomNumberGenerator _rng = new RandomNumberGenerator();

    public override void _Ready()
    {
        _rng.Randomize();
        //на старте Призрак всегда видим сквозь стены
        SetAlwaysVisible();

        if (_attackArea != null)
        {
            _attackArea.BodyEntered += OnAttackAreaBodyEntered;
        }

        PickRandomPatrolPoint();
    }

    public override void _Process(double delta)
    {
        if (_visibilityComponent == null || _moveComponent == null) return;

        Node3D target = _visibilityComponent.CurrentTarget;
        _moveComponent.SetTarget(target);

        if (target != null)
        {
            //если цель — разрушаемый предмет (не игрок), бьём его по таймеру вблизи
            if (target is IDamageable damageable && target is not Player)
            {
                float dist = GlobalPosition.DistanceTo(target.GlobalPosition);
                if (dist <= 1.5f)
                {
                    _attackTimer -= (float)delta;
                    if (_attackTimer <= 0f)
                    {
                        damageable.ReceiveDamage(_damage);
                        _attackTimer = _attackCooldown;
                    }
                }
            }
        }
        else
        {
            //если целей нет — патрулируем случайные точки
            if (_moveComponent.IsAtFallbackPosition())
            {
                PickRandomPatrolPoint();
            }
        }
    }

    //выбирает случайную точку из массива маркеров и отправляет туда Призрака
    public void PickRandomPatrolPoint()
    {
        if (_patrolPoints == null || _patrolPoints.Count == 0 || _moveComponent == null) return;
        int index = _rng.RandiRange(0, _patrolPoints.Count - 1);
        if (_patrolPoints[index] != null)
        {
            _moveComponent.SetFallbackPosition(_patrolPoints[index].GlobalPosition);
        }
    }

    //при контакте с игроком вызывает поражение (если игрок не в укрытии)
    private void OnAttackAreaBodyEntered(Node3D body)
    {
        if (body is Player player && !player.IsHidden)
        {
            player.EndGame("Поражение! Вас поймал Призрак.");
        }
    }

    //реализация IDamageable: урон не убивает Призрака, а временно замедляет его
    public void ReceiveDamage(float d)
    {
        if (_moveComponent != null)
        {
            _moveComponent.MultiplySpeed(_slowMultiplier, _slowDuration);
        }
    }

    public void Die()
    {
        //Призрак бессмертен и переживает любое количество попаданий
    }

    //включает постоянную видимость сквозь стены (отключает проверку глубины)
    public void SetAlwaysVisible()
    {
        if (_meshInstance?.GetActiveMaterial(0) is StandardMaterial3D mat)
        {
            mat.NoDepthTest = true;
        }
    }

    //отключает видимость сквозь стены
    public void SetHidden()
    {
        if (_meshInstance?.GetActiveMaterial(0) is StandardMaterial3D mat)
        {
            mat.NoDepthTest = false;
        }
    }
}
