using System.Windows;

namespace PonyQuiz;

public partial class AddQuestionWindow : Window
{
    public string QuestionText => QuestionBox.Text;
    public string CorrectAnswer => CorrectBox.Text;
    public List<string> WrongAnswers =>
        WrongBox.Text.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim()).ToList();

    public AddQuestionWindow() => InitializeComponent();

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(QuestionBox.Text) ||
            string.IsNullOrWhiteSpace(CorrectBox.Text))
        {
            MessageBox.Show("Заполни вопрос и правильный ответ");
            return;
        }
        DialogResult = true;
    }
}