public class Button{
    public event EventHandler? Clicked;


    public void Click(){
        Console.WriteLine("Button Clicked");
        Clicked?.Invoke(this, EventArgs.Empty);
    }
}