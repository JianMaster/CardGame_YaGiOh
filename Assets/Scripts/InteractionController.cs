using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController
{
    const int DEFAULT_ID = -1;
    GameState _state;

    public event Action<IPlayerAction> PushAction;

    public InteractionController(GameState state)
    {
        _state = state;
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

    bool TryGetSelectZone(InputData inputData, ref Zone zone)
    {
        if (inputData[InputType.Up] || inputData[InputType.Down])
        {
            zone.type += inputData[InputType.Up] ? 1 : -1;
            zone.type = (ZoneType)Mathf.Clamp((int)zone.type, (int)ZoneType.Hand, Enum.GetValues(typeof(ZoneType)).Length - 1);
            return true;
        }
        return false;
    }

    Zone _focusZone = Zone.Default;
    public Zone FucusZone { get => _focusZone; set => _focusZone = value; }
    public void RunQuery(InputData inputData)
    {
        if (DuelAction.SelectRequest != null)
        {
            SelectTarget(inputData, DuelAction.SelectRequest);
        }
        else
        {
            if (inputData[InputType.NextPhase])
            {
                NextPhase();
                return;
            }

            var player = _state.CurOperator;
            if (TryGetSelectZone(inputData, ref _focusZone))
            {
                Debug.Log($"当前选择区域: {_focusZone}");
            }
            if (TryGetSelect(inputData, ref _focusZone.slot, player.GetZone(_focusZone.type).Count))
            {
                var list = player.GetZone(_focusZone.type);
                Debug.Log($"当前玩家: {player.ID}, 当前选择区域: {_focusZone}, 当前选择id: {_focusZone.slot}");
                Debug.Log(list[_focusZone.slot] == null ? "当前区域没有卡牌" : list[_focusZone.slot].ShowInfo());
            }

            if (inputData[InputType.Confirm])
            {
                SelectCard(_focusZone);
            }
        }
    }

    public void SelectCard(Zone zone)
    {
        var list = _state.CurOperator.GetZone(zone.type);
        // 手牌数量会变化，旧下标可能已经越界
        if (zone.slot == DEFAULT_ID || zone.slot >= list.Count || list[zone.slot] == null)
        {
            Debug.Log("当前无可操作卡");
            return;
        }
        var card = list[zone.slot]; // 当前选择的卡牌
        SelectAction(card);
    }

    async void SelectAction(Card card)
    {
        var actions = ActionQuery.GetAvailableAction(card, card.Owner, _state);
        if (actions != null && actions.Count != 0)
        {
            Debug.Log($"进入指令选择，当前可用指令: {string.Join(" ", actions)}");
            try
            {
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
    public bool IsSelectTarget { get; private set; } = false;
    internal void SelectTarget(InputData input, ISelectRequest req)
    {
        if (req.Count == 0)
        {
            req.Cancel();
            _answerId = DEFAULT_ID;
            return;
        }
        IsSelectTarget = true;
        if (TryGetSelect(input, ref _answerId, req.Count))
            Debug.Log(_answerId);

        if (input[InputType.Confirm] && _answerId != DEFAULT_ID)
        {
            req.SetResult(_answerId);
            _answerId = DEFAULT_ID;
            IsSelectTarget = false;
        }
        else if (input[InputType.Cancel] && req.CanCancel)
        {
            req.Cancel();
            _answerId = DEFAULT_ID;
            IsSelectTarget = false;
        }
    }

    public void NextPhase()
    {
        ResetState();
        PushAction.Invoke(new Action_NextPhase(_state));
    }

    void ResetState()
    {
        _focusZone = Zone.Default;
        Debug.Log("重置状态");
    }
}
