using System.Windows;

namespace PonyQuiz;

public partial class AddQuizWindow : Window
{
    public string QuizTitle => TitleBox.Text;

    public AddQuizWindow() => InitializeComponent();

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleBox.Text))
        {
            MessageBox.Show("Введи название викторины");
            return;
        }
        DialogResult = true;
    }
}