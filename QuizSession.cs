namespace PonyQuiz;

public class QuizSession
{
    public event Action<Question, bool>? QuestionAnswered;
    public event Action<int, int>? QuizCompleted;

    private readonly Quiz _quiz;
    private int _index;
    private int _correct;

    public QuizSession(Quiz quiz) => _quiz = quiz;

    public Question CurrentQuestion => _quiz.GetQuestion(_index);
    public bool IsFinished => _index >= _quiz.Questions.Count;

    public void Answer(string answer)
    {
        bool ok = CurrentQuestion.CheckAnswer(answer);
        if (ok) _correct++;
        QuestionAnswered?.Invoke(CurrentQuestion, ok);
        _index++;
        if (IsFinished)
            QuizCompleted?.Invoke(_correct, _quiz.Questions.Count);
    }
}