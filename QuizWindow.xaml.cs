using System.Windows;
using System.Windows.Controls;

namespace PonyQuiz;

public partial class QuizWindow : Window
{
    private readonly QuizSession _session;

    public QuizWindow(Quiz quiz)
    {
        InitializeComponent();
        _session = new QuizSession(quiz);
        _session.QuizCompleted += (correct, total) =>
        {
            MessageBox.Show($"Результат: {correct} из {total}");
            Close();
        };
        LoadQuestion();
    }

    private void LoadQuestion()
    {
        var q = _session.CurrentQuestion;
        QuestionText.Text = q.Text;
        AnswersList.Items.Clear();

        List<string> options = q switch
        {
            SingleChoiceQuestion sc => sc.WrongAnswers.Append(sc.CorrectAnswer).ToList(),
            MultipleChoiceQuestion mc => mc.CorrectAnswers.Concat(mc.WrongAnswers).ToList(),
            _ => new List<string>()
        };

        foreach (var opt in options.OrderBy(_ => Guid.NewGuid()))
        {
            AnswersList.Items.Add(new RadioButton
            {
                Content = opt,
                Margin = new Thickness(4)
            });
        }
    }

    private void Answer_Click(object sender, RoutedEventArgs e)
    {
        var selected = AnswersList.Items.OfType<RadioButton>()
            .FirstOrDefault(r => r.IsChecked == true);
        if (selected == null) return;

        _session.Answer(selected.Content?.ToString() ?? string.Empty);
        FeedbackText.Text = "Ответ принят";
        if (!_session.IsFinished) LoadQuestion();
    }
}