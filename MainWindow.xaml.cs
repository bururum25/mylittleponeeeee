using System.Windows;

namespace PonyQuiz;

public partial class MainWindow : Window
{
    private readonly QuizManager _manager;
    private const string DataPath = "quizzes.json";

    public MainWindow()
    {
        InitializeComponent();
        _manager = new QuizManager(new JsonQuizStorage());
        _manager.Load(DataPath);

        EnsureDefaultQuizzes();
        RefreshList();
    }

    private void EnsureDefaultQuizzes()
    {
        if (!_manager.Quizzes.Any(q => q.Title == "Персонажи"))
        {
            var characters = new Quiz("Персонажи");
            characters.AddQuestion(new SingleChoiceQuestion(
                "Как зовут главную пони-единорога?",
                "Твайлайт Спаркл",
                new List<string> { "Рарити", "Флаттершай", "Эпплджек" }));
            characters.AddQuestion(new SingleChoiceQuestion(
                "Кто из пони отвечает за погоду и облака?",
                "Рэйнбоу Дэш",
                new List<string> { "Эпплджек", "Пинки Пай", "Рарити" }));
            characters.AddQuestion(new SingleChoiceQuestion(
                "Кто из пони — фермер и выращивает яблоки?",
                "Эпплджек",
                new List<string> { "Рэрити", "Твайлайт Спаркл", "Пинки Пай" }));
            characters.AddQuestion(new SingleChoiceQuestion(
                "Кто из пони обожает вечеринки и сладости?",
                "Пинки Пай",
                new List<string> { "Флаттершай", "Рэйнбоу Дэш", "Рарити" }));
            characters.AddQuestion(new SingleChoiceQuestion(
                "Кто из пони — модельер и носит фиолетовую гриву?",
                "Рарити",
                new List<string> { "Эпплджек", "Твайлайт Спаркл", "Пинки Пай" }));
            _manager.Add(characters);
        }

        if (!_manager.Quizzes.Any(q => q.Title == "Флаттершай"))
        {
            var fluttershy = new Quiz("Флаттершай");
            fluttershy.AddQuestion(new SingleChoiceQuestion(
                "Какое животное — лучший друг Флаттершай?",
                "Кролик Энджел",
                new List<string> { "Сова", "Черепаха", "Кот" }));
            fluttershy.AddQuestion(new SingleChoiceQuestion(
                "Где живёт Флаттершай?",
                "В домике у леса",
                new List<string> { "В облачном замке", "На ферме", "В замке Кантерлота" }));
            fluttershy.AddQuestion(new SingleChoiceQuestion(
                "Какой элемент гармонии представляет Флаттершай?",
                "Доброта",
                new List<string> { "Смелость", "Честность", "Магия" }));
            fluttershy.AddQuestion(new SingleChoiceQuestion(
                "Кем Флаттершай работает?",
                "Заботится о животных",
                new List<string> { "Пилотом", "Пекарем", "Библиотекарем" }));
            fluttershy.AddQuestion(new SingleChoiceQuestion(
                "Какой цвет шерсти у Флаттершай?",
                "Жёлтый",
                new List<string> { "Розовый", "Голубой", "Фиолетовый" }));
            _manager.Add(fluttershy);
        }

        _manager.Save(DataPath);
    }

    private void RefreshList()
    {
        QuizList.ItemsSource = null;
        QuizList.ItemsSource = _manager.Quizzes.Select(q => q.Title).ToList();
    }

    private void StartQuiz_Click(object sender, RoutedEventArgs e)
    {
        int idx = QuizList.SelectedIndex;
        if (idx < 0) { MessageBox.Show("Выбери викторину"); return; }
        var quiz = _manager.Quizzes[idx];
        if (quiz.Questions.Count == 0)
        {
            MessageBox.Show("В этой викторине пока нет вопросов");
            return;
        }
        var window = new QuizWindow(quiz) { Owner = this };
        window.ShowDialog();
        StatsText.Text = $"Пройдено викторин: {idx + 1}";
    }

    private void AddQuestion_Click(object sender, RoutedEventArgs e)
    {
        int idx = QuizList.SelectedIndex;
        if (idx < 0) { MessageBox.Show("Выбери викторину"); return; }
        var dlg = new AddQuestionWindow() { Owner = this };
        if (dlg.ShowDialog() == true)
        {
            _manager.Quizzes[idx].AddQuestion(new SingleChoiceQuestion(
                dlg.QuestionText, dlg.CorrectAnswer, dlg.WrongAnswers));
            _manager.Save(DataPath);
        }
    }

    private void AddQuiz_Click(object sender, RoutedEventArgs e)
    {
        var dlg = new AddQuizWindow() { Owner = this };
        if (dlg.ShowDialog() == true)
        {
            _manager.Add(new Quiz(dlg.QuizTitle));
            _manager.Save(DataPath);
            RefreshList();
        }
    }
}