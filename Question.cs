using System.Text.Json.Serialization;

namespace PonyQuiz;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(SingleChoiceQuestion), "single")]
[JsonDerivedType(typeof(MultipleChoiceQuestion), "multiple")]
public abstract class Question
{
    public string Text { get; private set; }
    public string CorrectAnswer { get; protected set; }

    protected Question(string text, string correctAnswer)
    {
        Text = text;
        CorrectAnswer = correctAnswer;
    }

    public abstract bool CheckAnswer(string answer);
}