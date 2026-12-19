using System;
using System.Collections.Generic;
using UnityEngine;

public class InteractionController
{
    const int DEFAULT_ID = -1;
    GameState _state;
    ActionQuery _actionQuery;
    ActionStep _curStep;
    IPlayerAction _action;
    ActionContext _context;

    public InteractionController(GameState state, ActionQuery query)
    {
        _state = state;
        _actionQuery = query;
        _curStep = ActionStep.None;
    }

    int _answerId = DEFAULT_ID;
    public void SelectTarget(InputData input, ISelectRequest req)
    {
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

    public (IPlayerAction, ActionContext) GetAction(InputData inputData)
    {
        if (inputData[InputType.Cancel])
        {
            ResetState();
            return (null, null);
        }

        if (inputData[InputType.NextPhase])
        {
            ResetState();
            return (null, new ActionContext(_state.CurOperator, _state.CurOpponent) { nextPhase = true });
        }

        if (_curStep == ActionStep.None)
        {
            Select(inputData);
        }
        else if (_curStep == ActionStep.ActionSelect)
        {
            SelectAction(inputData, _context);
        }
        else if (_curStep == ActionStep.Zone)
        {
            SelectZone(inputData, _action, _context);
        }
        else if (_curStep == ActionStep.Target)
        {
            SelectTarget(inputData, _action, _context);
        }


        if (_curStep == ActionStep.Execute)
        {
            ResetState();
            return (_action, _context);
        }

        return (null, null);
    }

    int _selectCardId = DEFAULT_ID;
    ZoneType _curZone = ZoneType.Hand;
    void Select(InputData inputData)
    {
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
            if (_selectCardId == DEFAULT_ID || list[_selectCardId] == null)
            {
                Debug.Log("当前无可操作卡");
                return;
            }
            var card = list[_selectCardId]; // 当前选择的卡牌
            _actions = _actionQuery.GetAvailableAction(card, player, _state);
            if (_actions.Count != 0)
            {
                _context = new(player, _state.CurOpponent);
                _context.selectedCard = card;
                _curStep = ActionStep.ActionSelect;
                Debug.Log($"进入指令选择，当前可用指令: {string.Join(" ", _actions)}");
            }
            else
            {
                Debug.Log("当前无可操作选项");
            }

        }
        return;
    }

    int _selectActionId = DEFAULT_ID;
    List<IPlayerAction> _actions = new();
    void SelectAction(InputData inputData, ActionContext ctx)
    {
        if (TryGetSelect(inputData, ref _selectActionId, _actions.Count))
        {
            // 选择指令
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.SelectCommand_1, _actions[_selectActionId].Type));
        }

        if (inputData[InputType.Confirm] && _selectActionId != DEFAULT_ID)
        {
            _action = _actions[_selectActionId];
            _curStep = _action.GetNextStep(ctx);
            if (_curStep == ActionStep.Zone)
            {
                _zones = _action.GetZoneOptions(ctx);
            }
            else if (_curStep == ActionStep.Target)
            {
                _targets = _action.GetTargetOptions(ctx);
            }
        }
    }

    int _selectTargetId = DEFAULT_ID;
    IReadOnlyList<Card> _targets = new List<Card>();
    void SelectTarget(InputData inputData, IPlayerAction action, ActionContext ctx)
    {
        if (TryGetSelect(inputData, ref _selectTargetId, _targets.Count))
        {
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.SelectCommand_1, _targets[_selectTargetId].Name));
        }
        if (inputData[InputType.Confirm] && _selectTargetId != DEFAULT_ID)
        {
            ctx.targetCard = _targets[_selectTargetId];
            if (ctx.targetCard.Zone.slot == GameDefines.PLAYER_ZONE)
            {
                ctx.isDirectAttack = true;
            }
            _curStep = ActionStep.Execute;
            Debug.Log($"执行指令: {action.Type}");
        }
    }

    int _selectZoneId = DEFAULT_ID;
    IReadOnlyList<Zone> _zones = new List<Zone>();
    void SelectZone(InputData inputData, IPlayerAction action, ActionContext ctx)
    {
        if (TryGetSelect(inputData, ref _selectZoneId, _zones.Count))
        {
            Debug.Log(TextData.Instance.GetFormatText(Text_ID.SelectCommand_1, _zones[_selectZoneId]));
        }

        if (inputData[InputType.Confirm] && _selectZoneId != DEFAULT_ID)
        {
            ctx.toZone = _zones[_selectZoneId];
            _curStep = ActionStep.Execute;
            Debug.Log($"执行指令: {action.Type}");
        }
    }

    void ResetState()
    {
        _curStep = ActionStep.None;
        _selectCardId = DEFAULT_ID;
        _selectActionId = DEFAULT_ID;
        _selectTargetId = DEFAULT_ID;
        _selectZoneId = DEFAULT_ID;
        Debug.Log("重置状态");
    }
}
