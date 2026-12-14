using System.Windows;
using System.Windows.Controls;

namespace PonyQuiz;

public partial class QuizWindow : Window
{
    private readonly QuizSession _session;
    private readonly RadioButton[] _radios;

    public QuizWindow(Quiz quiz)
    {
        InitializeComponent();
        _session = new QuizSession(quiz);
        _session.QuizCompleted += (correct, total) =>
        {
            MessageBox.Show($"Результат: {correct} из {total}");
            Close();
        };
        _radios = new RadioButton[4];
        LoadQuestion();
    }

    private void LoadQuestion()
    {
        var q = _session.CurrentQuestion;
        QuestionText.Text = q.Text;
        AnswersList.Items.Clear();

        var options = q is SingleChoiceQuestion sc
            ? sc.WrongAnswers.Append(sc.CorrectAnswer).OrderBy(_ => Guid.NewGuid()).ToList()
            : ((MultipleChoiceQuestion)q).CorrectAnswers.Concat(((MultipleChoiceQuestion)q).WrongAnswers)
                .OrderBy(_ => Guid.NewGuid()).ToList();

        for (int i = 0; i < options.Count; i++)
        {
            var rb = new RadioButton { Content = options[i], Margin = new Thickness(4) };
            _radios[i] = rb;
            AnswersList.Items.Add(rb);
        }
    }

    private void Answer_Click(object sender, RoutedEventArgs e)
    {
        var selected = AnswersList.Items.OfType<RadioButton>().FirstOrDefault(r => r.IsChecked == true);
        if (selected == null) return;
        _session.Answer(selected.Content.ToString()!);
        FeedbackText.Text = "Ответ принят";
        if (!_session.IsFinished) LoadQuestion();
    }
}