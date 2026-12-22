using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController
{
    const int DEFAULT_ID = -1;
    GameState _state;
    ActionQuery _actionQuery;

    public event Action<IPlayerAction> PushAction;

    public InteractionController(GameState state, ActionQuery query)
    {
        _state = state;
        _actionQuery = query;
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

    bool TryGetSelectZone(InputData inputData, ref ZoneType zone)
    {
        if (inputData[InputType.Up] || inputData[InputType.Down])
        {
            zone += inputData[InputType.Up] ? 1 : -1;
            zone = (ZoneType)Mathf.Clamp((int)zone, (int)ZoneType.Hand, Enum.GetValues(typeof(ZoneType)).Length - 1);
            return true;
        }
        return false;
    }

    int _selectCardId = DEFAULT_ID;
    ZoneType _curZone = ZoneType.Hand;
    public void RunQuery(InputData inputData)
    {
        if (DuelAction.SelectRequest != null)
        {
            SelectTarget(inputData, DuelAction.SelectRequest);
            return;
        }

        if (inputData[InputType.NextPhase])
        {
            ResetState();
            PushAction.Invoke(new Action_NextPhase(_state));
            return;
        }

        var player = _state.CurOperator;
        if (TryGetSelectZone(inputData, ref _curZone))
        {
            _selectCardId = DEFAULT_ID;
            Debug.Log($"当前选择区域: {_curZone}");
        }
        if (TryGetSelect(inputData, ref _selectCardId, player.GetZone(_curZone).Count))
        {
            var list = player.GetZone(_curZone);
            Debug.Log($"当前玩家: {player.ID}, 当前选择区域: {_curZone}, 当前选择id: {_selectCardId}");
            Debug.Log(list[_selectCardId] == null ? "当前区域没有卡牌" : list[_selectCardId].ShowInfo());
        }

        if (inputData[InputType.Confirm])
        {
            var list = player.GetZone(_curZone);
            // 手牌数量会变化，旧下标可能已经越界
            if (_selectCardId == DEFAULT_ID || _selectCardId >= list.Count || list[_selectCardId] == null)
            {
                Debug.Log("当前无可操作卡");
                return;
            }
            var card = list[_selectCardId]; // 当前选择的卡牌
            SelectAction(card);
        }

        return;
    }

    async void SelectAction(Card card)
    {
        var actions = _actionQuery.GetAvailableAction(card, card.Owner, _state);
        if (actions.Count != 0)
        {
            Debug.Log($"进入指令选择，当前可用指令: {string.Join(" ", actions)}");
            try
            {
                ActionContext ctx = new(_state);
                ctx.selectedCard = card;
                var action = await DuelAction.Select(actions, true);
                action.Init(ctx);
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
    public void SelectTarget(InputData input, ISelectRequest req)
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

    void ResetState()
    {
        _selectCardId = DEFAULT_ID;
        Debug.Log("重置状态");
    }
}
