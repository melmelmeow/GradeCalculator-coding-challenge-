using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GradeCalculator
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public double Grade { get; set; }

        public Student(int id, string name, double grade)
        {
            StudentId = id;
            StudentName = name;
            Grade = grade;
        }
    }

    public partial class Form1 : Form
    {
        
        private Student[] students;
        private TextBox[] gradeTextBoxes;
        private Label[] scoreLabels;
        private NumericUpDown nudNumberOfStudents;
        private Button btnStart;
        private Button btnCompute;
        private Button btnOk;
        private FlowLayoutPanel inputPanel;
        private TableLayoutPanel mainLayout;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Grade Calculator";
            this.Size = new Size(400, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;

            CreateLayout();
        }

        private void CreateLayout()
        {
            
            mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(10),
                BackColor = Color.White
            };

            
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Top panel
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50)); // Button panel
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); // Input panel
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Bottom panel

            
            Panel topPanel = new Panel { Dock = DockStyle.Fill, Height = 40 };

            Label lblEnterNumber = new Label
            {
                Text = "Enter number",
                Location = new Point(10, 10),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            nudNumberOfStudents = new NumericUpDown
            {
                Location = new Point(120, 8),
                Minimum = 1,
                Maximum = 20,
                Value = 5,
                Width = 60
            };

            topPanel.Controls.Add(lblEnterNumber);
            topPanel.Controls.Add(nudNumberOfStudents);
            mainLayout.Controls.Add(topPanel, 0, 0);

            
            Panel buttonPanel = new Panel { Dock = DockStyle.Fill, Height = 50 };

            btnStart = new Button
            {
                Text = "Start",
                Location = new Point(10, 10),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(52, 152, 219),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnStart.Click += BtnStart_Click;

            btnCompute = new Button
            {
                Text = "Compute",
                Location = new Point(100, 10),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(46, 204, 113),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnCompute.Click += BtnCompute_Click;

            buttonPanel.Controls.Add(btnStart);
            buttonPanel.Controls.Add(btnCompute);
            mainLayout.Controls.Add(buttonPanel, 0, 1);

            
            inputPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            
            Panel headerPanel = new Panel
            {
                Width = 350,
                Height = 30,
                Margin = new Padding(5)
            };

            Label lblGradeHeader = new Label
            {
                Text = "Grade",
                Location = new Point(100, 5),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            Label lblScoreHeader = new Label
            {
                Text = "Score",
                Location = new Point(210, 5),
                AutoSize = true,
                Font = new Font("Arial", 10, FontStyle.Bold)
            };

            headerPanel.Controls.Add(lblGradeHeader);
            headerPanel.Controls.Add(lblScoreHeader);
            inputPanel.Controls.Add(headerPanel);

            mainLayout.Controls.Add(inputPanel, 0, 2);

            
            Panel bottomPanel = new Panel { Dock = DockStyle.Fill, Height = 40 };

            btnOk = new Button
            {
                Text = "CLOSE",
                Location = new Point(150, 5),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                Font =  new Font("Arial", 9, FontStyle.Bold)
            };
            btnOk.Click += (s, e) => Application.Exit();

            bottomPanel.Controls.Add(btnOk);
            mainLayout.Controls.Add(bottomPanel, 0, 3);

            
            this.Controls.Add(mainLayout);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            
            while (inputPanel.Controls.Count > 1)
            {
                inputPanel.Controls.RemoveAt(1);
            }

            int numberOfStudents = (int)nudNumberOfStudents.Value;

            students = new Student[numberOfStudents];
            gradeTextBoxes = new TextBox[numberOfStudents];
            scoreLabels = new Label[numberOfStudents];

            for (int i = 0; i < numberOfStudents; i++)
            {
                
                Panel rowPanel = new Panel
                {
                    Width = 350,
                    Height = 35,
                    Margin = new Padding(5)
                };

               
                Label lblStudent = new Label
                {
                    Text = $"{i + 1 }.",
                    Location = new Point(5, 8),
                    AutoSize = true,
                    Font = new Font("Arial", 9)
                };

                
                gradeTextBoxes[i] = new TextBox
                {
                    Location = new Point(100, 5),
                    Width = 80,
                    Name = $"txtGrade{i}"
                };

                
                scoreLabels[i] = new Label
                {
                    Text = "",
                    Location = new Point(200, 8),
                    AutoSize = true,
                    Font = new Font("Arial", 9, FontStyle.Bold)
                };

                rowPanel.Controls.Add(lblStudent);
                rowPanel.Controls.Add(gradeTextBoxes[i]);
                rowPanel.Controls.Add(scoreLabels[i]);
                inputPanel.Controls.Add(rowPanel);
            }

            btnCompute.Enabled = true;
        }

        private void BtnCompute_Click(object sender, EventArgs e)
        {
            
            bool allValid = true;
            double[] grades = new double[students.Length];

            for (int i = 0; i < students.Length; i++)
            {
                students[i] = new Student(i + 1, $"Student #{i + 1}", 0);

                if (string.IsNullOrWhiteSpace(gradeTextBoxes[i].Text))
                {
                    scoreLabels[i].Text = "Required!";
                    scoreLabels[i].ForeColor = Color.Red;
                    allValid = false;
                }
                else if (!double.TryParse(gradeTextBoxes[i].Text, out double grade))
                {
                    scoreLabels[i].Text = "Invalid!";
                    scoreLabels[i].ForeColor = Color.Red;
                    allValid = false;
                }
                else if (grade < 0 || grade > 100)
                {
                    scoreLabels[i].Text = "0-100 only!";
                    scoreLabels[i].ForeColor = Color.Red;
                    allValid = false;
                }
                else
                {
                    students[i].Grade = grade;
                    grades[i] = grade;
                    scoreLabels[i].Text = grade.ToString("F0");
                    scoreLabels[i].ForeColor = Color.Green;
                }
            }

            if (allValid)
            {
                
                ResultsForm resultsForm = new ResultsForm(grades);
                resultsForm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Please correct all invalid entries.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
