using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController
{
    GameState _gameState;
    public GameController(GameState state)
    {
        _gameState = state;
    }

    public void GameStart()
    {
        Debug.Log("游戏开始！");
        DuelAction.Draw(_gameState.TurnOwner, GameDefines.START_CARD_COUNT);
        DuelAction.Draw(_gameState.Opponent, GameDefines.START_CARD_COUNT);
    }

    public void ExecuteAction(IPlayerAction action)
    {
        action.Execute();
    }
}