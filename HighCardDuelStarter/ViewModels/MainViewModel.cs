using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HighCardDuelStarter.Models;
using HighCardDuelStarter.Repositories;
using HighCardDuelStarter.Services;

namespace HighCardDuelStarter.ViewModels;

public partial class MainViewModel : ObservableObject
{
    // NOTE: For the exam, this is "manual DI".
    // You can refactor to constructor injection later.

        private readonly ICardDealer _dealer;
        private GameSession _session;

        public MainViewModel()
        {
            _dealer = new RandomCardDealer();
            _session = new GameSession();
        }

        [ObservableProperty]
        private string player1Name = "Player 1";

        [ObservableProperty]
        private string player2Name = "Player 2";

        [ObservableProperty]
        private int player1Score;

        [ObservableProperty]
        private int player2Score;

        [ObservableProperty]
        private int turnNumber;

        [ObservableProperty]
        private string player1CurrentCard = "-";

        [ObservableProperty]
        private string player2CurrentCard = "-";

        public ObservableCollection<TurnResult> History { get; } = new();

        public string ScoreDisplay => $"{Player1Score} - {Player2Score}";

        partial void OnPlayer1ScoreChanged(int value) =>
            OnPropertyChanged(nameof(ScoreDisplay));

        partial void OnPlayer2ScoreChanged(int value) =>
            OnPropertyChanged(nameof(ScoreDisplay));

        private bool CanDrawTurn() =>
            !string.IsNullOrWhiteSpace(Player1Name) &&
            !string.IsNullOrWhiteSpace(Player2Name);

        partial void OnPlayer1NameChanged(string value) =>
            DrawCommand.NotifyCanExecuteChanged();

        partial void OnPlayer2NameChanged(string value) =>
            DrawCommand.NotifyCanExecuteChanged();

        [RelayCommand(CanExecute = nameof(CanDrawTurn))]
        private void Draw()
        {
            var card1 = _dealer.DrawCard();
            var card2 = _dealer.DrawCard();

            TurnNumber++;

            Player1CurrentCard = card1.Display;
            Player2CurrentCard = card2.Display;

            string winner;

            if (card1.Value > card2.Value)
            {
                Player1Score++;
                winner = Player1Name;
            }
            else if (card2.Value > card1.Value)
            {
                Player2Score++;
                winner = Player2Name;
            }
            else
            {
                winner = "Tie";
            }

            History.Insert(0, new TurnResult
            {
                TurnNumber = TurnNumber,
                Player1Card = card1.Display,
                Player2Card = card2.Display,
                Winner = winner,
                Summary = $"Turn {TurnNumber}: {card1.Display} vs {card2.Display} - {winner}"
            });
        }

        [RelayCommand]
        private void Reset()
        {
            TurnNumber = 0;
            Player1Score = 0;
            Player2Score = 0;

            Player1CurrentCard = "-";
            Player2CurrentCard = "-";

            History.Clear();
        }
    }