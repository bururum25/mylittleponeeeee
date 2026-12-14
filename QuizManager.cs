namespace PonyQuiz;

public class QuizManager
{
    private readonly IQuizStorage _storage;
    private List<Quiz> _quizzes = new();
    public IReadOnlyList<Quiz> Quizzes => _quizzes;

    public QuizManager(IQuizStorage storage) => _storage = storage;

    public void Load(string path) => _quizzes = _storage.Load(path);
    public void Save(string path) => _storage.Save(_quizzes, path);
    public void Add(Quiz quiz) => _quizzes.Add(quiz);
}