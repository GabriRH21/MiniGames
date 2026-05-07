using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Dialogue Option")]
public class DialogueOptionData : ScriptableObject
{
    public string OptionText;      // Lo que ves en el menú
    public CombatPhrase Phrase;    // Lo que tienes que escribir
    public bool IsCorrectOption;   // Temporal/simple
}