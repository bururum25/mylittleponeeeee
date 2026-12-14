namespace PonyQuiz;

public class Quiz
{
    public string Title { get; private set; }
    private readonly List<Question> _questions = new();
    public IReadOnlyList<Question> Questions => _questions;

    public Quiz(string title) => Title = title;

    public void AddQuestion(Question q) => _questions.Add(q);
    public Question GetQuestion(int index) => _questions[index];
}