using Godot;
using System;

[GlobalClass]
public partial class Chair : StaticBody3D, IDamageable
{
    //здоровье стула/мебели
    [Export]
    public float Health = 75f;
    //проигрыватель анимаций
    [Export]
    private AnimationPlayer animationPlayer;

    //при получении урона теряет здоровье с анимацией и вызывает Die при его нулевом или отрицательном значении
    public void ReceiveDamage(float damage)
    {
        Health -= damage;
        if (Health <= 0) Die();
        else animationPlayer.Play("Hit");
    }

    //проигрывает анимацию уничтожения
    public void Die()
    {
        animationPlayer.Play("Destroy");
    }
}