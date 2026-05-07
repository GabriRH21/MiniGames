using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
  [Header("Players")]
  [SerializeField] private PlayerData _playerOne = new PlayerData();
  [SerializeField] private PlayerData _playerTwo = new PlayerData();
  [SerializeField] private Sprite _circleSprite;
  [SerializeField] private Sprite _crossSprite;
  private PlayerData actualPlayer;

  [Space]
  [Header("Board")]
  [SerializeField] private BoardManager _board;

  [Space]
  [Header("UI")]
  [SerializeField] private Image _player1Image;
  [SerializeField] private Image _player2Image;
  [SerializeField] private RectTransform _endScreenContainer;
  [SerializeField] private Image[] _winnerSymbol;
  [SerializeField] private Button _playAgainButton;
  [SerializeField] private Button _MenuButton;

 

  private void Awake() {
    _endScreenContainer.gameObject.SetActive(false);
    SetUpPlayers();
    TicTacToeEvents.CellSelected += CellSelected;
  }

  private void SetUpPlayers() {
    bool random = Random.value > 0.5f;

    if (random) {
      _playerOne.SetSymbol(_crossSprite, "X");
      _player1Image.sprite = _crossSprite;
      _playerTwo.SetSymbol(_circleSprite, "O");
      _player2Image.sprite = _circleSprite;
    }
    else {
      _playerOne.SetSymbol(_circleSprite, "O");
      _player1Image.sprite = _circleSprite;
      _playerTwo.SetSymbol(_crossSprite, "X");
      _player2Image.sprite = _crossSprite;
    }

    actualPlayer = _playerOne;
  }

  private void CellSelected(CellManager cell) { 
    cell.SetSymbol(actualPlayer.GetSymbolSprite(), actualPlayer.GetSymbol());
    actualPlayer.RegisterMovement(cell);
    if (_board.IsPlayerWin(actualPlayer.GetSymbol())) {
      Debug.Log("VICTORIA!!!!!!!!!!!!!!!!!!!!");
      EndGame(actualPlayer.GetSymbolSprite());
    }
    actualPlayer = actualPlayer == _playerOne ? _playerTwo : _playerOne;
  }

  private void EndGame(Sprite Symbol) {
    _endScreenContainer.gameObject.SetActive(true);
    _playAgainButton.onClick.AddListener(RestartGame);
    _MenuButton.onClick.AddListener(MenuButtonClicked);
    foreach (var pic in _winnerSymbol) {
      pic.sprite = Symbol;
    }
  }

  private void RestartGame() {
    
  }

  private void MenuButtonClicked() {
    
  }
}
