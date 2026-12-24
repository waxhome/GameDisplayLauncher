using System.Diagnostics;

namespace GameDisplayLauncher;

internal sealed class LauncherForm : Form
{
    private readonly TextBox pathBox = new() { Dock = DockStyle.Fill };
    private readonly ComboBox displayBox = new() { DropDownStyle = ComboBoxStyle.DropDownList, Dock = DockStyle.Fill };
    private readonly RadioButton native = new() { Text = "Native — не менять основной дисплей", Checked = true, AutoSize = true };
    private readonly RadioButton compatibility = new() { Text = "Compatibility — временно сделать ТВ основным", AutoSize = true };
    private readonly NumericUpDown waitBox = new() { Minimum = 5, Maximum = 180, Value = 45, Width = 80 };
    private readonly Label status = new() { AutoSize = true };

    public LauncherForm()
    {
        Text = "Game Display Launcher";
        Width = 650; Height = 300;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 3, RowCount = 8 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90));
        Controls.Add(layout);

        layout.Controls.Add(new Label { Text = "Ярлык игры или EXE:", AutoSize = true }, 0, 0);
        layout.SetColumnSpan(layout.GetControlFromPosition(0, 0)!, 3);
        layout.Controls.Add(pathBox, 0, 1); layout.SetColumnSpan(pathBox, 2);
        var browse = new Button { Text = "Обзор…", Dock = DockStyle.Fill };
        browse.Click += (_, _) => Browse();
        layout.Controls.Add(browse, 2, 1);

        layout.Controls.Add(new Label { Text = "Целевой дисплей:", AutoSize = true }, 0, 2);
        layout.SetColumnSpan(layout.GetControlFromPosition(0, 2)!, 3);
        layout.Controls.Add(displayBox, 0, 3); layout.SetColumnSpan(displayBox, 3);

        layout.Controls.Add(native, 0, 4); layout.SetColumnSpan(native, 3);
        layout.Controls.Add(compatibility, 0, 5); layout.SetColumnSpan(compatibility, 3);

        var bottom = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        bottom.Controls.Add(new Label { Text = "Ожидание окна (сек.):", AutoSize = true, Padding = new Padding(0, 7, 0, 0) });
        bottom.Controls.Add(waitBox);
        var launch = new Button { Text = "Запустить игру", AutoSize = true };
        launch.Click += (_, _) => Launch();
        bottom.Controls.Add(launch);
        layout.Controls.Add(bottom, 0, 6); layout.SetColumnSpan(bottom, 3);

        var menuPanel = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true };
        var installMenu = new Button { Text = "Добавить в контекстное меню", AutoSize = true };
        installMenu.Click += (_, _) => ManageContextMenu(true);
        var removeMenu = new Button { Text = "Убрать из контекстного меню", AutoSize = true };
        removeMenu.Click += (_, _) => ManageContextMenu(false);
        menuPanel.Controls.Add(installMenu);
        menuPanel.Controls.Add(removeMenu);
        layout.Controls.Add(menuPanel, 0, 7);
        layout.SetColumnSpan(menuPanel, 3);

        LoadDisplays();
    }

    private void ManageContextMenu(bool install)
    {
        try
        {
            if (install)
                ContextMenuService.Install();
            else
                ContextMenuService.Uninstall();

            MessageBox.Show(this,
                install ? "Пункты Game Display Launcher добавлены в контекстное меню."
                        : "Пункты Game Display Launcher удалены из контекстного меню.",
                "Game Display Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Не удалось изменить контекстное меню",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void LoadDisplays()
    {
        displayBox.Items.Clear();
        foreach (var d in DisplayService.GetDisplays()) displayBox.Items.Add(d);
        if (displayBox.Items.Count > 0)
            displayBox.SelectedIndex = Math.Min(1, displayBox.Items.Count - 1);
    }

    private void Browse()
    {
        using var dialog = new OpenFileDialog
        {
            Filter = "Ярлыки и приложения (*.lnk;*.exe)|*.lnk;*.exe|Все файлы (*.*)|*.*",
            Title = "Выберите ярлык или исполняемый файл игры"
        };
        if (dialog.ShowDialog(this) == DialogResult.OK) pathBox.Text = dialog.FileName;
    }

    private void Launch()
    {
        try
        {
            if (displayBox.SelectedItem is not DisplayInfo display)
                throw new InvalidOperationException("Не выбран дисплей.");
            var result = GameLauncher.Launch(pathBox.Text, compatibility.Checked ? "compatibility" : "native",
                display.DeviceName, (int)waitBox.Value);
            MessageBox.Show(this, result, "Game Display Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка запуска", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
