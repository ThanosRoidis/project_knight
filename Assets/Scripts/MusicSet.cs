using UnityEngine;

[CreateAssetMenu(fileName = "MusicSet", menuName = "Scriptable Objects/Music Set")]
public class MusicSet : ScriptableObject
{
    [Header("Stage")]
    public AudioClip stageMusic;

    [Header("Combat")]
    public AudioClip combatIntro;
    public AudioClip combatLoop;
    public AudioClip combatEnding;
}
