namespace NBTExplorer.Windows.Search
{
    partial class WildcardRuleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WildcardRuleForm));
            this.label1 = new System.Windows.Forms.Label();
            this._textName = new System.Windows.Forms.TextBox();
            this._textValue = new System.Windows.Forms.TextBox();
            this._selectOperator = new System.Windows.Forms.ComboBox();
            this._ruleGroup = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this._buttonOK = new System.Windows.Forms.Button();
            this._buttonCancel = new System.Windows.Forms.Button();
            this._ruleGroup.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(this.label1, "label1");
            this.label1.Name = "label1";
            // 
            // _textName
            // 
            resources.ApplyResources(this._textName, "_textName");
            this._textName.Name = "_textName";
            // 
            // _textValue
            // 
            resources.ApplyResources(this._textValue, "_textValue");
            this._textValue.Name = "_textValue";
            // 
            // _selectOperator
            // 
            resources.ApplyResources(this._selectOperator, "_selectOperator");
            this._selectOperator.FormattingEnabled = true;
            this._selectOperator.Name = "_selectOperator";
            // 
            // _ruleGroup
            // 
            resources.ApplyResources(this._ruleGroup, "_ruleGroup");
            this._ruleGroup.Controls.Add(this.label2);
            this._ruleGroup.Controls.Add(this._textName);
            this._ruleGroup.Controls.Add(this._selectOperator);
            this._ruleGroup.Controls.Add(this.label1);
            this._ruleGroup.Controls.Add(this._textValue);
            this._ruleGroup.Name = "_ruleGroup";
            this._ruleGroup.TabStop = false;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // _buttonOK
            // 
            resources.ApplyResources(this._buttonOK, "_buttonOK");
            this._buttonOK.Name = "_buttonOK";
            this._buttonOK.UseVisualStyleBackColor = true;
            this._buttonOK.Click += new System.EventHandler(this._buttonOK_Click);
            // 
            // _buttonCancel
            // 
            resources.ApplyResources(this._buttonCancel, "_buttonCancel");
            this._buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._buttonCancel.Name = "_buttonCancel";
            this._buttonCancel.UseVisualStyleBackColor = true;
            // 
            // WildcardRuleForm
            // 
            this.AcceptButton = this._buttonOK;
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._buttonCancel;
            this.Controls.Add(this._buttonCancel);
            this.Controls.Add(this._buttonOK);
            this.Controls.Add(this._ruleGroup);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "WildcardRuleForm";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.TopMost = true;
            this._ruleGroup.ResumeLayout(false);
            this._ruleGroup.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox _textName;
        private System.Windows.Forms.TextBox _textValue;
        private System.Windows.Forms.ComboBox _selectOperator;
        private System.Windows.Forms.GroupBox _ruleGroup;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button _buttonOK;
        private System.Windows.Forms.Button _buttonCancel;
    }
}