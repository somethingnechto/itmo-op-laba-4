using Godot;
using System;

[GlobalClass]
public partial class Note : StaticBody3D, IReadable, ICollectible
{
    //Текст на записке
    [Export]
    private string _text;
    //Слой отображения текста на экране
    [Export]
    private CanvasLayer _canvasLayer;

    //действие, отправляемое при подбирании
    public event Action<Node> Collected;
    //флаг открыта/закрыта
    private bool _isOpen = false;

    //если указан CanvasLayer, скрываем его и обновляем текст
    public override void _Ready()
    {
        if (_canvasLayer != null)
        {
            _canvasLayer.Visible = false;
            RichTextLabel label = _canvasLayer.GetNode<RichTextLabel>("Control/ColorRect/RichTextLabel");
            label.Text = _text;
        }
    }

    //открываем/закрываем записку при взаимодействии, подбираем при закрытии
    public void Interact()
    {
        if (!_isOpen)
        {
            Open();
            _isOpen = true;
        }
        else
        {
            Close();
            _isOpen = false;
        }
    }

    //при подбирании вызывает у самого себя событие подбора
    public void OnCollect()
    {
        Collected?.Invoke(this);
        QueueFree();
    }

    public void Open()
    {
        if (_canvasLayer != null)
        {
            _canvasLayer.Visible = true;
        }
    }

    public void Close()
    {
        if (_canvasLayer != null)
        {
            _canvasLayer.Visible = false;
        }
        OnCollect();
    }
}