using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaApplication1;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    private Random _random = new();
    private int _round = 0;
    private Dictionary<int, int> _deck = new();
    private int _playerScore = 0;
    private int _enemyScore = 0;

    private string _playerCard = string.Empty;
    private string _enemyCard = string.Empty;
    private string _result = string.Empty;
    private string _roundInfo = string.Empty;

    public string PlayerCard
    {
        get => _playerCard;
        set { _playerCard = value; OnPropertyChanged(); }
    }

    public string EnemyCard
    {
        get => _enemyCard;
        set { _enemyCard = value; OnPropertyChanged(); }
    }

    public string Result
    {
        get => _result;
        set { _result = value; OnPropertyChanged(); }
    }

    public string RoundInfo
    {
        get => _roundInfo;
        set { _roundInfo = value; OnPropertyChanged(); }
    }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
 
        ResetGame();
      
        
        
    }
    
    private int DrawCardFromDeck()
    {
        while (true)
        {
            int card = _random.Next(1, 11); 

            if (!_deck.ContainsKey(card))
                _deck[card] = 0;

            if (_deck[card] < 4)
            {
                _deck[card]++;
                return card;
            }

            // zuzyte karty 
            if (_deck.Values.All(v => v >= 4))
                throw new InvalidOperationException("Talia się wyczerpała.");
        }
    }

    private void OnDrawCard(object? sender, RoutedEventArgs e)
    {
        if (_round >= 3)
        {
            ResetGame();
            return;
        }

        int playerCard =  DrawCardFromDeck();
        int enemyCard = DrawCardFromDeck();

        _playerScore += playerCard;
        _enemyScore += enemyCard;
        _round++;

        PlayerCard = playerCard.ToString();
        EnemyCard = enemyCard.ToString();
        RoundInfo = $"Runda {_round}/3";

        if (_round == 3)
        {
            if (_playerScore > _enemyScore)
                Result = $" !!! BIG WIN !!! ({_playerScore} vs {_enemyScore})";
            else if (_playerScore < _enemyScore)
                Result = $" PRZEGRANA ;( ({_playerScore} vs {_enemyScore})";
            else
                Result = $" MATCHING PUNKTOW <3 ({_playerScore} vs {_enemyScore})";
        }
        else
        {
            Result = ""; // czyszczenie tekstu
        }
    }

    private void ResetGame()
    {
        _round = 0;
        _playerScore = 0;
        _enemyScore = 0;
        PlayerCard = string.Empty;
        EnemyCard = string.Empty;
        Result = "Kliknij 'Dobierz kartę', aby rozpocząć grę.";
        RoundInfo = "Runda 0/3";
        _deck.Clear();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
