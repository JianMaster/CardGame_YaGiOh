using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class GameController
{
    GameState _gameState;
    Stack<IPlayerAction> _actionsStack;
    public GameController(GameState state)
    {
        _gameState = state;
        _actionsStack = new();
    }

    public void GameStart()
    {
        Debug.Log("游戏开始！");
        DuelAction.Draw(_gameState.TurnOwner, GameDefines.START_CARD_COUNT);
        DuelAction.Draw(_gameState.Opponent, GameDefines.START_CARD_COUNT);
    }

    public void Update()
    {
        if (_actionsStack.TryPop(out var action))
        {
            ExecuteAction(action);
        }
    }

    public void PushAction(IPlayerAction action)
    {
        _actionsStack.Push(action);
    }

    public async void ExecuteAction(IPlayerAction action)
    {
        if (action is Action_Activate action_Activate)
        {
            await action_Activate.Activate();
        }
        await action.Execute();
    }
}