using UnityEngine;

[CreateAssetMenu(fileName = "MusicSet", menuName = "Scriptable Object/Music Set")]
public class MusicSet : ScriptableObject
{
    [Header("Stage")]
    public AudioClip stageMusic;

    [Header("Combat")]
    public AudioClip combatIntro;
    public AudioClip combatLoop;
    public AudioClip combatEnding;
}
