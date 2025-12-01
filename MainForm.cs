namespace TileUnfucker
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }
        private void importButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    if (tileSourceRenderControl.SourceImage is not null)
                    {
                        tileSourceRenderControl.SourceImage.Dispose();
                        tileSourceRenderControl.SourceImage = null;
                    }

                    tileSourceRenderControl.SourceImage = new Bitmap(dlg.FileName);
                    looksCorrectButton.Enabled = true;
                }
            }
        }

        private void looksCorrectButton_Click(object sender, EventArgs e)
        {
            exportTileWidthNumericUpDown.Minimum = 1;
            exportTileWidthNumericUpDown.Maximum = tileSourceRenderControl.VirtualTileWidth * tileSourceRenderControl.VirtualTileHeight;

            importGroupBox.Enabled = false;
            exportGroupBox.Enabled = true;
            tileSourceRenderControl.RenderState = TileRenderState.ExportPreview;

            exportTileWidthNumericUpDown.Value = tileSourceRenderControl.VirtualTileWidth;
        }


        private void cleanTile0Checkbox_CheckedChanged(object sender, EventArgs e) => tileSourceRenderControl.ClearTile0 = cleanTile0Checkbox.Checked;
        private void goBackButton_Click(object sender, EventArgs e)
        {
            importGroupBox.Enabled = true;
            exportGroupBox.Enabled = false;

            tileSourceRenderControl.RenderState = TileRenderState.ImportPreview;
        }
        private void exportTileWidthNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            if (tileSourceRenderControl.RenderState == TileRenderState.ExportPreview)
                tileSourceRenderControl.ExportWidth = (int)exportTileWidthNumericUpDown.Value;
        }

        private void tileWidthNumericUpDown_ValueChanged(object sender, EventArgs e) => tileSourceRenderControl.TileWidth = (int)((NumericUpDown)sender).Value;

        private void tileHeightNumericUpDown_ValueChanged(object sender, EventArgs e) => tileSourceRenderControl.TileHeight = (int)((NumericUpDown)sender).Value;

        private void tileOffsetXNumericUpDown_ValueChanged(object sender, EventArgs e) => tileSourceRenderControl.TileOffsetX = (int)((NumericUpDown)sender).Value;

        private void tileOffsetYNumericUpDown_ValueChanged(object sender, EventArgs e) => tileSourceRenderControl.TileOffsetY = (int)((NumericUpDown)sender).Value;

        private void tileBorderXNumericUpDown_ValueChanged(object sender, EventArgs e) => tileSourceRenderControl.TileBorderX = (int)((NumericUpDown)sender).Value;

        private void tileBorderYNumericUpDown_ValueChanged(object sender, EventArgs e) => tileSourceRenderControl.TileBorderY = (int)((NumericUpDown)sender).Value;

        private void exportButton_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dlg = new SaveFileDialog())
            {
                dlg.Filter = "Portable Network Graphics (*.png)|*.png";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    tileSourceRenderControl.Export(dlg.FileName);
                }
            }

        }
    }
}
