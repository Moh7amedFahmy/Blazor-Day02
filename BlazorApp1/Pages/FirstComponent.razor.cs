namespace BlazorApp1.Pages
{
    public partial class FirstComponent
    {

        public string Message { get; set; }
        public FirstComponent()
        {
            Message = "Welcome to Blazor";
        }

        public void show()
        {
            // any change in the value of Message will automatically update the UI and show the new value of Message in html
            Message += "!!!";
            Console.WriteLine("My First");

        }



    }
}
