using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController
{
    const int DEFAULT_ID = -1;
    GameState _state;
    List<IReadOnlyList<Card>> _keyIndexList;
    Focus _focus;
    public Focus CurFocus => _focus;

    public event Action<IPlayerAction> PushAction;

    public InteractionController(GameState state)
    {
        _state = state;
        _keyIndexList = new()
        {
            state.Player1.GetZone(ZoneType.Hand),
            state.Player1.GetZone(ZoneType.SpellTrap),
            state.Player1.GetZone(ZoneType.Monster),
            state.Player2.GetZone(ZoneType.Monster),
            state.Player2.GetZone(ZoneType.SpellTrap),
            state.Player2.GetZone(ZoneType.Hand),
        };
        _focus = new();
    }

    bool TryGetSelect(InputData inputData, ref int selectId, int count)
    {
        if (count == 0)
        {
            return false;
        }
        if (inputData[InputType.Left] || inputData[InputType.Right])
        {
            selectId += inputData[InputType.Left] ? -1 : 1;
            selectId = Mathf.Clamp(selectId, 0, count - 1);
            return true;
        }
        return false;
    }

    void SelectCard_keyboard(InputData inputData, Focus outfocus)
    {
        if (inputData[InputType.Up] || inputData[InputType.Down])
        {
            outfocus.Y += inputData[InputType.Up] ? 1 : -1;
            outfocus.Y = Mathf.Clamp(outfocus.Y, 0, _keyIndexList.Count - 1);
            if (_keyIndexList[outfocus.Y].Count != 0)
            {
                outfocus.X = Mathf.Clamp(outfocus.X, 0, _keyIndexList[outfocus.Y].Count - 1);
                outfocus.Select = _keyIndexList[outfocus.Y][outfocus.X];
            }
        }

        if (_keyIndexList[outfocus.Y].Count == 0)
        {
            outfocus.X = DEFAULT_ID;
            outfocus.Select = null;
            return;
        }

        if (inputData[InputType.Left] || inputData[InputType.Right])
        {
            outfocus.X += inputData[InputType.Left] ? -1 : 1;
            outfocus.X = Mathf.Clamp(outfocus.X, 0, _keyIndexList[outfocus.Y].Count - 1);
            outfocus.Select = _keyIndexList[outfocus.Y][outfocus.X];
        }
    }

    public void Select_mouse(Card select)
    {
        if (select == null)
        {
            _focus.Select = null;
            return;
        }
        for (int y = 0; y < _keyIndexList.Count; y++)
        {
            for (int x = 0; x < _keyIndexList[y].Count; x++)
            {
                if (_keyIndexList[y][x] == select)
                {
                    _focus.Y = y;
                    _focus.X = x;
                    _focus.Select = select;
                }
            }
        }
    }

    Card _focusCard;
    public Card FocusCard => _focusCard;
    public void RunQuery(InputData inputData)
    {
        if (DuelAction.SelectRequest != null)
        {
            SelectTarget(inputData, DuelAction.SelectRequest);
        }
        else
        {
            _focusCard = null;
            if (inputData[InputType.NextPhase])
            {
                NextPhase();
                return;
            }

            SelectCard_keyboard(inputData, _focus);

            if (inputData[InputType.Confirm])
            {
                if (_focus.Select == null)
                {
                    Debug.Log("当前无可操作卡");
                    return;
                }
                SelectAction(_focus.Select);
            }
        }
    }

    public async void SelectAction(Card card)
    {
        var actions = ActionQuery.GetAvailableAction(card, card.Owner, _state);
        if (actions != null && actions.Count != 0)
        {
            Debug.Log($"进入指令选择，当前可用指令: {string.Join(" ", actions)}");
            try
            {
                _focusCard = card;
                var action = await DuelAction.Select(actions, true);
                if (action.NeedSelect)
                {
                    await action.SelectTarget();
                }
                PushAction.Invoke(action);
                ResetState();
            }
            catch (OperationCanceledException)
            {
                return;
            }
        }
        else
        {
            Debug.Log("当前无可操作选项");
        }
        return;
    }

    int _answerId = DEFAULT_ID;
    internal void SelectTarget(InputData input, ISelectRequest req)
    {
        if (req.Count == 0)
        {
            req.Cancel();
            _answerId = DEFAULT_ID;
            return;
        }
        if (TryGetSelect(input, ref _answerId, req.Count))
            Debug.Log(_answerId);

        if (input[InputType.Confirm] && _answerId != DEFAULT_ID)
        {
            req.SetResult(_answerId);
            _answerId = DEFAULT_ID;
        }
        else if (input[InputType.Cancel] && req.CanCancel)
        {
            req.Cancel();
            _answerId = DEFAULT_ID;
        }
    }

    public void NextPhase()
    {
        ResetState();
        PushAction.Invoke(new Action_NextPhase(_state));
    }

    void ResetState()
    {
        _focus.Reset();
        Debug.Log("重置状态");
    }
}
