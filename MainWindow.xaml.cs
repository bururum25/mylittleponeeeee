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

        if (_manager.Quizzes.Count == 0)
        {
            // Викторина 1: Персонажи
            var characters = new Quiz("Персонажи");
            characters.AddQuestion(new SingleChoiceQuestion(
                "Как зовут главную пони-единорога?",
                "Твайлайт Спаркл",
                new List<string> { "Рарити", "Флаттершай", "Эпплджек" }));
            characters.AddQuestion(new SingleChoiceQuestion(
                "Кто из пони отвечает за погоду и облака?",
                "Рэйнбоу Дэш",
                new List<string> { "Эпплджек", "Пинки Пай", "Рарити" }));
            _manager.Add(characters);

            // Викторина 2: Флаттершай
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
                "Кем Флаттершай мечтает стать / кем работает?",
                "Ветеринаром / заботится о животных",
                new List<string> { "Пилотом", "Пекарем", "Библиотекарем" }));
            fluttershy.AddQuestion(new SingleChoiceQuestion(
                "Какой цвет шерсти у Флаттершай?",
                "Жёлтый",
                new List<string> { "Розовый", "Голубой", "Фиолетовый" }));
            _manager.Add(fluttershy);

            _manager.Save(DataPath);
        }

        RefreshList();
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
}