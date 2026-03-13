using System;

namespace CSharpDelegatesEventsDemo.Helpers._09_EventsBasics
{
    public delegate void ClickDelegate();

    public class Button
    {
        public string Text { get; set; }

        public event ClickDelegate OnClick;

        public Button(string text)
        {
            Text = text;
        }

        public void Click()
        {
            Console.WriteLine($"  Button '{Text}' was clicked!");
            OnClick?.Invoke();
        }
    }
}
