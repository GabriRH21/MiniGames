using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CellManager : MonoBehaviour
{
  [SerializeField] private Button _myButton;
  [SerializeField] private Image _myImage;

  public int X;
  public int Y;

  private string symbol = "";

  private void Awake() {
    _myButton.onClick.AddListener(CellSelected);
  }

  private void CellSelected() {
    if (symbol == "") {
      TicTacToeEvents.CellSelected?.Invoke(this);
    }
  }

  public bool HasSymbol() {
    return symbol != "";
  }

  public string GetSymbol() {
    if (symbol == "") {
      Debug.LogError("Returning Symbol when the Cell is empty: Method GetSymbol in CellManager");
    }
    return symbol;
  }

  public void SetSymbol(Sprite newSprite, string newSymbol) {
    _myImage.sprite = newSprite;
    _myImage.color = new Color(255, 255, 255, 255);
    symbol = newSymbol;
  }

  public void Clean() {
    symbol = "";
    _myImage.sprite = null;
    _myImage.color = new Color(255, 255, 255, 0.01f);
  }
}
