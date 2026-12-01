using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(menuName = "Quiz/Question")]
public class QuestionData : ScriptableObject
{
    [TextArea] public string statement;
    public string[] options;
    public int correctIndex;
    public Sprite Image;
}
