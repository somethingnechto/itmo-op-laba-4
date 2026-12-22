using Godot;
using System;

public interface IHideable : IInteractable
{
    //показывает, занято ли укрытие игроком
    bool IsOccupied { get; }

    //вход игрока в укрытие
    void Enter(Player player);

    //выход игрока из укрытия
    void Exit(Player player);
}
