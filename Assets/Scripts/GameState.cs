using System;
using UnityEngine;

public class GameState
{
    Player _player1;
    public Player Player1 => _player1;
    Player _player2;
    public Player Player2 => _player2;
    bool _first; // true为player1先手，false为后手

    public bool CanQueryAction { get; set; } = true;
    public Phase CurPhase { get; private set; }
    public int Turn { get; private set; } = 1;
    public Player TurnOwner => (Turn + (_first ? 0 : 1)) % 2 == 1 ? _player1 : _player2;
    public Player Opponent => TurnOwner == _player1 ? _player2 : _player1;
    public Player CurOperator { get; private set; }
    public Player CurOpponent => GetOpponent(CurOperator);


    public GameState(bool first, PlayerData data1, PlayerData data2)
    {
        CurPhase = Phase.Draw;

        _first = first;
        _player1 = new(1, data1);
        _player2 = new(2, data2);
        NewTurn();
        Debug.Log($"当前先手玩家：{(first ? 1 : 2)}");
    }

    public Player GetOpponent(Player player)
    {
        return player == _player1 ? _player2 : _player1;
    }

    internal void UpdateOperator(Player player)
    {
        CurOperator = player;
        EventSystem.Trigger(EventDefine.ChangeOperator, new ChangeOperatorEvent()
        {
            player = CurOperator
        });
    }

    public void NewTurn()
    {
        UpdateOperator(TurnOwner);
        _player1.TurnStart();
        _player2.TurnStart();
    }

    internal void NextPhase()
    {
        if (CurPhase == Phase.End)
        {
            Turn++;
            CurPhase = Phase.Draw;
            NewTurn();
        }
        else
        {
            if (Turn == 1 && CurPhase == Phase.Main1)
            {
                CurPhase = Phase.End;
            }
            else
            {
                CurPhase++;
            }
        }

        Debug.Log($"当前回合{Turn}, 当前阶段{CurPhase}");
    }
}