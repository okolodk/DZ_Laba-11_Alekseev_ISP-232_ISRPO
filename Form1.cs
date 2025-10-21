using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DZ_Laba_11_Alekseev_ISP_232_ISRPO
{
    public partial class Form1 : Form
    {
        private string[] word = { "мышь", "надя", "банан", "компьютер", "телефон", "пульт", "окно" };
        private Random random = new Random();

        private int correctCount = 0;
        private int incorrectCount = 0;
        public Form1()
        {
            InitializeComponent();
            LoadNewWord();
            textBoxInput.Focus();
        }

        private void LoadNewWord()
        {
            string words = word[random.Next(word.Length)];
            labelWord.Text = words;
            textBoxInput.Clear();
        }


        private void textBoxInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string userInput = textBoxInput.Text.Trim().ToLower();
                string currentWord = labelWord.Text.ToLower();

                if (userInput == currentWord)
                {
                    correctCount++;
                    labelCorrect.Text = $"Правильных слов : {correctCount}";
                }
                else
                {
                   
                    incorrectCount++;
                    labelLncorrect.Text = $"Не правильных слов : {incorrectCount}";

                }
                LoadNewWord();
                textBoxInput.Focus();
            }
        }
    }
}
