using HighCardDuelStarter.Repositories;
using HighCardDuelStarter.ViewModels;
using System.Windows;

namespace HighCardDuelStarter.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        IGameSessionRepository repo = new InMemoryGameSessionRepository();
        DataContext = new MainViewModel();
    }
}
