using Godot;
using System;

public interface IReadable : IInteractable
{
    //Интерфейс, отвечающий за читаемые предметы, позволяет открывать и закрывать текст
    void Open() {}

    void Close() {}
}
