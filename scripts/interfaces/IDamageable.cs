using Godot;
using System;

public interface IDamageable : IInteractable
{
    //Интерфейс, отвечающий за получение урона и смерть предмета
    void ReceiveDamage(float d) {}

    void Die() {}
}
