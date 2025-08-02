using System;

public class StartScreen : Window
{
    public event Action StartButtonClicked;

    public override void Close()
    {
        WindowGroup.alpha = 0;
        WindowGroup.blocksRaycasts = false;
        ActionButton.interactable = false;
    }

    public override void Open()
    {
        WindowGroup.alpha = 1;
        WindowGroup.blocksRaycasts = true;
        ActionButton.interactable = true;
    }

    protected override void OnButtonClick()
    {
        StartButtonClicked?.Invoke();
    }
}