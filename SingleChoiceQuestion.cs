namespace PonyQuiz;

public class SingleChoiceQuestion : Question
{
    public List<string> WrongAnswers { get; private set; }

    public SingleChoiceQuestion(string text, string correctAnswer, List<string> wrongAnswers)
        : base(text, correctAnswer)
    {
        WrongAnswers = wrongAnswers;
    }

    public override bool CheckAnswer(string answer) =>
        string.Equals(answer, CorrectAnswer, StringComparison.OrdinalIgnoreCase);
}