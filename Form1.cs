using System;
using System.Drawing;
using System.Windows.Forms;

namespace SimpleCalculatorGUI;

public partial class Form1 : Form
{
    private readonly TextBox display = new();
    private bool hasResult;
    private bool isError;

    public Form1()
    {
        InitializeComponent();
        InitializeCalculator();
    }

    private void InitializeCalculator()
    {
        Text = "Simple Calculator";
        ClientSize = new Size(340, 420);
        MinimumSize = new Size(300, 400);
        StartPosition = FormStartPosition.CenterScreen;
        KeyPreview = true;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(12),
            ColumnCount = 1, RowCount = 2
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        display.Dock = DockStyle.Fill;
        display.ReadOnly = true;
        display.TextAlign = HorizontalAlignment.Right;
        display.Font = new Font("Segoe UI", 20);
        display.AccessibleName = "Calculator display";
        display.TabStop = false;
        layout.Controls.Add(display, 0, 0);

        var keypad = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 5
        };
        for (int i = 0; i < 4; i++)
            keypad.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        for (int i = 0; i < 5; i++)
            keypad.RowStyles.Add(new RowStyle(SizeType.Percent, 20));

        string[] keys = { "C", "⌫", "", "/", "7", "8", "9", "*",
            "4", "5", "6", "-", "1", "2", "3", "+", "0", ".", "=", "" };
        for (int i = 0; i < keys.Length; i++)
        {
            string key = keys[i];
            if (key.Length == 0) continue;
            var button = new Button
            {
                Text = key, Dock = DockStyle.Fill, Font = new Font("Segoe UI", 15),
                AccessibleName = key == "⌫" ? "Backspace" : key == "C" ? "Clear" : key
            };
            button.Click += (_, _) => Press(key);
            keypad.Controls.Add(button, i % 4, i / 4);
        }
        layout.Controls.Add(keypad, 0, 1);
        Controls.Add(layout);

        KeyPress += (_, e) =>
        {
            char key = e.KeyChar;
            if (key is >= '0' and <= '9' or '+' or '-' or '*' or '/' or '.' or ',' or '=')
            {
                Press(key == ',' ? "." : key.ToString());
                e.Handled = true;
            }
        };
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape) Press("C");
            else if (e.KeyCode == Keys.Back) Press("⌫");
            else if (e.KeyCode == Keys.Enter) Press("=");
            else return;
            e.Handled = true;
            e.SuppressKeyPress = true;
        };
    }

    private void Press(string key)
    {
        if (key == "C" || isError)
        {
            display.Clear();
            hasResult = isError = false;
            if (key is "C" or "=" or "⌫") return;
        }

        if (key == "⌫")
        {
            if (display.Text.Length > 0)
                display.Text = display.Text[..^1];
            hasResult = false;
            return;
        }

        if (key == "=")
        {
            if (display.Text.Length == 0) return;
            hasResult = CalculatorEngine.TryEvaluate(display.Text, out string result);
            display.Text = result;
            isError = !hasResult;
            return;
        }

        bool isOperator = key is "+" or "-" or "*" or "/";
        if (hasResult && !isOperator) display.Clear();
        hasResult = false;

        if (isOperator)
        {
            if (display.Text.Length == 0 && key != "-") return;
            if (display.Text.Length > 0 && "+-*/".Contains(display.Text[^1]))
            {
                if (display.Text.Length == 1 && display.Text == "-") return;
                display.Text = display.Text[..^1];
            }
        }

        if (key == ".")
        {
            string operand = display.Text.Split('+', '-', '*', '/')[^1];
            if (operand.Contains('.')) return;
            if (operand.Length == 0) display.Text += "0";
        }
        if (display.Text.Length < 128)
            display.Text += key;
    }
}
