using Assignment_11._1.Views;

namespace Assignment_11._1
{
    public partial class App : Application
    {
        public App(BooksPage page)
        {
            InitializeComponent();

            MainPage = new NavigationPage(page);
        }
    }
}
