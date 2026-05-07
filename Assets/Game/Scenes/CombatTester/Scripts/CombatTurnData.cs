// Save actual turn information
[System.Serializable]
public class CombatTurnData
{
    public CombatActionType ActionType = CombatActionType.None;

    public AttackData SelectedAttack;
    public CardData SelectedCard;
    public DialogueOptionData SelectedDialogue;
    public CombatPhrase ActivePhrase;

    public bool PhraseCompleted;

    public void Reset()
    {
        ActionType = CombatActionType.None;
        SelectedAttack = null;
        SelectedCard = null;
        SelectedDialogue = null;
        ActivePhrase = null;
        PhraseCompleted = false;
    }
}
