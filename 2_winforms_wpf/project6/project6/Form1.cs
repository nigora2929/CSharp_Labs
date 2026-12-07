using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Project6.DrawServices;

namespace Project6
{
    public partial class MainForm : Form
    {
        private readonly EditorViewService _viewService = new EditorViewService();
        private bool _isMouseDown;

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            _viewService.Paint(e.Graphics);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            _isMouseDown = true;
            _viewService.MouseDown(e.Location);
            Refresh();
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            _isMouseDown = false;
            _viewService.MouseUp();
            UpdateViewControls();
            Refresh();
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            Cursor = _viewService.GetCursor(e.Location);

            if (!_isMouseDown) return;

            _viewService.MouseMove(e.Location);
            Refresh();
        }

        private void CreateRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.CreateButtonClicked();
            UpdateViewControls();
        }

        private void UpdateViewControls()
        {
            if (CreateRectangleToolStripButton != null)
                CreateRectangleToolStripButton.Checked = _viewService.CreateMode;

            if (DeleteRectangleToolStripButton != null)
                DeleteRectangleToolStripButton.Enabled = _viewService.CanDelete;

            Text = string.IsNullOrEmpty(_viewService.FileName)
                ? "Графический редактор"
                : $"Графический редактор | {Path.GetFileName(_viewService.FileName)}";
        }

        private void DeleteRectangleToolStripButton_Click(object sender, EventArgs e)
        {
            _viewService.DeleteButtonClicked();
            Refresh();
            UpdateViewControls();
        }

        private void FillColorMenuItem_Click(object sender, EventArgs e)
        {
            if (FillColorDialog == null) return;

            FillColorDialog.Color = _viewService.GetCurrentFillColor();

            if (FillColorDialog.ShowDialog() != DialogResult.OK) return;

            _viewService.SetFillColor(FillColorDialog.Color);
            Refresh();
        }

        private void MoveForwardMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.MoveForward();
            Refresh();
        }

        private void FileCreateMenuItem_Click(object sender, EventArgs e)
        {
            _viewService.CreateNewPicture();
            Refresh();
        }

        private void FileOpenMenuItem_Click(object sender, EventArgs e)
        {
            if (FileOpenDialog == null) return;

            if (FileOpenDialog.ShowDialog() != DialogResult.OK) return;

            _viewService.Open(FileOpenDialog.FileName);
            UpdateViewControls();
            Refresh();
        }

        private void FileSaveMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_viewService.FileName))
            {
                DoSaveAs();
            }
            else
            {
                _viewService.Save();
            }
        }

        private void FileSaveAsMenuItem_Click(object sender, EventArgs e)
        {
            DoSaveAs();
        }

        private void DoSaveAs()
        {
            if (FileSaveDialog == null) return;

            if (FileSaveDialog.ShowDialog() != DialogResult.OK) return;

            _viewService.Save(FileSaveDialog.FileName);
            UpdateViewControls();
        }

        private void FileExportMenuItem_Click(object sender, EventArgs e)
        {
            if (FileExportDialog == null) return;

            if (FileExportDialog.ShowDialog() != DialogResult.OK) return;

            _viewService.Export(
                FileExportDialog.FileName,
                ClientRectangle,
                BackColor);
        }

        private void FileExitMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
