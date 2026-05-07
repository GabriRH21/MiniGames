using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
  [SerializeField] private CellManager[] _firstRowCells;
  [SerializeField] private CellManager[] _secondRowCells;
  [SerializeField] private CellManager[] _thirdRowCells;

  private List<List<CellManager>> _cells = new List<List<CellManager>>();

  private void Awake() {
    CreateBoardArray();
    TicTacToeEvents.CleanCell += CleanCell;
  }

  private void CreateBoardArray() {
    _cells.Add(new List<CellManager>(_firstRowCells));
    _cells.Add(new List<CellManager>(_secondRowCells));
    _cells.Add(new List<CellManager>(_thirdRowCells));
  }

  private void CleanCell(int x, int y) {
    // Conversion de constantes a indices
    int i = x - 1;
    int j = y - 1;

    _cells[i][j].Clean();
  }

#region BoardRules
  public bool IsPlayerWin(string symbol) {
    int index = 0;
    foreach(var cell in _cells[0]) {
      if (cell.HasSymbol() && cell.GetSymbol() == symbol) {
        if (CheckCols(index, symbol)) {
          return true;
        }
      }
      index++;
    }
    
    index =0;
    foreach (var cell in _cells) {
      if (cell[0].HasSymbol() && cell[0].GetSymbol() == symbol) {
        if (CheckRows(index, symbol)) {
          return true;
        }
      }
      index++;
    }

    return CheckDiagonal(symbol);
  }

  private bool CheckCols(int index, string symbol) {
    foreach (var cell in _cells) {
      if (!(cell[index].HasSymbol() && cell[index].GetSymbol() == symbol)) {
        return false;
      }
    }
    return true;
  }

  private bool CheckRows(int index, string symbol) {
    foreach(var cell in _cells[index]) {
      if (!(cell.HasSymbol() && cell.GetSymbol() == symbol)) {
        return false;
      }
    }
    return true;
  }

  private bool CheckDiagonal(string symbol) {
    if (!(_cells[1][1].HasSymbol() && _cells[1][1].GetSymbol() == symbol)) {
      return false;
    }

    bool result = true;
    int j = 0;
    for (int i = 0; i < _cells.Count; i++) {
      j = i;
      if (!(_cells[i][j].HasSymbol() && _cells[i][j].GetSymbol() == symbol)) {
        result = false;
      }
    }

    if (result) {
      return true;
    }

    result = true;
    j = _cells.Count - 1;
    for (int i = 0; i < _cells.Count; i++) {
      if (!(_cells[i][j].HasSymbol() && _cells[i][j].GetSymbol() == symbol)) {
        result = false;
      }
      j--;
    }
    return result;
  }
#endregion
}
