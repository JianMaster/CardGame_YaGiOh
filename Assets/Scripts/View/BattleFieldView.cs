using UnityEngine;

public class BattleFieldView : MonoBehaviour
{
    
    [SerializeField] PlayerFieldView _player1Field;
    [SerializeField] PlayerFieldView _player2Field;

    public PlayerFieldView Player1Field => _player1Field;
    public PlayerFieldView Player2Field => _player2Field;

    InteractionController _interaction;
    GameState _gameState;

    public void Init(InteractionController interaction, GameState gameState)
    {
        _interaction = interaction;
        _gameState = gameState;

        _player1Field.Init(_gameState.Player1);
        _player2Field.Init(_gameState.Player2);
    }

}
