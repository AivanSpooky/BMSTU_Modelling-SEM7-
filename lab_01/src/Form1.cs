using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FleetComplete.Geocoder;
using static lab_01.Cities;

namespace lab_01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 7;
            dataGridView1.RowCount = 11;
            // Заголовки столбцов
            string[] columnHeaders = { "Табличный 1 знак", "Табличный 2 знака", "Табличный 3 знака",
                                    "Алгоритмический 1 знак", "Алгоритмический 2 знака", "Алгоритмический 3 знака",
                                    "Ручной 1 знак" };
            for (int i = 0; i < 7; i++)
            {
                dataGridView1.Columns[i].HeaderText = columnHeaders[i];
                dataGridView1.Columns[i].Width = 120;
                dataGridView1.Columns[i].ReadOnly = (i != 6);
            }
            dataGridView1.Rows[10].ReadOnly = true;

            string originalDigits = "123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890";
            int tabIndex = 0;
            // Заполнение табличного
            // 1 знак
            for (int row = 0; row < 10; row++)
            {
                char d = originalDigits[tabIndex++];
                dataGridView1[0, row].Value = d.ToString();
            }
            // 2 знака
            for (int row = 0; row < 10; row++)
            {
                string s = originalDigits[tabIndex++].ToString() + originalDigits[tabIndex++].ToString();
                dataGridView1[1, row].Value = s;
            }
            // 3 знака
            for (int row = 0; row < 10; row++)
            {
                string s = originalDigits[tabIndex++].ToString() + originalDigits[tabIndex++].ToString() + originalDigits[tabIndex++].ToString();
                dataGridView1[2, row].Value = s;
            }
            // Алгоритмический
            LCG rng = new LCG(42);
            for (int row = 0; row < 10; row++)
            {
                int d = rng.NextDigit();
                dataGridView1[3, row].Value = d.ToString();
            }
            for (int row = 0; row < 10; row++)
            {
                int d1 = rng.NextDigit();
                int d2 = rng.NextDigit();
                dataGridView1[4, row].Value = d1.ToString() + d2.ToString();
            }
            for (int row = 0; row < 10; row++)
            {
                int d1 = rng.NextDigit();
                int d2 = rng.NextDigit();
                int d3 = rng.NextDigit();
                dataGridView1[5, row].Value = d1.ToString() + d2.ToString() + d3.ToString();
            }
            for (int col = 0; col < 6; col++)
            {
                double score = CalculateRandomness(col);
                dataGridView1[col, 10].Value = score.ToString("0.000");
            }
            dataGridView1.CellBeginEdit += dataGridView1_CellBeginEdit;
            dataGridView1.CellValidating += dataGridView1_CellValidating;
            dataGridView1.CellEndEdit += dataGridView1_CellEndEdit;
        }

        private void dataGridView1_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex < 10)
                dataGridView1[6, 10].Value = "";
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex < 10)
            {
                string value = e.FormattedValue.ToString();
                if (value.Length != 1 || !char.IsDigit(value[0]))
                {
                    MessageBox.Show("Введите только одну цифру от 0 до 9!");
                    e.Cancel = true;
                }
            }
        }

        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 6 && e.RowIndex < 10)
                UpdateManualCriterion();
        }

        private void UpdateManualCriterion()
        {
            bool allFilled = true;
            for (int row = 0; row < 10; row++)
            {
                if (dataGridView1[6, row].Value == null || string.IsNullOrEmpty(dataGridView1[6, row].Value.ToString()))
                {
                    allFilled = false;
                    break;
                }
            }
            if (allFilled)
            {
                double score = CalculateRandomness(6);
                dataGridView1[6, 10].Value = score.ToString("0.000");
            }
            else
                dataGridView1[6, 10].Value = "";
        }

        private double CalculateRandomness(int col)
        {
            List<int> digits = new List<int>();
            int signs = (col == 0 || col == 3 || col == 6) ? 1 : (col == 1 || col == 4) ? 2 : 3;
            for (int row = 0; row < 10; row++)
            {
                string val = dataGridView1[col, row].Value?.ToString() ?? "";
                if (val.Length != signs) continue;
                foreach (char c in val)
                    digits.Add(c - '0');
            }
            if (digits.Count < 2) return 0;

            bool[] isNorth = new bool[10];
            for (int i = 0; i < 10; i++)
            {
                City city = (City)i;
                double latitude = GetLatitude(city);
                isNorth[i] = latitude > 50.0;
            }

            List<bool> binary = new List<bool>();
            foreach (int d in digits)
                binary.Add(isNorth[d]);

            int n = binary.Count;
            int n1 = binary.Count(b => b); // Север
            int n0 = n - n1; // Юг
            int runs = 1;
            for (int i = 1; i < n; i++)
                if (binary[i] != binary[i - 1]) runs++;
            if (n0 == 0 || n1 == 0) return 0; // Не случайно, все одно
            double exp = 2.0 * n0 * n1 / n + 1;
            double var = 2.0 * n0 * n1 * (2.0 * n0 * n1 - n) / (n * n * (n - 1));
            if (var <= 0) return 1;
            double z = (runs - exp) / Math.Sqrt(var);

            double score = 1.0 / (1.0 + Math.Abs(z));
            return score;
        }
    }
}