namespace NBTExplorer.Windows
{
    partial class CreateNodeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CreateNodeForm));
            this._sizeField = new System.Windows.Forms.TextBox();
            this._sizeFieldLabel = new System.Windows.Forms.Label();
            this._nameFieldLabel = new System.Windows.Forms.Label();
            this._nameField = new System.Windows.Forms.TextBox();
            this._buttonCancel = new System.Windows.Forms.Button();
            this._buttonOK = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // _sizeField
            // 
            resources.ApplyResources(this._sizeField, "_sizeField");
            this._sizeField.Name = "_sizeField";
            // 
            // _sizeFieldLabel
            // 
            resources.ApplyResources(this._sizeFieldLabel, "_sizeFieldLabel");
            this._sizeFieldLabel.Name = "_sizeFieldLabel";
            // 
            // _nameFieldLabel
            // 
            resources.ApplyResources(this._nameFieldLabel, "_nameFieldLabel");
            this._nameFieldLabel.Name = "_nameFieldLabel";
            // 
            // _nameField
            // 
            resources.ApplyResources(this._nameField, "_nameField");
            this._nameField.Name = "_nameField";
            // 
            // _buttonCancel
            // 
            resources.ApplyResources(this._buttonCancel, "_buttonCancel");
            this._buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._buttonCancel.Name = "_buttonCancel";
            this._buttonCancel.UseVisualStyleBackColor = true;
            // 
            // _buttonOK
            // 
            resources.ApplyResources(this._buttonOK, "_buttonOK");
            this._buttonOK.Name = "_buttonOK";
            this._buttonOK.UseVisualStyleBackColor = true;
            this._buttonOK.Click += new System.EventHandler(this._buttonOK_Click);
            // 
            // CreateNodeForm
            // 
            this.AcceptButton = this._buttonOK;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._buttonCancel;
            this.Controls.Add(this._buttonCancel);
            this.Controls.Add(this._buttonOK);
            this.Controls.Add(this._sizeField);
            this.Controls.Add(this._sizeFieldLabel);
            this.Controls.Add(this._nameFieldLabel);
            this.Controls.Add(this._nameField);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateNodeForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox _sizeField;
        private System.Windows.Forms.Label _sizeFieldLabel;
        private System.Windows.Forms.Label _nameFieldLabel;
        private System.Windows.Forms.TextBox _nameField;
        private System.Windows.Forms.Button _buttonCancel;
        private System.Windows.Forms.Button _buttonOK;
    }
}