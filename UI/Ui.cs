using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter.UI;

public static class Ui
{
    public static readonly Color Navy = Color.FromArgb(24, 57, 88);
    public static readonly Color Blue = Color.FromArgb(35, 112, 165);
    public static readonly Color Pale = Color.FromArgb(242, 247, 251);

    public static Label Label(string text, int size = 11, bool bold = false)
        => new() { Text = text, AutoSize = true, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), ForeColor = Navy, RightToLeft = RightToLeft.Yes, Margin = new Padding(6) };

    public static Button Button(string text)
        => new() { Text = text, AutoSize = true, BackColor = Blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10, FontStyle.Bold), Padding = new Padding(12, 7, 12, 7), Margin = new Padding(6) };

    public static TextBox TextBox(bool password = false)
        => new() { Font = new Font("Segoe UI", 11), Width = 240, UseSystemPasswordChar = password, TextAlign = HorizontalAlignment.Right, Margin = new Padding(6) };

    public static ComboBox Combo()
        => new() { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10), Width = 180, RightToLeft = RightToLeft.Yes, Margin = new Padding(6) };

    public static DataGridView Grid()
        => new() { Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, RowHeadersVisible = false, RightToLeft = RightToLeft.Yes, SelectionMode = DataGridViewSelectionMode.FullRowSelect };
}
