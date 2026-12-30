using System;
using System.Collections.Generic;
using UnityEngine;
public enum OperationState
{
    Free,
    QueryAction,
    QueryTarget
}
public class InteractionController
{
    const int DEFAULT_ID = -1;
    GameState _state;
    List<IReadOnlyList<Card>> _keyIndexList;
    Focus _focus;
    public Focus CurFocus => _focus;
    public IReadOnlyList<T> GetCurTargets<T>() => DuelAction.SelectRequest?.GetTargets<T>();
    public IReadOnlyList<IPlayerAction> CurActions => GetCurTargets<IPlayerAction>();
    public OperationState OperationState { get; private set; }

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

    Card _queryCard;
    public Card QueryCard => _queryCard;
    public void RunQuery(InputData inputData)
    {
        if (DuelAction.SelectRequest != null)
        {
            if (CurActions != null)
            {
                ChangeOperationState(OperationState.QueryAction);
            }
            else
            {
                ChangeOperationState(OperationState.QueryTarget);
            }
            SelectTarget(inputData, DuelAction.SelectRequest);
        }
        else
        {
            ChangeOperationState(OperationState.Free);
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
                _queryCard = card;
                var action = await DuelAction.Select(actions, true);
                if (action.NeedSelect)
                {
                    await action.SelectTarget();
                }
                PushAction?.Invoke(action);
                ResetState();
            }
            catch (OperationCanceledException)
            {
                ResetState();
                return;
            }
        }
        else
        {
            Debug.Log("当前无可操作选项");
        }
        return;
    }

    internal void SelectTarget(InputData input, ISelectRequest req)
    {
        if (req.Count == 0)
        {
            req.Cancel();
            return;
        }
        if (input[InputType.Left] || input[InputType.Right])
        {
            _focus.Target = input[InputType.Left] ? req.Pre(_focus.Target) : req.Next(_focus.Target);
        }

        if (input[InputType.Confirm] && _focus.Target != null)
        {
            SetSelectTarget(_focus.Target);
        }
        else if (input[InputType.Cancel] && req.CanCancel)
        {
            req.Cancel();
            _focus.Target = null;
        }
    }

    public bool IsTarget(object target)
    {
        if (DuelAction.SelectRequest == null) return false;

        return DuelAction.SelectRequest.IndexOf(target) != -1;
    }

    public void SetSelectTarget(object target)
    {
        var req = DuelAction.SelectRequest;
        if (req == null) return;

        if (req.IndexOf(target) != -1)
        {
            req.SetResult(req.IndexOf(target));
            _focus.Target = null;
        }
    }

    public bool CanNextPhase => _queryCard == null && DuelAction.SelectRequest == null;
    public void NextPhase()
    {
        if (!CanNextPhase)
        {
            return;
        }

        ResetState();
        PushAction?.Invoke(new Action_NextPhase(_state));
    }

    public void ChangeOperationState(OperationState state)
    {
        OperationState = state;
        if (state == OperationState.Free)
        {
            _queryCard = null;
        }
    }

    void ResetState()
    {
        _focus.Reset();
        Debug.Log("重置状态");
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
}
