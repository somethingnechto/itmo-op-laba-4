using Godot;
using System;

[GlobalClass]
public partial class Door : Node3D, IDamageable
{   
    //здоровье двери
    [Export]
    private float Health = 50f;
    //проигрыватель анимаций
    [Export]
    private AnimationPlayer animationPlayer;
    //флаг открытой/закрытой двери
    private bool IsOpen = false;
    
    //если дверь открыта, закрывает ее, и наоборот
    public void Interact()
    {
        if (IsOpen)
        {
            animationPlayer.PlayBackwards("Open");
            IsOpen = false;
        } else {
            animationPlayer.Play("Open");
            IsOpen = true;
        }
    }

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