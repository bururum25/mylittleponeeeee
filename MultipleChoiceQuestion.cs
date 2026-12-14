namespace PonyQuiz;

public class MultipleChoiceQuestion : Question
{
    public List<string> CorrectAnswers { get; private set; }
    public List<string> WrongAnswers { get; private set; }

    public MultipleChoiceQuestion(string text, List<string> correctAnswers, List<string> wrongAnswers)
        : base(text, string.Join("; ", correctAnswers))
    {
        CorrectAnswers = correctAnswers;
        WrongAnswers = wrongAnswers;
    }

    public override bool CheckAnswer(string answer)
    {
        var given = answer.Split(';').Select(s => s.Trim()).OrderBy(s => s).ToList();
        var expected = CorrectAnswers.OrderBy(s => s).ToList();
        return given.SequenceEqual(expected);
    }
}