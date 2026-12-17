namespace NBTExplorer.Windows
{
    partial class Find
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Find));
            this._cbName = new System.Windows.Forms.CheckBox();
            this._cbValue = new System.Windows.Forms.CheckBox();
            this._textName = new System.Windows.Forms.TextBox();
            this._textValue = new System.Windows.Forms.TextBox();
            this._buttonFind = new System.Windows.Forms.Button();
            this._buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // _cbName
            // 
            resources.ApplyResources(this._cbName, "_cbName");
            this._cbName.Name = "_cbName";
            this._cbName.UseVisualStyleBackColor = true;
            // 
            // _cbValue
            // 
            resources.ApplyResources(this._cbValue, "_cbValue");
            this._cbValue.Name = "_cbValue";
            this._cbValue.UseVisualStyleBackColor = true;
            // 
            // _textName
            // 
            resources.ApplyResources(this._textName, "_textName");
            this._textName.Name = "_textName";
            this._textName.TextChanged += new System.EventHandler(this._textName_TextChanged);
            // 
            // _textValue
            // 
            resources.ApplyResources(this._textValue, "_textValue");
            this._textValue.Name = "_textValue";
            this._textValue.TextChanged += new System.EventHandler(this._textValue_TextChanged);
            // 
            // _buttonFind
            // 
            resources.ApplyResources(this._buttonFind, "_buttonFind");
            this._buttonFind.Name = "_buttonFind";
            this._buttonFind.UseVisualStyleBackColor = true;
            this._buttonFind.Click += new System.EventHandler(this._buttonFind_Click);
            // 
            // _buttonCancel
            // 
            resources.ApplyResources(this._buttonCancel, "_buttonCancel");
            this._buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._buttonCancel.Name = "_buttonCancel";
            this._buttonCancel.UseVisualStyleBackColor = true;
            this._buttonCancel.Click += new System.EventHandler(this._buttonCancel_Click);
            // 
            // Find
            // 
            this.AcceptButton = this._buttonFind;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._buttonCancel;
            this.Controls.Add(this._buttonCancel);
            this.Controls.Add(this._buttonFind);
            this.Controls.Add(this._textValue);
            this.Controls.Add(this._textName);
            this.Controls.Add(this._cbValue);
            this.Controls.Add(this._cbName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Find";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox _cbName;
        private System.Windows.Forms.CheckBox _cbValue;
        private System.Windows.Forms.TextBox _textName;
        private System.Windows.Forms.TextBox _textValue;
        private System.Windows.Forms.Button _buttonFind;
        private System.Windows.Forms.Button _buttonCancel;
    }
}