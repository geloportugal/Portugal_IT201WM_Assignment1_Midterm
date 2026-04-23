using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace GradeComputationSystem
{
    public partial class Form1 : Form
    {
        private readonly Dictionary<string, AssessmentControlSet> assessmentInputs = new Dictionary<string, AssessmentControlSet>();
        private readonly Dictionary<string, GroupSectionInfo> groupSections = new Dictionary<string, GroupSectionInfo>();

        public Form1()
        {
            InitializeComponent();
            BuildDynamicSections();
        }

        private void BuildDynamicSections()
        {
            BuildPrelimSection();
            BuildMidtermSection();
            BuildFinalsSection();
        }

        private void BuildPrelimSection()
        {
            AddSection(
                flpPrelim,
                "P_CLASS",
                "Class Performance (10%)",
                new[] { "Assignment 1", "Assignment 2", "Seatwork 1", "Seatwork 2", "Recitation 1", "Recitation 2" },
                0.10
            );

            AddSection(
                flpPrelim,
                "P_LAB",
                "Laboratory Exercise (10%)",
                new[] { "Lab 1", "Lab 2", "Lab 3", "Lab 4" },
                0.10
            );

            AddSection(
                flpPrelim,
                "P_QUIZ",
                "Quizzes (20%)",
                new[] { "Quiz 1", "Quiz 2", "Quiz 3" },
                0.20
            );

            AddSection(
                flpPrelim,
                "P_LABEXAM",
                "Lab Exam (20%)",
                new[] { "Lab Exam 1", "Lab Exam 2" },
                0.20
            );

            AddSection(
                flpPrelim,
                "P_WRITTEN",
                "Written Exam (40%)",
                new[] { "Midterm Exam" },
                0.40
            );
        }

        private void BuildMidtermSection()
        {
            AddSection(
                flpMidterm,
                "M_CLASS",
                "Class Performance (10%)",
                new[] { "Assignment 1", "Assignment 2", "Seatwork 1", "Seatwork 2", "Recitation 1", "Recitation 2" },
                0.10
            );

            AddSection(
                flpMidterm,
                "M_LAB",
                "Laboratory Exercise (10%)",
                new[] { "Lab 1", "Lab 2", "Lab 3", "Lab 4" },
                0.10
            );

            AddSection(
                flpMidterm,
                "M_QUIZ",
                "Quizzes (20%)",
                new[] { "Quiz 1", "Quiz 2", "Quiz 3" },
                0.20
            );

            AddSection(
                flpMidterm,
                "M_LABEXAM",
                "Lab Exam (20%)",
                new[] { "Lab Exam 1", "Lab Exam 2" },
                0.20
            );

            AddSection(
                flpMidterm,
                "M_WRITTEN",
                "Written Exam (40%)",
                new[] { "Midterm Exam" },
                0.40
            );
        }

        private void BuildFinalsSection()
        {
            AddSection(
                flpFinals,
                "F_CLASS",
                "Class Performance (5%)",
                new[] { "Assignment 1", "Assignment 2", "Seatwork 1", "Seatwork 2", "Recitation 1", "Recitation 2" },
                0.05
            );

            AddSection(
                flpFinals,
                "F_LAB",
                "Laboratory Exercise (10%)",
                new[] { "Lab 1", "Lab 2", "Lab 3", "Lab 4" },
                0.10
            );

            AddSection(
                flpFinals,
                "F_QUIZ",
                "Quizzes (20%)",
                new[] { "Quiz 1", "Quiz 2", "Quiz 3" },
                0.20
            );

            AddSection(
                flpFinals,
                "F_PROJECT",
                "Final Project (25%)",
                new[] { "Presentation", "Manuscript" },
                0.25
            );

            AddSection(
                flpFinals,
                "F_WRITTEN",
                "Written Exam (40%)",
                new[] { "Final Exam" },
                0.40
            );
        }

        private void AddSection(FlowLayoutPanel parent, string groupKey, string title, string[] assessmentNames, double weight)
        {
            GroupBox groupBox = new GroupBox
            {
                Text = title,
                Width = 510,
                Height = Math.Max(185, 110 + (assessmentNames.Length * 30)),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Padding = new Padding(10),
                Margin = new Padding(8),
                BackColor = Color.White
            };

            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = assessmentNames.Length + 2
            };

            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));

            table.Controls.Add(CreateHeaderLabel("Assessment"), 0, 0);
            table.Controls.Add(CreateHeaderLabel("Score"), 1, 0);
            table.Controls.Add(CreateHeaderLabel("Total"), 2, 0);
            table.Controls.Add(CreateHeaderLabel("Equivalent"), 3, 0);

            List<string> itemKeys = new List<string>();

            for (int i = 0; i < assessmentNames.Length; i++)
            {
                string itemKey = groupKey + "_ITEM_" + i;
                itemKeys.Add(itemKey);

                Label lblName = new Label
                {
                    Text = assessmentNames[i],
                    Anchor = AnchorStyles.Left,
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9F, FontStyle.Regular)
                };

                TextBox txtScore = CreateInputTextBox();
                TextBox txtTotal = CreateInputTextBox();
                TextBox txtEquivalent = CreateOutputTextBox();

                assessmentInputs[itemKey] = new AssessmentControlSet
                {
                    AssessmentName = assessmentNames[i],
                    ScoreTextBox = txtScore,
                    TotalTextBox = txtTotal,
                    ResultTextBox = txtEquivalent
                };

                table.Controls.Add(lblName, 0, i + 1);
                table.Controls.Add(txtScore, 1, i + 1);
                table.Controls.Add(txtTotal, 2, i + 1);
                table.Controls.Add(txtEquivalent, 3, i + 1);
            }

            Label lblAverage = new Label
            {
                Text = "Group Average",
                Anchor = AnchorStyles.Left,
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            TextBox txtAverage = CreateOutputTextBox();
            txtAverage.Name = "txt" + groupKey + "Average";

            table.Controls.Add(lblAverage, 0, assessmentNames.Length + 1);
            table.Controls.Add(new Label(), 1, assessmentNames.Length + 1);
            table.Controls.Add(new Label(), 2, assessmentNames.Length + 1);
            table.Controls.Add(txtAverage, 3, assessmentNames.Length + 1);

            groupSections[groupKey] = new GroupSectionInfo
            {
                GroupKey = groupKey,
                Weight = weight,
                AssessmentKeys = itemKeys,
                AverageTextBox = txtAverage
            };

            groupBox.Controls.Add(table);
            parent.Controls.Add(groupBox);
        }

        private Label CreateHeaderLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Anchor = AnchorStyles.Left,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
        }

        private TextBox CreateInputTextBox()
        {
            return new TextBox
            {
                Width = 80,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F)
            };
        }

        private TextBox CreateOutputTextBox()
        {
            return new TextBox
            {
                Width = 100,
                ReadOnly = true,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.FromArgb(245, 247, 250),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
        }

        private double ComputeGroupAverage(string groupKey)
        {
            GroupSectionInfo section = groupSections[groupKey];
            double[] results = new double[section.AssessmentKeys.Count];

            for (int i = 0; i < section.AssessmentKeys.Count; i++)
            {
                string itemKey = section.AssessmentKeys[i];
                AssessmentControlSet item = assessmentInputs[itemKey];

                try
                {
                    double score = double.Parse(item.ScoreTextBox.Text, CultureInfo.InvariantCulture);
                    double total = double.Parse(item.TotalTextBox.Text, CultureInfo.InvariantCulture);

                    if (score < 0 || total < 0)
                    {
                        MessageBox.Show(item.AssessmentName + ": values must not be negative.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        item.ScoreTextBox.Focus();
                        throw new ApplicationException("Negative value detected.");
                    }
                    else if (score > total)
                    {
                        MessageBox.Show(item.AssessmentName + ": score cannot be greater than total.", "Validation Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        item.ScoreTextBox.Focus();
                        throw new ApplicationException("Score greater than total.");
                    }
                    else if (total == 0)
                    {
                        throw new DivideByZeroException();
                    }
                    else
                    {
                        double equivalent = (score / total) * 60 + 40;
                        results[i] = equivalent;
                        item.ResultTextBox.Text = equivalent.ToString("F2");
                    }
                }
                catch (FormatException)
                {
                    MessageBox.Show("Please enter valid numbers for " + item.AssessmentName + ".", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    item.ScoreTextBox.Focus();
                    throw;
                }
                catch (DivideByZeroException)
                {
                    MessageBox.Show(item.AssessmentName + ": total score cannot be zero.", "Input Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    item.TotalTextBox.Focus();
                    throw;
                }
            }

            double average = 0;
            for (int i = 0; i < results.Length; i++)
            {
                average += results[i];
            }

            average /= results.Length;
            section.AverageTextBox.Text = average.ToString("F2");
            return average;
        }

        private double ComputePrelim()
        {
            double classPerformance = ComputeGroupAverage("P_CLASS");
            double labExercise = ComputeGroupAverage("P_LAB");
            double quizzes = ComputeGroupAverage("P_QUIZ");
            double labExam = ComputeGroupAverage("P_LABEXAM");
            double writtenExam = ComputeGroupAverage("P_WRITTEN");

            double prelim =
                (classPerformance * 0.10) +
                (labExercise * 0.10) +
                (quizzes * 0.20) +
                (labExam * 0.20) +
                (writtenExam * 0.40);

            txtPrelimGrade.Text = prelim.ToString("F2");
            return prelim;
        }

        private double ComputeMidterm()
        {
            double classPerformance = ComputeGroupAverage("M_CLASS");
            double labExercise = ComputeGroupAverage("M_LAB");
            double quizzes = ComputeGroupAverage("M_QUIZ");
            double labExam = ComputeGroupAverage("M_LABEXAM");
            double writtenExam = ComputeGroupAverage("M_WRITTEN");

            double midterm =
                (classPerformance * 0.10) +
                (labExercise * 0.10) +
                (quizzes * 0.20) +
                (labExam * 0.20) +
                (writtenExam * 0.40);

            txtMidtermGrade.Text = midterm.ToString("F2");
            return midterm;
        }

        private double ComputeFinals()
        {
            double classPerformance = ComputeGroupAverage("F_CLASS");
            double labExercise = ComputeGroupAverage("F_LAB");
            double quizzes = ComputeGroupAverage("F_QUIZ");
            double finalProject = ComputeGroupAverage("F_PROJECT");
            double writtenExam = ComputeGroupAverage("F_WRITTEN");

            double finals =
                (classPerformance * 0.05) +
                (labExercise * 0.10) +
                (quizzes * 0.20) +
                (finalProject * 0.25) +
                (writtenExam * 0.40);

            txtFinalsGrade.Text = finals.ToString("F2");
            return finals;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {
                double prelim = ComputePrelim();
                double midterm = ComputeMidterm();
                double finals = ComputeFinals();

                double finalGrade =
                    (prelim * 0.33) +
                    (midterm * 0.33) +
                    (finals * 0.33);

                txtFinalComputedGrade.Text = finalGrade.ToString("F2");

                if (finalGrade >= 75)
                {
                    lblRemarks.Text = "Remarks: PASSED";
                    lblRemarks.ForeColor = Color.SeaGreen;
                }
                else
                {
                    lblRemarks.Text = "Remarks: FAILED";
                    lblRemarks.ForeColor = Color.Firebrick;
                }
            }
            catch (Exception)
            {
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (AssessmentControlSet item in assessmentInputs.Values)
            {
                item.ScoreTextBox.Clear();
                item.TotalTextBox.Clear();
                item.ResultTextBox.Clear();
            }

            foreach (GroupSectionInfo section in groupSections.Values)
            {
                section.AverageTextBox.Clear();
            }

            txtPrelimGrade.Clear();
            txtMidtermGrade.Clear();
            txtFinalsGrade.Clear();
            txtFinalComputedGrade.Clear();
            lblRemarks.Text = "Remarks:";
            lblRemarks.ForeColor = Color.FromArgb(45, 45, 45);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }

    public class AssessmentControlSet
    {
        public string AssessmentName { get; set; }
        public TextBox ScoreTextBox { get; set; }
        public TextBox TotalTextBox { get; set; }
        public TextBox ResultTextBox { get; set; }
    }

    public class GroupSectionInfo
    {
        public string GroupKey { get; set; }
        public double Weight { get; set; }
        public List<string> AssessmentKeys { get; set; }
        public TextBox AverageTextBox { get; set; }
    }
}
