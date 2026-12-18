namespace NBTExplorer.Windows
{
    partial class FindBlock
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose (bool disposing)
        {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent ()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindBlock));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this._regionZTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this._regionXTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this._blockZTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this._blockXTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this._chunkZTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this._chunkXTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this._localChunkXTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this._localChunkZTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this._localBlockZTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this._localBlockXTextBox = new NBTExplorer.Windows.WatermarkTextBox();
            this._findButton = new System.Windows.Forms.Button();
            this._cancelButton = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this._regionZTextBox);
            this.groupBox1.Controls.Add(this._regionXTextBox);
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // _regionZTextBox
            // 
            resources.ApplyResources(this._regionZTextBox, "_regionZTextBox");
            this._regionZTextBox.ForeColor = System.Drawing.Color.Gray;
            this._regionZTextBox.Name = "_regionZTextBox";
            this._regionZTextBox.WatermarkActive = true;
            this._regionZTextBox.TextChanged += new System.EventHandler(this._regionZTextBox_TextChanged);
            // 
            // _regionXTextBox
            // 
            resources.ApplyResources(this._regionXTextBox, "_regionXTextBox");
            this._regionXTextBox.ForeColor = System.Drawing.Color.Gray;
            this._regionXTextBox.Name = "_regionXTextBox";
            this._regionXTextBox.WatermarkActive = true;
            this._regionXTextBox.TextChanged += new System.EventHandler(this._regionXTextBox_TextChanged);
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.groupBox3, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox4, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.groupBox5, 2, 1);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this._blockZTextBox);
            this.groupBox3.Controls.Add(this._blockXTextBox);
            resources.ApplyResources(this.groupBox3, "groupBox3");
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.TabStop = false;
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.Name = "label5";
            // 
            // label6
            // 
            resources.ApplyResources(this.label6, "label6");
            this.label6.Name = "label6";
            // 
            // _blockZTextBox
            // 
            resources.ApplyResources(this._blockZTextBox, "_blockZTextBox");
            this._blockZTextBox.ForeColor = System.Drawing.Color.Gray;
            this._blockZTextBox.Name = "_blockZTextBox";
            this._blockZTextBox.WatermarkActive = true;
            this._blockZTextBox.TextChanged += new System.EventHandler(this._blockZTextBox_TextChanged);
            // 
            // _blockXTextBox
            // 
            resources.ApplyResources(this._blockXTextBox, "_blockXTextBox");
            this._blockXTextBox.ForeColor = System.Drawing.Color.Gray;
            this._blockXTextBox.Name = "_blockXTextBox";
            this._blockXTextBox.WatermarkActive = true;
            this._blockXTextBox.TextChanged += new System.EventHandler(this._blockXTextBox_TextChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this._chunkZTextBox);
            this.groupBox2.Controls.Add(this._chunkXTextBox);
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // label3
            // 
            resources.ApplyResources(this.label3, "label3");
            this.label3.Name = "label3";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.Name = "label4";
            // 
            // _chunkZTextBox
            // 
            resources.ApplyResources(this._chunkZTextBox, "_chunkZTextBox");
            this._chunkZTextBox.ForeColor = System.Drawing.Color.Gray;
            this._chunkZTextBox.Name = "_chunkZTextBox";
            this._chunkZTextBox.WatermarkActive = true;
            this._chunkZTextBox.TextChanged += new System.EventHandler(this._chunkZTextBox_TextChanged);
            // 
            // _chunkXTextBox
            // 
            resources.ApplyResources(this._chunkXTextBox, "_chunkXTextBox");
            this._chunkXTextBox.ForeColor = System.Drawing.Color.Gray;
            this._chunkXTextBox.Name = "_chunkXTextBox";
            this._chunkXTextBox.WatermarkActive = true;
            this._chunkXTextBox.TextChanged += new System.EventHandler(this._chunkXTextBox_TextChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this._localChunkXTextBox);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this._localChunkZTextBox);
            resources.ApplyResources(this.groupBox4, "groupBox4");
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.TabStop = false;
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.Name = "label7";
            // 
            // _localChunkXTextBox
            // 
            resources.ApplyResources(this._localChunkXTextBox, "_localChunkXTextBox");
            this._localChunkXTextBox.ForeColor = System.Drawing.Color.Gray;
            this._localChunkXTextBox.Name = "_localChunkXTextBox";
            this._localChunkXTextBox.WatermarkActive = true;
            this._localChunkXTextBox.TextChanged += new System.EventHandler(this._localChunkXTextBox_TextChanged);
            // 
            // label8
            // 
            resources.ApplyResources(this.label8, "label8");
            this.label8.Name = "label8";
            // 
            // _localChunkZTextBox
            // 
            resources.ApplyResources(this._localChunkZTextBox, "_localChunkZTextBox");
            this._localChunkZTextBox.ForeColor = System.Drawing.Color.Gray;
            this._localChunkZTextBox.Name = "_localChunkZTextBox";
            this._localChunkZTextBox.WatermarkActive = true;
            this._localChunkZTextBox.TextChanged += new System.EventHandler(this._localChunkZTextBox_TextChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label9);
            this.groupBox5.Controls.Add(this.label10);
            this.groupBox5.Controls.Add(this._localBlockZTextBox);
            this.groupBox5.Controls.Add(this._localBlockXTextBox);
            resources.ApplyResources(this.groupBox5, "groupBox5");
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.TabStop = false;
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.Name = "label9";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.Name = "label10";
            // 
            // _localBlockZTextBox
            // 
            resources.ApplyResources(this._localBlockZTextBox, "_localBlockZTextBox");
            this._localBlockZTextBox.ForeColor = System.Drawing.Color.Gray;
            this._localBlockZTextBox.Name = "_localBlockZTextBox";
            this._localBlockZTextBox.WatermarkActive = true;
            this._localBlockZTextBox.TextChanged += new System.EventHandler(this._localBlockZTextBox_TextChanged);
            // 
            // _localBlockXTextBox
            // 
            resources.ApplyResources(this._localBlockXTextBox, "_localBlockXTextBox");
            this._localBlockXTextBox.ForeColor = System.Drawing.Color.Gray;
            this._localBlockXTextBox.Name = "_localBlockXTextBox";
            this._localBlockXTextBox.WatermarkActive = true;
            this._localBlockXTextBox.TextChanged += new System.EventHandler(this._localBlockXTextBox_TextChanged);
            // 
            // _findButton
            // 
            resources.ApplyResources(this._findButton, "_findButton");
            this._findButton.Name = "_findButton";
            this._findButton.UseVisualStyleBackColor = true;
            this._findButton.Click += new System.EventHandler(this._findButton_Click);
            // 
            // _cancelButton
            // 
            this._cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            resources.ApplyResources(this._cancelButton, "_cancelButton");
            this._cancelButton.Name = "_cancelButton";
            this._cancelButton.UseVisualStyleBackColor = true;
            this._cancelButton.Click += new System.EventHandler(this._cancelButton_Click);
            // 
            // FindBlock
            // 
            this.AcceptButton = this._findButton;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancelButton;
            this.Controls.Add(this._cancelButton);
            this.Controls.Add(this._findButton);
            this.Controls.Add(this.tableLayoutPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FindBlock";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private WatermarkTextBox _regionZTextBox;
        private WatermarkTextBox _regionXTextBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private WatermarkTextBox _blockZTextBox;
        private WatermarkTextBox _blockXTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private WatermarkTextBox _chunkZTextBox;
        private WatermarkTextBox _chunkXTextBox;
        private System.Windows.Forms.Button _findButton;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label7;
        private WatermarkTextBox _localChunkXTextBox;
        private System.Windows.Forms.Label label8;
        private WatermarkTextBox _localChunkZTextBox;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private WatermarkTextBox _localBlockZTextBox;
        private WatermarkTextBox _localBlockXTextBox;
        private System.Windows.Forms.Button _cancelButton;
    }
}