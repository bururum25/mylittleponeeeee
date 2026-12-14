namespace PonyQuiz;

public interface IQuizStorage
{
    List<Quiz> Load(string path);
    void Save(List<Quiz> quizzes, string path);
}