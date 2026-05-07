using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerData
{
  private Sprite _mySprite;
  private string _symbol;
  private List<KeyValuePair<int, int>> _movements = new List<KeyValuePair<int, int>>();
  public void SetSymbol(Sprite newSprite, string newSymbol) {
    _mySprite = newSprite;
    _symbol = newSymbol;
  }

  public void RegisterMovement(CellManager cell) {
    _movements.Add(new KeyValuePair<int, int>(cell.X, cell.Y));
    if (_movements.Count> 3) {
      TicTacToeEvents.CleanCell(_movements[0].Key, _movements[0].Value);
      _movements.RemoveAt(0);
    } else {
      // Fade
    }
  }

  public Sprite GetSymbolSprite() {
    return _mySprite;
  }

  public string GetSymbol() {
    return _symbol;
  }
}
