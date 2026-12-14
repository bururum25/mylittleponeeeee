using System.IO;
using System.Text.Json;

namespace PonyQuiz;

public class JsonQuizStorage : IQuizStorage
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true
    };

    public List<Quiz> Load(string path)
    {
        if (!File.Exists(path)) return new List<Quiz>();
        string json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<Quiz>>(json, _options) ?? new List<Quiz>();
    }

    public void Save(List<Quiz> quizzes, string path)
    {
        string json = JsonSerializer.Serialize(quizzes, _options);
        File.WriteAllText(path, json);
    }
}