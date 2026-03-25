namespace OOPlab20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int ConvertToSeconds(int hours, int minutes)
        {
            if (hours < 0)
                throw new ArgumentOutOfRangeException(nameof(hours),
                    "Кількість годин не може бути від'ємною.");
            if (minutes < 0 || minutes >= 60)
                throw new ArgumentOutOfRangeException(nameof(minutes),
                    "Хвилини мають бути в діапазоні 0..59.");

            return hours * 3600 + minutes * 60;
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                int hours = int.Parse(txtHours.Text);
                int minutes = int.Parse(txtMinutes.Text);

                int seconds = ConvertToSeconds(hours, minutes);

                txtOutput.AppendText($"{hours} год {minutes} хв = {seconds} секунд" +
                                     Environment.NewLine);
            }
            catch (FormatException)
            {
                txtOutput.AppendText("Помилка: введіть цілі числа для годин та хвилин." +
                                     Environment.NewLine);
            }
            catch (OverflowException)
            {
                txtOutput.AppendText("Помилка: введене число занадто велике або занадто мале." +
                                     Environment.NewLine);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                txtOutput.AppendText($"Помилка: {ex.Message}" + Environment.NewLine);
            }
            finally
            {
                txtOutput.AppendText("--- обробку завершено ---" + Environment.NewLine);
            }
        }
    }
}
