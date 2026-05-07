using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TicTacToeEvents
{
    public static System.Action<CellManager> CellSelected;
    public static System.Action<int, int> CleanCell;
}
