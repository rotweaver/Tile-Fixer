namespace TileUnfucker
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tileWidthNumericUpDown = new NumericUpDown();
            label1 = new Label();
            tileHeightNumericUpDown = new NumericUpDown();
            importGroupBox = new GroupBox();
            looksCorrectButton = new Button();
            label8 = new Label();
            importButton = new Button();
            label7 = new Label();
            tileBorderYNumericUpDown = new NumericUpDown();
            tileBorderXNumericUpDown = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            tileOffsetYNumericUpDown = new NumericUpDown();
            tileOffsetXNumericUpDown = new NumericUpDown();
            label2 = new Label();
            exportGroupBox = new GroupBox();
            exportButton = new Button();
            goBackButton = new Button();
            cleanTile0Checkbox = new CheckBox();
            exportTileWidthNumericUpDown = new NumericUpDown();
            label4 = new Label();
            tileSourceRenderControl = new TileSourceRenderControl();
            tileSourceRenderContainer = new Panel();
            ((System.ComponentModel.ISupportInitialize)tileWidthNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileHeightNumericUpDown).BeginInit();
            importGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)tileBorderYNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileBorderXNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileOffsetYNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)tileOffsetXNumericUpDown).BeginInit();
            exportGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)exportTileWidthNumericUpDown).BeginInit();
            tileSourceRenderContainer.SuspendLayout();
            SuspendLayout();
            // 
            // tileWidthNumericUpDown
            // 
            tileWidthNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tileWidthNumericUpDown.Location = new Point(114, 22);
            tileWidthNumericUpDown.Name = "tileWidthNumericUpDown";
            tileWidthNumericUpDown.Size = new Size(107, 23);
            tileWidthNumericUpDown.TabIndex = 0;
            tileWidthNumericUpDown.Value = new decimal(new int[] { 32, 0, 0, 0 });
            tileWidthNumericUpDown.ValueChanged += tileWidthNumericUpDown_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 24);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 2;
            label1.Text = "Tile Width";
            // 
            // tileHeightNumericUpDown
            // 
            tileHeightNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tileHeightNumericUpDown.Location = new Point(114, 51);
            tileHeightNumericUpDown.Name = "tileHeightNumericUpDown";
            tileHeightNumericUpDown.Size = new Size(107, 23);
            tileHeightNumericUpDown.TabIndex = 3;
            tileHeightNumericUpDown.Value = new decimal(new int[] { 32, 0, 0, 0 });
            tileHeightNumericUpDown.ValueChanged += tileHeightNumericUpDown_ValueChanged;
            // 
            // importGroupBox
            // 
            importGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            importGroupBox.Controls.Add(looksCorrectButton);
            importGroupBox.Controls.Add(label8);
            importGroupBox.Controls.Add(importButton);
            importGroupBox.Controls.Add(label7);
            importGroupBox.Controls.Add(tileBorderYNumericUpDown);
            importGroupBox.Controls.Add(tileBorderXNumericUpDown);
            importGroupBox.Controls.Add(label6);
            importGroupBox.Controls.Add(label5);
            importGroupBox.Controls.Add(tileOffsetYNumericUpDown);
            importGroupBox.Controls.Add(tileOffsetXNumericUpDown);
            importGroupBox.Controls.Add(label2);
            importGroupBox.Controls.Add(tileWidthNumericUpDown);
            importGroupBox.Controls.Add(label1);
            importGroupBox.Controls.Add(tileHeightNumericUpDown);
            importGroupBox.Location = new Point(685, 12);
            importGroupBox.Name = "importGroupBox";
            importGroupBox.Size = new Size(227, 262);
            importGroupBox.TabIndex = 4;
            importGroupBox.TabStop = false;
            importGroupBox.Text = "Import";
            // 
            // looksCorrectButton
            // 
            looksCorrectButton.Enabled = false;
            looksCorrectButton.Location = new Point(6, 225);
            looksCorrectButton.Name = "looksCorrectButton";
            looksCorrectButton.Size = new Size(215, 23);
            looksCorrectButton.TabIndex = 10;
            looksCorrectButton.Text = "Looks Correct";
            looksCorrectButton.UseVisualStyleBackColor = true;
            looksCorrectButton.Click += looksCorrectButton_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 169);
            label8.Name = "label8";
            label8.Size = new Size(74, 15);
            label8.TabIndex = 10;
            label8.Text = "Tile Border Y";
            // 
            // importButton
            // 
            importButton.Location = new Point(6, 196);
            importButton.Name = "importButton";
            importButton.Size = new Size(215, 23);
            importButton.TabIndex = 8;
            importButton.Text = "Import";
            importButton.UseVisualStyleBackColor = true;
            importButton.Click += importButton_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 140);
            label7.Name = "label7";
            label7.Size = new Size(74, 15);
            label7.TabIndex = 9;
            label7.Text = "Tile Border X";
            // 
            // tileBorderYNumericUpDown
            // 
            tileBorderYNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tileBorderYNumericUpDown.Location = new Point(114, 167);
            tileBorderYNumericUpDown.Name = "tileBorderYNumericUpDown";
            tileBorderYNumericUpDown.Size = new Size(107, 23);
            tileBorderYNumericUpDown.TabIndex = 9;
            tileBorderYNumericUpDown.Value = new decimal(new int[] { 2, 0, 0, 0 });
            tileBorderYNumericUpDown.ValueChanged += tileBorderYNumericUpDown_ValueChanged;
            // 
            // tileBorderXNumericUpDown
            // 
            tileBorderXNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tileBorderXNumericUpDown.Location = new Point(114, 138);
            tileBorderXNumericUpDown.Name = "tileBorderXNumericUpDown";
            tileBorderXNumericUpDown.Size = new Size(107, 23);
            tileBorderXNumericUpDown.TabIndex = 8;
            tileBorderXNumericUpDown.Value = new decimal(new int[] { 2, 0, 0, 0 });
            tileBorderXNumericUpDown.ValueChanged += tileBorderXNumericUpDown_ValueChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(6, 111);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 9;
            label6.Text = "Offset Y";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 82);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 8;
            label5.Text = "Offset X";
            // 
            // tileOffsetYNumericUpDown
            // 
            tileOffsetYNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tileOffsetYNumericUpDown.Location = new Point(114, 109);
            tileOffsetYNumericUpDown.Name = "tileOffsetYNumericUpDown";
            tileOffsetYNumericUpDown.Size = new Size(107, 23);
            tileOffsetYNumericUpDown.TabIndex = 7;
            tileOffsetYNumericUpDown.Value = new decimal(new int[] { 2, 0, 0, 0 });
            tileOffsetYNumericUpDown.ValueChanged += tileOffsetYNumericUpDown_ValueChanged;
            // 
            // tileOffsetXNumericUpDown
            // 
            tileOffsetXNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            tileOffsetXNumericUpDown.Location = new Point(114, 80);
            tileOffsetXNumericUpDown.Name = "tileOffsetXNumericUpDown";
            tileOffsetXNumericUpDown.Size = new Size(107, 23);
            tileOffsetXNumericUpDown.TabIndex = 6;
            tileOffsetXNumericUpDown.Value = new decimal(new int[] { 2, 0, 0, 0 });
            tileOffsetXNumericUpDown.ValueChanged += tileOffsetXNumericUpDown_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 53);
            label2.Name = "label2";
            label2.Size = new Size(65, 15);
            label2.TabIndex = 4;
            label2.Text = "Tile Height";
            // 
            // exportGroupBox
            // 
            exportGroupBox.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exportGroupBox.Controls.Add(exportButton);
            exportGroupBox.Controls.Add(goBackButton);
            exportGroupBox.Controls.Add(cleanTile0Checkbox);
            exportGroupBox.Controls.Add(exportTileWidthNumericUpDown);
            exportGroupBox.Controls.Add(label4);
            exportGroupBox.Enabled = false;
            exportGroupBox.Location = new Point(685, 280);
            exportGroupBox.Name = "exportGroupBox";
            exportGroupBox.Size = new Size(227, 194);
            exportGroupBox.TabIndex = 5;
            exportGroupBox.TabStop = false;
            exportGroupBox.Text = "Export";
            // 
            // exportButton
            // 
            exportButton.Location = new Point(6, 99);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(215, 23);
            exportButton.TabIndex = 13;
            exportButton.Text = "Export";
            exportButton.UseVisualStyleBackColor = true;
            exportButton.Click += exportButton_Click;
            // 
            // goBackButton
            // 
            goBackButton.Location = new Point(6, 70);
            goBackButton.Name = "goBackButton";
            goBackButton.Size = new Size(215, 23);
            goBackButton.TabIndex = 11;
            goBackButton.Text = "Go Back";
            goBackButton.UseVisualStyleBackColor = true;
            goBackButton.Click += goBackButton_Click;
            // 
            // cleanTile0Checkbox
            // 
            cleanTile0Checkbox.AutoSize = true;
            cleanTile0Checkbox.Location = new Point(6, 45);
            cleanTile0Checkbox.Name = "cleanTile0Checkbox";
            cleanTile0Checkbox.Size = new Size(87, 19);
            cleanTile0Checkbox.TabIndex = 12;
            cleanTile0Checkbox.Text = "Clean Tile 0";
            cleanTile0Checkbox.UseVisualStyleBackColor = true;
            cleanTile0Checkbox.CheckedChanged += cleanTile0Checkbox_CheckedChanged;
            // 
            // exportTileWidthNumericUpDown
            // 
            exportTileWidthNumericUpDown.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            exportTileWidthNumericUpDown.Location = new Point(114, 16);
            exportTileWidthNumericUpDown.Name = "exportTileWidthNumericUpDown";
            exportTileWidthNumericUpDown.Size = new Size(107, 23);
            exportTileWidthNumericUpDown.TabIndex = 6;
            exportTileWidthNumericUpDown.Value = new decimal(new int[] { 32, 0, 0, 0 });
            exportTileWidthNumericUpDown.ValueChanged += exportTileWidthNumericUpDown_ValueChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 18);
            label4.Name = "label4";
            label4.Size = new Size(42, 15);
            label4.TabIndex = 6;
            label4.Text = "Width:";
            // 
            // tileSourceRenderControl
            // 
            tileSourceRenderControl.Location = new Point(0, 0);
            tileSourceRenderControl.Name = "tileSourceRenderControl";
            tileSourceRenderControl.Size = new Size(667, 462);
            tileSourceRenderControl.TabIndex = 6;
            // 
            // tileSourceRenderContainer
            // 
            tileSourceRenderContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tileSourceRenderContainer.AutoScroll = true;
            tileSourceRenderContainer.Controls.Add(tileSourceRenderControl);
            tileSourceRenderContainer.Location = new Point(12, 12);
            tileSourceRenderContainer.Name = "tileSourceRenderContainer";
            tileSourceRenderContainer.Size = new Size(667, 462);
            tileSourceRenderContainer.TabIndex = 7;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(932, 486);
            Controls.Add(importGroupBox);
            Controls.Add(tileSourceRenderContainer);
            Controls.Add(exportGroupBox);
            Name = "MainForm";
            Text = "Export Tile Fixer - Muonesce";
            ((System.ComponentModel.ISupportInitialize)tileWidthNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileHeightNumericUpDown).EndInit();
            importGroupBox.ResumeLayout(false);
            importGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)tileBorderYNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileBorderXNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileOffsetYNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)tileOffsetXNumericUpDown).EndInit();
            exportGroupBox.ResumeLayout(false);
            exportGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)exportTileWidthNumericUpDown).EndInit();
            tileSourceRenderContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private NumericUpDown tileWidthNumericUpDown;
        private Label label1;
        private NumericUpDown tileHeightNumericUpDown;
        private GroupBox importGroupBox;
        private Label label2;
        private Label label6;
        private Label label5;
        private NumericUpDown numericUpDown5;
        private NumericUpDown tileOffsetXNumericUpDown;
        private GroupBox exportGroupBox;
        private Label label3;
        private NumericUpDown exportTileWidthNumericUpDown;
        private Label label4;
        private NumericUpDown tileOffsetYNumericUpDown;
        private Label label8;
        private Label label7;
        private NumericUpDown tileBorderYNumericUpDown;
        private NumericUpDown tileBorderXNumericUpDown;
        private TileSourceRenderControl tileSourceRenderControl;
        private Button importButton;
        private Button looksCorrectButton;
        private Button button2;
        private Panel tileSourceRenderContainer;
        private CheckBox cleanTile0Checkbox;
        private Button goBackButton;
        private Button exportButton;
    }
}
