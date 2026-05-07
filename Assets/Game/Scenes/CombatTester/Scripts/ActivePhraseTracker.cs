public class ActivePhraseTracker
{
    public CombatPhrase Phrase { get; private set; }
    public int CurrentIndex { get; private set; }
    public bool IsComplete => Phrase != null && CurrentIndex >= Phrase.Text.Length;

    public void SetPhrase(CombatPhrase phrase)
    {
        Phrase = phrase;
        CurrentIndex = 0;
    }

    public char GetCurrentCharacter()
    {
        if (Phrase == null || IsComplete)
            return '\0';

        return Phrase.Text[CurrentIndex];
    }

    public void Advance()
    {
        if (Phrase == null || IsComplete)
            return;

        CurrentIndex++;
    }

    public void Reset()
    {
        Phrase = null;
        CurrentIndex = 0;
    }
}