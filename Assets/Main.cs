using UnityEngine;
using UnityEngine.InputSystem;

public class Main : MonoBehaviour
{
    GameController _gameController;
    GameState _state;
    InteractionController _interaction;
    [SerializeField] InputManager _inputManager;
    [SerializeField] bool player1_first;
    [SerializeField] PlayerData data1;
    [SerializeField] PlayerData data2;
    [SerializeField] BattleFieldView _battleFieldView;
    [SerializeField] DuelInfoPanel _duelInfoPanel;
    InputData _inputData = new();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _state = new(player1_first, data1, data2);
        _interaction = new(_state);
        _gameController = new(_state);
        _interaction.PushAction += _gameController.PushAction;
        _battleFieldView.Init(_interaction, _state);
        _duelInfoPanel.Init(_interaction, _state);

        _gameController.GameStart();
    }

    // Update is called once per frame
    void Update()
    {
        _inputData.Reset();
        _inputManager.GetInput(ref _inputData);

        _interaction.RunQuery(_inputData);
        _gameController.Update();

        _battleFieldView.Refresh();
        _duelInfoPanel.Refresh();
    }


    void OnDestroy()
    {
        _interaction.PushAction -= _gameController.PushAction;
    }
}

