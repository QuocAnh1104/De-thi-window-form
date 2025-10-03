using System.Text.Json;           // .NET 5+ built-in JSON
using System.Text.Json.Serialization;
using System.IO;
using System.Collections.Generic;

namespace DeThi
{
    public partial class Form1 : Form
    {
        int totalSeconds = 5 * 60;
        int timeLeft;
        bool examStarted = false;

        private void Form1_Load(object sender, EventArgs e)
        {
            button_nopBai.Visible = false;          // only show after "Làm bài"
            button_next.Visible = false;
            label_countDown.Text = "05:00";      // initial display

            radio_Q1_co.AutoCheck = false;
            radio_Q1_khong.AutoCheck = false;

            radio_Q1_co.Checked = false;
            radio_Q1_khong.Checked = false;

            try
            {
                LoadQuestions(_questionsPath);
                _current = 0;
                ShowCurrentQuestion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Load questions failed");
            }

            userAnswers = new List<int>();
            for (int i = 0; i < _questions.Count; i++)
            {
                userAnswers.Add(-1);  // -1 means unanswered
            }

        }

        public Form1()
        {
            InitializeComponent();
        }

        // ----- Data models -----
        public class Question
        {
            [JsonPropertyName("id")] public int Id { get; set; }
            [JsonPropertyName("text")] public string Text { get; set; } = "";
            [JsonPropertyName("choices")] public List<string> Choices { get; set; } = new();
            [JsonPropertyName("correct")] public int Correct { get; set; }
        }

        // ----- Runtime state -----
        private List<Question> _questions = new();
        private int _current = 0;
        private string _questionsPath = @"C:\Users\quoca\Desktop\questions.json"; // put your folder/file here
        private List<int> userAnswers;


        private void LoadQuestions(string jsonPath)
        {
            if (!File.Exists(jsonPath))
                throw new FileNotFoundException("Questions file not found", jsonPath);

            var json = File.ReadAllText(jsonPath);
            _questions = JsonSerializer.Deserialize<List<Question>>(json)
                         ?? new List<Question>();

            if (_questions.Count == 0)
                throw new InvalidDataException("No questions in JSON.");
        }

        private void ShowCurrentQuestion()
        {
            if (_current < 0 || _current >= _questions.Count) return;

            var q = _questions[_current];

            // Bind to UI
            label_Q1.Text = q.Text;              // a label inside your groupbox
            radio_Q1_co.Text = q.Choices[0];
            radio_Q1_khong.Text = q.Choices[1];

            // keep both unselected until user acts
            radio_Q1_co.Checked = false;
            radio_Q1_khong.Checked = false;
        }

        private void button_lamBai_Click(object sender, EventArgs e)
        {
            examStarted = true;

            // reset state
            //radio_Q1_co.Checked = false;
            //radio_Q1_khong.Checked = false;

            // UI changes
            button_nopBai.Visible = true;
            button_next.Visible = true;
            button_lamBai.Enabled = false;

            radio_Q1_co.Checked = false;
            radio_Q1_khong.Checked = false;

            button_nopBai.Focus();

            // timer
            timeLeft = totalSeconds;
            label_countDown.Text = "05:00";
            timer1.Interval = 1000;
            timer1.Start();

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                int m = timeLeft / 60;
                int s = timeLeft % 60;
                label_countDown.Text = $"{m:00}:{s:00}";
            }
            else
            {
                timer1.Stop();
                MessageBox.Show("Hết giờ làm bài!", "Thông báo");
            }
        }

        private void button_nopBai_Click(object sender, EventArgs e)
        {
            if (!examStarted)
            {
                MessageBox.Show("Bạn chưa bắt đầu làm bài.");
                return;
            }

            bool timerWasRunning = timer1.Enabled;
            if (timerWasRunning) timer1.Stop();

            // Check if all questions are answered
            if (userAnswers.Contains(-1))
            {
                MessageBox.Show("Bạn chưa trả lời tất cả các câu hỏi.", "Nhắc nhở");
                return;
            }

            // Evaluate all questions
            bool allCorrect = true;
            for (int i = 0; i < _questions.Count; i++)
            {
                if (userAnswers[i] != _questions[i].Correct)
                {
                    allCorrect = false;
                    break;
                }
            }

            if (allCorrect)
            {
                MessageBox.Show("Chúc mừng! Bạn đã trả lời đúng tất cả câu hỏi!", "Kết quả");
            }
            else
            {
                MessageBox.Show("Bạn đã trả lời sai ít nhất một câu hỏi. Bài kiểm tra chưa đúng.", "Kết quả");
            }

            // Lock UI after submission
            button_nopBai.Enabled = false;
            button_next.Enabled = false;
            radio_Q1_co.Enabled = false;
            radio_Q1_khong.Enabled = false;
        }


        private void radio_Q1_co_Click(object sender, EventArgs e)
        {
            radio_Q1_co.Checked = true;
            radio_Q1_khong.Checked = false;

            if (_current < userAnswers.Count)
                userAnswers[_current] = 0;   // 0 = first choice
        }

        private void radio_Q1_khong_Click(object sender, EventArgs e)
        {
            radio_Q1_co.Checked = false;
            radio_Q1_khong.Checked = true;

            if (_current < userAnswers.Count)
                userAnswers[_current] = 1;   // 1 = second choice
        }

        private void button_next_Click(object sender, EventArgs e)
        {
            // Increment the current question index
            _current++;

            // Check if there are more questions
            if (_current < _questions.Count)
            {
                ShowCurrentQuestion();  // Show next question
            }
            else
            {
                MessageBox.Show("You've completed the quiz!", "End of Quiz");
                // Optionally, you can reset or disable further interaction
                button_next.Enabled = false;
            }
        }
    }
}
