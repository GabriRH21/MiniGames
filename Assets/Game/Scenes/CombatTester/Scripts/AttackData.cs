using UnityEngine;

[CreateAssetMenu(menuName = "Combat/Attack Data")]
public class AttackData : ScriptableObject
{
    public string AttackName;
    public int Damage;
    public CombatPhrase Phrase;
}
