    using Godot;
using System;

public interface ICollectible : IInteractable
{
    //Интерфейс, отвечающий за подбираемые предметы, имеет событие, которое отправляет игроку при подбирании
    event Action<Node> Collected;
    void OnCollect() {}
}
