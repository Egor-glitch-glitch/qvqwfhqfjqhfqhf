using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PasswordApp
{
    public partial class generator1 : Form
    {
        internal static class Program
        {
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new generator1());
            }
        }
    
    public generator1()
        {
            InitializeComponent();
        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            txtGeneratedPassword.Text = GeneratePassword((int)nudLength.Value, cmbComplexity.SelectedIndex);
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtGeneratedPassword.Text))
            {
                Clipboard.SetText(txtGeneratedPassword.Text);
                MessageBox.Show("Пароль скопирован в буфер обмена!", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtPasswordToCheck_TextChanged(object sender, EventArgs e)
        {
            string password = txtPasswordToCheck.Text;

            if (string.IsNullOrEmpty(password))
            {
                progressStrength.Value = 0;
                lblStrength.Text = "Сложность: 0%";
                return;
            }

            int score = 0;

            if (password.Length >= 12) score += 30;
            else if (password.Length >= 8) score += 20;
            else if (password.Length >= 6) score += 10;
            else score += 5;

            if (password.Any(char.IsDigit)) score += 20;
            if (password.Any(char.IsLower)) score += 15;
            if (password.Any(char.IsUpper)) score += 20;
            if (password.Any(c => !char.IsLetterOrDigit(c))) score += 25;

            var repeats = password.GroupBy(c => c).Where(g => g.Count() > 2).Count();
            score -= repeats * 5;

            score = Math.Max(0, Math.Min(100, score));

            progressStrength.Value = score;

            if (score < 30)
            {
                progressStrength.ForeColor = Color.Red;
                lblStrength.Text = $"Слабый: {score}%";
            }
            else if (score < 60)
            {
                progressStrength.ForeColor = Color.Orange;
                lblStrength.Text = $"Средний: {score}%";
            }
            else if (score < 80)
            {
                progressStrength.ForeColor = Color.YellowGreen;
                lblStrength.Text = $"Хороший: {score}%";
            }
            else
            {
                progressStrength.ForeColor = Color.Green;
                lblStrength.Text = $"Отличный: {score}%";
            }
        }

        private void cmbComplexity_SelectedIndexChanged(object sender, EventArgs e)
        {
            string complexity = cmbComplexity.SelectedItem.ToString();

            switch (complexity)
            {
                case "Простой":
                    nudLength.Minimum = 4;
                    nudLength.Value = 6;
                    break;
                case "Средний":
                    nudLength.Minimum = 6;
                    nudLength.Value = 8;
                    break;
                case "Сложный":
                    nudLength.Minimum = 8;
                    nudLength.Value = 12;
                    break;
            }
        }

        private string GeneratePassword(int length, int complexityIndex)
        {
            string chars = "";

            switch (complexityIndex)
            {
                case 0:
                    chars = "0123456789";
                    break;

                case 1: 
                    chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                    break;

                case 2: 
                    chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789!@#$%^&*";
                    break;
            }
            Random rand = new Random();
            char[] password = new char[length];

            for (int i = 0; i < length; i++)
            {
                password[i] = chars[rand.Next(chars.Length)];
            }

            return new string(password);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPasswordToCheck.Clear();
        }

        private void lblComplexity_Click(object sender, EventArgs e)
        {

        }

        private void lblStrength_Click(object sender, EventArgs e)
        {

        }
    }
}