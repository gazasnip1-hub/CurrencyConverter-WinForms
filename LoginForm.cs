using CurrencyConverter.UI;

namespace CurrencyConverter;

public sealed class LoginForm : Form
{
    private readonly TextBox _user = Ui.TextBox();
    private readonly TextBox _pass = Ui.TextBox(true);

    public LoginForm()
    {
        Text = "Currency Converter Application";
        StartPosition = FormStartPosition.CenterScreen;
        Size = new Size(520, 390);
        MinimumSize = new Size(420, 340);
        BackColor = Ui.Pale;
        RightToLeft = RightToLeft.Yes;
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6, Padding = new Padding(35), BackColor = Color.White };
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 24));
        for (int i = 0; i < 4; i++) panel.RowStyles.Add(new RowStyle(SizeType.Percent, 15));
        panel.RowStyles.Add(new RowStyle(SizeType.Percent, 16));
        var title = Ui.Label("نظام تحويل العملات", 22, true);
        title.Anchor = AnchorStyles.None;
        panel.Controls.Add(title, 0, 0);
        AddField(panel, "اسم المستخدم", _user, 1);
        AddField(panel, "كلمة المرور", _pass, 2);
        var login = Ui.Button("تسجيل الدخول");
        login.Dock = DockStyle.Fill;
        login.Click += (_, _) =>
        {
            if (_user.Text.Trim() == "Admin" && _pass.Text == "123")
            {
                Hide();
                using var main = new MainForm();
                main.ShowDialog();
                Close();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _pass.Clear();
                _pass.Focus();
            }
        };
        panel.Controls.Add(login, 0, 4);
        var hint = Ui.Label("بيانات الدخول التعليمية: Admin / 123", 9);
        hint.Anchor = AnchorStyles.None;
        panel.Controls.Add(hint, 0, 5);
        Controls.Add(panel);
    }

    private static void AddField(TableLayoutPanel panel, string caption, Control input, int row)
    {
        var wrap = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false };
        wrap.Controls.Add(Ui.Label(caption));
        wrap.Controls.Add(input);
        panel.Controls.Add(wrap, 0, row);
    }
}
