using Godot;
using System;

[GlobalClass]
public partial class Book : StaticBody3D, IReadable
{   
    //Текст в книге
    [Export]
    private string Text;
    //Слой отображения текста на экране
    [Export]
    private CanvasLayer canvasLayer;

    //флаг открыта/закрыта
    private bool IsOpen = false;

    //если указан CanvasLayer, скрываем его и обновляем текст
    public override void _Ready()
    {
        if (canvasLayer != null)
        {
            canvasLayer.Visible = false;
            RichTextLabel label = canvasLayer.GetNode<RichTextLabel>("Control/ColorRect/RichTextLabel");
            label.Text = Text;
        }
    }

    //открываем/закрываем книгу при взаимодействии, устанавливая видимость CanvasLayer
    public void Interact()
    {
        if (!IsOpen) {
            Open();
            IsOpen = true;
        }
        else
        {
            Close();
            IsOpen = false;
        }
    }

    public void Open()
    {
        canvasLayer.Visible = true;
    }

    public void Close()
    {
        canvasLayer.Visible = false;
    }
}
