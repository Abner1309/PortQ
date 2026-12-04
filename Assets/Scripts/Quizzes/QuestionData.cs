using UnityEngine;
using UnityEngine.UI;

public abstract class QuestionData : ScriptableObject
{
    public string title;
    public Sprite image;
}

[CreateAssetMenu(menuName = "Quiz/Choice")]
public class ChoiceQuestion : QuestionData
{
    public string[] options;
    public int correctIndex;
}

[CreateAssetMenu(menuName = "Quiz/Compass")]
public class CompassQuestion : QuestionData
{
    [Range(0, 360)] public float targetAngle;
    public float tolerance = 15f;
}

[CreateAssetMenu(menuName = "Quiz/Sequence")]
public class SequenceQuestion : QuestionData
{
    public string[] eventsInOrder;
}

