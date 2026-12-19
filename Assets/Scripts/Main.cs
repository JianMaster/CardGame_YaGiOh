using UnityEngine;
using UnityEngine.InputSystem;

public class Main : MonoBehaviour
{
    GameController _game;
    GameState _state;
    InteractionController _interaction;
    [SerializeField] InputManager _inputManager;
    [SerializeField] bool player1_first;
    [SerializeField] PlayerData data1;
    [SerializeField] PlayerData data2;
    InputData _inputData = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _state = new(player1_first, data1, data2);
        ActionQuery query = new();
        _interaction = new(_state, query);
        _game = new(_state);

        _game.GameStart();
    }

    // Update is called once per frame
    void Update()
    {
        _inputData.Reset();
        _inputManager.GetInput(ref _inputData);
        if (DuelAction.SelectRequest != null)
        {
            _interaction.SelectTarget(_inputData, DuelAction.SelectRequest);
            return;
        }

        (IPlayerAction action, ActionContext ctx) = _interaction.GetAction(_inputData);
        _game.ExcuteCommand(action, ctx);

    }
}

