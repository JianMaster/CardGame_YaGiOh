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
            AsyncExecute(action);
        }
    }

    public void PushAction(IPlayerAction action)
    {
        _actionsStack.Push(action);
    }

    async void AsyncExecute(IPlayerAction action)
    {
        try
        {
            _gameState.CanQueryAction = false;
            await ExecuteAction(action);
        }
        finally
        {
            _gameState.UpdateOperator(_gameState.TurnOwner);
            _gameState.CanQueryAction = true;
        }
    }

    async Task ExecuteAction(IPlayerAction action)
    {
        if (action is Action_Activate action_Activate)
        {
            await action_Activate.Activate();
            var speed = action_Activate.ActivateEffect.SpellSpeed;
            var activator = action_Activate.Activator;
            var oppPlayer = action_Activate.OppPlayer;
            var chainAction = await DuelAction.TryAskChain(speed, oppPlayer, activator, _gameState);
            if (chainAction != null)
                await ExecuteAction(chainAction);
            // chainAction = await DuelAction.AskChain(action_Activate);
            // if (chainAction != null)
            //     await ExecuteAction(chainAction);

        }

        await action.Execute();
    }
}