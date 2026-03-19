using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GradeCalculator
{
    public class ResultsForm : Form
    {
        private double[] grades;
        private Label lblAverage;
        private Label lblRemarks;
        private Label lblHighest;
        private Label lblLowest;
        private Button btnOk;

        public ResultsForm(double[] studentGrades)
        {
            grades = studentGrades;
            InitializeForm();
            CalculateAndDisplayResults();
        }

        private void InitializeForm()
        {
           
            this.Text = "Results";
            this.Size = new Size(300, 250);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            
            lblAverage = new Label
            {
                Location = new Point(20, 20),
                AutoSize = true,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            lblRemarks = new Label
            {
                Location = new Point(20, 50),
                AutoSize = true,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            lblHighest = new Label
            {
                Location = new Point(20, 80),
                AutoSize = true,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

            lblLowest = new Label
            {
                Location = new Point(20, 110),
                AutoSize = true,
                Font = new Font("Arial", 11, FontStyle.Bold)
            };

         
            btnOk = new Button
            {
                Text = "OK",
                Location = new Point(100, 150),
                Size = new Size(80, 30),
                BackColor = Color.FromArgb(52, 73, 94),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnOk.Click += (sender, e) => this.Close();

            
            this.Controls.Add(lblAverage);
            this.Controls.Add(lblRemarks);
            this.Controls.Add(lblHighest);
            this.Controls.Add(lblLowest);
            this.Controls.Add(btnOk);
        }

        private void CalculateAndDisplayResults()
        {
            if (grades == null || grades.Length == 0)
                return;

            
            double average = grades.Average();
            double highest = grades.Max();
            double lowest = grades.Min();
            string remarks = average >= 75 ? "Passed" : "Failed";

            
            lblAverage.Text = $"Average: {average:F0}";
            lblRemarks.Text = $"Remarks: {remarks}";
            lblRemarks.ForeColor = remarks == "Passed" ? Color.Green : Color.Red;
            lblHighest.Text = $"Highest: {highest:F0}";
            lblLowest.Text = $"Lowest: {lowest:F0}";
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // ResultsForm
            // 
            this.ClientSize = new System.Drawing.Size(284, 261);
            this.Name = "ResultsForm";
            this.Load += new System.EventHandler(this.ResultsForm_Load);
            this.ResumeLayout(false);

        }

        private void ResultsForm_Load(object sender, EventArgs e)
        {

        }
    }
}
