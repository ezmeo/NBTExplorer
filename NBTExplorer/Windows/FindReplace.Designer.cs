namespace NBTExplorer.Windows
{
    partial class FindReplace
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FindReplace));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.treeView1 = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this._tbFindEdit = new System.Windows.Forms.ToolStripButton();
            this._tbFindDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this._tbFindGroupAnd = new System.Windows.Forms.ToolStripButton();
            this._tbFindGroupOr = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this._tbFindAny = new System.Windows.Forms.ToolStripButton();
            this._tbFindByte = new System.Windows.Forms.ToolStripButton();
            this._tbFindShort = new System.Windows.Forms.ToolStripButton();
            this._tbFindInt = new System.Windows.Forms.ToolStripButton();
            this._tbFindLong = new System.Windows.Forms.ToolStripButton();
            this._tbFindFloat = new System.Windows.Forms.ToolStripButton();
            this._tbFindDouble = new System.Windows.Forms.ToolStripButton();
            this._tbFindString = new System.Windows.Forms.ToolStripButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this._deleteTagsCheckbox = new System.Windows.Forms.CheckBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.treeView2 = new System.Windows.Forms.TreeView();
            this.toolStrip2 = new System.Windows.Forms.ToolStrip();
            this._tbReplaceEdit = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this._tbReplaceByte = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceShort = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceInt = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceLong = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceFloat = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceDouble = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceByteArray = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceIntArray = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceLongArray = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceString = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceList = new System.Windows.Forms.ToolStripButton();
            this._tbReplaceCompound = new System.Windows.Forms.ToolStripButton();
            this._buttonFind = new System.Windows.Forms.Button();
            this._buttonReplace = new System.Windows.Forms.Button();
            this._buttonReplaceAll = new System.Windows.Forms.Button();
            this._buttonCancel = new System.Windows.Forms.Button();
            this._explorerStrip = new System.Windows.Forms.ToolStrip();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.toolStrip2.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            resources.ApplyResources(this.groupBox1, "groupBox1");
            this.groupBox1.Controls.Add(this.panel1);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.TabStop = false;
            // 
            // panel1
            // 
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Controls.Add(this.treeView1);
            this.panel1.Controls.Add(this.toolStrip1);
            this.panel1.Name = "panel1";
            // 
            // treeView1
            // 
            resources.ApplyResources(this.treeView1, "treeView1");
            this.treeView1.ImageList = this.imageList1;
            this.treeView1.ItemHeight = 25;
            this.treeView1.Name = "treeView1";
            this.treeView1.ShowPlusMinus = false;
            this.treeView1.ShowRootLines = false;
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "document-attribute-b.png");
            this.imageList1.Images.SetKeyName(1, "document-attribute-s.png");
            this.imageList1.Images.SetKeyName(2, "document-attribute-i.png");
            this.imageList1.Images.SetKeyName(3, "document-attribute-l.png");
            this.imageList1.Images.SetKeyName(4, "document-attribute-f.png");
            this.imageList1.Images.SetKeyName(5, "document-attribute-d.png");
            this.imageList1.Images.SetKeyName(6, "edit-code.png");
            this.imageList1.Images.SetKeyName(7, "edit-small-caps.png");
            this.imageList1.Images.SetKeyName(8, "edit-list.png");
            this.imageList1.Images.SetKeyName(9, "box.png");
            this.imageList1.Images.SetKeyName(10, "folder.png");
            this.imageList1.Images.SetKeyName(11, "block.png");
            this.imageList1.Images.SetKeyName(12, "wooden-box.png");
            this.imageList1.Images.SetKeyName(13, "map.png");
            this.imageList1.Images.SetKeyName(14, "edit-code-i.png");
            this.imageList1.Images.SetKeyName(15, "question-white.png");
            this.imageList1.Images.SetKeyName(16, "edit-code-s.png");
            this.imageList1.Images.SetKeyName(17, "edit-code-l.png");
            this.imageList1.Images.SetKeyName(18, "arrow-315.png");
            this.imageList1.Images.SetKeyName(19, "asterisk-yellow.png");
            this.imageList1.Images.SetKeyName(20, "sql-join-inner.png");
            this.imageList1.Images.SetKeyName(21, "sql-join-outer.png");
            // 
            // toolStrip1
            // 
            resources.ApplyResources(this.toolStrip1, "toolStrip1");
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tbFindEdit,
            this._tbFindDelete,
            this.toolStripSeparator1,
            this._tbFindGroupAnd,
            this._tbFindGroupOr,
            this.toolStripSeparator3,
            this._tbFindAny,
            this._tbFindByte,
            this._tbFindShort,
            this._tbFindInt,
            this._tbFindLong,
            this._tbFindFloat,
            this._tbFindDouble,
            this._tbFindString});
            this.toolStrip1.Name = "toolStrip1";
            // 
            // _tbFindEdit
            // 
            resources.ApplyResources(this._tbFindEdit, "_tbFindEdit");
            this._tbFindEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindEdit.Name = "_tbFindEdit";
            this._tbFindEdit.Click += new System.EventHandler(this._tbFindEdit_Click);
            // 
            // _tbFindDelete
            // 
            resources.ApplyResources(this._tbFindDelete, "_tbFindDelete");
            this._tbFindDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindDelete.Name = "_tbFindDelete";
            this._tbFindDelete.Click += new System.EventHandler(this._tbFindDelete_Click);
            // 
            // toolStripSeparator1
            // 
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // _tbFindGroupAnd
            // 
            resources.ApplyResources(this._tbFindGroupAnd, "_tbFindGroupAnd");
            this._tbFindGroupAnd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindGroupAnd.Name = "_tbFindGroupAnd";
            this._tbFindGroupAnd.Click += new System.EventHandler(this._tbFindGroupAnd_Click);
            // 
            // _tbFindGroupOr
            // 
            resources.ApplyResources(this._tbFindGroupOr, "_tbFindGroupOr");
            this._tbFindGroupOr.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindGroupOr.Name = "_tbFindGroupOr";
            this._tbFindGroupOr.Click += new System.EventHandler(this._tbFindGroupOr_Click);
            // 
            // toolStripSeparator3
            // 
            resources.ApplyResources(this.toolStripSeparator3, "toolStripSeparator3");
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            // 
            // _tbFindAny
            // 
            resources.ApplyResources(this._tbFindAny, "_tbFindAny");
            this._tbFindAny.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindAny.Name = "_tbFindAny";
            this._tbFindAny.Click += new System.EventHandler(this._tbFindAny_Click);
            // 
            // _tbFindByte
            // 
            resources.ApplyResources(this._tbFindByte, "_tbFindByte");
            this._tbFindByte.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindByte.Name = "_tbFindByte";
            this._tbFindByte.Click += new System.EventHandler(this._tbFindByte_Click);
            // 
            // _tbFindShort
            // 
            resources.ApplyResources(this._tbFindShort, "_tbFindShort");
            this._tbFindShort.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindShort.Name = "_tbFindShort";
            this._tbFindShort.Click += new System.EventHandler(this._tbFindShort_Click);
            // 
            // _tbFindInt
            // 
            resources.ApplyResources(this._tbFindInt, "_tbFindInt");
            this._tbFindInt.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindInt.Name = "_tbFindInt";
            this._tbFindInt.Click += new System.EventHandler(this._tbFindInt_Click);
            // 
            // _tbFindLong
            // 
            resources.ApplyResources(this._tbFindLong, "_tbFindLong");
            this._tbFindLong.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindLong.Name = "_tbFindLong";
            this._tbFindLong.Click += new System.EventHandler(this._tbFindLong_Click);
            // 
            // _tbFindFloat
            // 
            resources.ApplyResources(this._tbFindFloat, "_tbFindFloat");
            this._tbFindFloat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindFloat.Name = "_tbFindFloat";
            this._tbFindFloat.Click += new System.EventHandler(this._tbFindFloat_Click);
            // 
            // _tbFindDouble
            // 
            resources.ApplyResources(this._tbFindDouble, "_tbFindDouble");
            this._tbFindDouble.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindDouble.Name = "_tbFindDouble";
            this._tbFindDouble.Click += new System.EventHandler(this._tbFindDouble_Click);
            // 
            // _tbFindString
            // 
            resources.ApplyResources(this._tbFindString, "_tbFindString");
            this._tbFindString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbFindString.Name = "_tbFindString";
            this._tbFindString.Click += new System.EventHandler(this._tbFindString_Click);
            // 
            // groupBox2
            // 
            resources.ApplyResources(this.groupBox2, "groupBox2");
            this.groupBox2.Controls.Add(this._deleteTagsCheckbox);
            this.groupBox2.Controls.Add(this.panel2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.TabStop = false;
            // 
            // _deleteTagsCheckbox
            // 
            resources.ApplyResources(this._deleteTagsCheckbox, "_deleteTagsCheckbox");
            this._deleteTagsCheckbox.Name = "_deleteTagsCheckbox";
            this._deleteTagsCheckbox.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Controls.Add(this.treeView2);
            this.panel2.Controls.Add(this.toolStrip2);
            this.panel2.Name = "panel2";
            // 
            // treeView2
            // 
            resources.ApplyResources(this.treeView2, "treeView2");
            this.treeView2.ImageList = this.imageList1;
            this.treeView2.ItemHeight = 25;
            this.treeView2.Name = "treeView2";
            this.treeView2.ShowPlusMinus = false;
            this.treeView2.ShowRootLines = false;
            // 
            // toolStrip2
            // 
            resources.ApplyResources(this.toolStrip2, "toolStrip2");
            this.toolStrip2.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip2.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._tbReplaceEdit,
            this._tbReplaceDelete,
            this.toolStripSeparator2,
            this._tbReplaceByte,
            this._tbReplaceShort,
            this._tbReplaceInt,
            this._tbReplaceLong,
            this._tbReplaceFloat,
            this._tbReplaceDouble,
            this._tbReplaceByteArray,
            this._tbReplaceIntArray,
            this._tbReplaceLongArray,
            this._tbReplaceString,
            this._tbReplaceList,
            this._tbReplaceCompound});
            this.toolStrip2.Name = "toolStrip2";
            // 
            // _tbReplaceEdit
            // 
            resources.ApplyResources(this._tbReplaceEdit, "_tbReplaceEdit");
            this._tbReplaceEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceEdit.Name = "_tbReplaceEdit";
            this._tbReplaceEdit.Click += new System.EventHandler(this._tbReplaceEdit_Click);
            // 
            // _tbReplaceDelete
            // 
            resources.ApplyResources(this._tbReplaceDelete, "_tbReplaceDelete");
            this._tbReplaceDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceDelete.Name = "_tbReplaceDelete";
            this._tbReplaceDelete.Click += new System.EventHandler(this._tbReplaceDelete_Click);
            // 
            // toolStripSeparator2
            // 
            resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // _tbReplaceByte
            // 
            resources.ApplyResources(this._tbReplaceByte, "_tbReplaceByte");
            this._tbReplaceByte.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceByte.Name = "_tbReplaceByte";
            this._tbReplaceByte.Click += new System.EventHandler(this._tbReplaceByte_Click);
            // 
            // _tbReplaceShort
            // 
            resources.ApplyResources(this._tbReplaceShort, "_tbReplaceShort");
            this._tbReplaceShort.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceShort.Name = "_tbReplaceShort";
            this._tbReplaceShort.Click += new System.EventHandler(this._tbReplaceShort_Click);
            // 
            // _tbReplaceInt
            // 
            resources.ApplyResources(this._tbReplaceInt, "_tbReplaceInt");
            this._tbReplaceInt.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceInt.Name = "_tbReplaceInt";
            this._tbReplaceInt.Click += new System.EventHandler(this._tbReplaceInt_Click);
            // 
            // _tbReplaceLong
            // 
            resources.ApplyResources(this._tbReplaceLong, "_tbReplaceLong");
            this._tbReplaceLong.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceLong.Name = "_tbReplaceLong";
            this._tbReplaceLong.Click += new System.EventHandler(this._tbReplaceLong_Click);
            // 
            // _tbReplaceFloat
            // 
            resources.ApplyResources(this._tbReplaceFloat, "_tbReplaceFloat");
            this._tbReplaceFloat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceFloat.Name = "_tbReplaceFloat";
            this._tbReplaceFloat.Click += new System.EventHandler(this._tbReplaceFloat_Click);
            // 
            // _tbReplaceDouble
            // 
            resources.ApplyResources(this._tbReplaceDouble, "_tbReplaceDouble");
            this._tbReplaceDouble.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceDouble.Name = "_tbReplaceDouble";
            this._tbReplaceDouble.Click += new System.EventHandler(this._tbReplaceDouble_Click);
            // 
            // _tbReplaceByteArray
            // 
            resources.ApplyResources(this._tbReplaceByteArray, "_tbReplaceByteArray");
            this._tbReplaceByteArray.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceByteArray.Name = "_tbReplaceByteArray";
            this._tbReplaceByteArray.Click += new System.EventHandler(this._tbReplaceByteArray_Click);
            // 
            // _tbReplaceIntArray
            // 
            resources.ApplyResources(this._tbReplaceIntArray, "_tbReplaceIntArray");
            this._tbReplaceIntArray.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceIntArray.Name = "_tbReplaceIntArray";
            this._tbReplaceIntArray.Click += new System.EventHandler(this._tbReplaceIntArray_Click);
            // 
            // _tbReplaceLongArray
            // 
            resources.ApplyResources(this._tbReplaceLongArray, "_tbReplaceLongArray");
            this._tbReplaceLongArray.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceLongArray.Name = "_tbReplaceLongArray";
            this._tbReplaceLongArray.Click += new System.EventHandler(this._tbReplaceLongArray_Click);
            // 
            // _tbReplaceString
            // 
            resources.ApplyResources(this._tbReplaceString, "_tbReplaceString");
            this._tbReplaceString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceString.Name = "_tbReplaceString";
            this._tbReplaceString.Click += new System.EventHandler(this._tbReplaceString_Click);
            // 
            // _tbReplaceList
            // 
            resources.ApplyResources(this._tbReplaceList, "_tbReplaceList");
            this._tbReplaceList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceList.Name = "_tbReplaceList";
            this._tbReplaceList.Click += new System.EventHandler(this._tbReplaceList_Click);
            // 
            // _tbReplaceCompound
            // 
            resources.ApplyResources(this._tbReplaceCompound, "_tbReplaceCompound");
            this._tbReplaceCompound.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._tbReplaceCompound.Name = "_tbReplaceCompound";
            this._tbReplaceCompound.Click += new System.EventHandler(this._tbReplaceCompound_Click);
            // 
            // _buttonFind
            // 
            resources.ApplyResources(this._buttonFind, "_buttonFind");
            this._buttonFind.Name = "_buttonFind";
            this._buttonFind.UseVisualStyleBackColor = true;
            this._buttonFind.Click += new System.EventHandler(this._buttonFind_Click);
            // 
            // _buttonReplace
            // 
            resources.ApplyResources(this._buttonReplace, "_buttonReplace");
            this._buttonReplace.Name = "_buttonReplace";
            this._buttonReplace.UseVisualStyleBackColor = true;
            this._buttonReplace.Click += new System.EventHandler(this._buttonReplace_Click);
            // 
            // _buttonReplaceAll
            // 
            resources.ApplyResources(this._buttonReplaceAll, "_buttonReplaceAll");
            this._buttonReplaceAll.Name = "_buttonReplaceAll";
            this._buttonReplaceAll.UseVisualStyleBackColor = true;
            this._buttonReplaceAll.Click += new System.EventHandler(this._buttonReplaceAll_Click);
            // 
            // _buttonCancel
            // 
            resources.ApplyResources(this._buttonCancel, "_buttonCancel");
            this._buttonCancel.Name = "_buttonCancel";
            this._buttonCancel.UseVisualStyleBackColor = true;
            this._buttonCancel.Click += new System.EventHandler(this._buttonCancel_Click);
            // 
            // _explorerStrip
            // 
            resources.ApplyResources(this._explorerStrip, "_explorerStrip");
            this._explorerStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this._explorerStrip.Name = "_explorerStrip";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(this.tableLayoutPanel1, "tableLayoutPanel1");
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 1, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // FindReplace
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this._explorerStrip);
            this.Controls.Add(this._buttonCancel);
            this.Controls.Add(this._buttonReplaceAll);
            this.Controls.Add(this._buttonReplace);
            this.Controls.Add(this._buttonFind);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FindReplace";
            this.groupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.toolStrip2.ResumeLayout(false);
            this.toolStrip2.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TreeView treeView1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton _tbFindDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TreeView treeView2;
        private System.Windows.Forms.ToolStrip toolStrip2;
        private System.Windows.Forms.ToolStripButton _tbReplaceDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.Button _buttonFind;
        private System.Windows.Forms.Button _buttonReplace;
        private System.Windows.Forms.Button _buttonReplaceAll;
        private System.Windows.Forms.Button _buttonCancel;
        private System.Windows.Forms.ToolStripButton _tbFindAny;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton _tbFindByte;
        private System.Windows.Forms.ToolStripButton _tbFindShort;
        private System.Windows.Forms.ToolStripButton _tbFindInt;
        private System.Windows.Forms.ToolStripButton _tbFindLong;
        private System.Windows.Forms.ToolStripButton _tbFindFloat;
        private System.Windows.Forms.ToolStripButton _tbFindDouble;
        private System.Windows.Forms.ToolStripButton _tbFindString;
        private System.Windows.Forms.ToolStripButton _tbReplaceByte;
        private System.Windows.Forms.ToolStripButton _tbReplaceShort;
        private System.Windows.Forms.ToolStripButton _tbReplaceInt;
        private System.Windows.Forms.ToolStripButton _tbReplaceLong;
        private System.Windows.Forms.ToolStripButton _tbReplaceFloat;
        private System.Windows.Forms.ToolStripButton _tbReplaceDouble;
        private System.Windows.Forms.ToolStripButton _tbReplaceByteArray;
        private System.Windows.Forms.ToolStripButton _tbReplaceIntArray;
        private System.Windows.Forms.ToolStripButton _tbReplaceString;
        private System.Windows.Forms.ToolStripButton _tbReplaceList;
        private System.Windows.Forms.ToolStripButton _tbReplaceCompound;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripButton _tbFindGroupAnd;
        private System.Windows.Forms.ToolStripButton _tbFindGroupOr;
        private System.Windows.Forms.ToolStripButton _tbFindEdit;
        private System.Windows.Forms.ToolStripButton _tbReplaceEdit;
        private System.Windows.Forms.ToolStrip _explorerStrip;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.CheckBox _deleteTagsCheckbox;
        private System.Windows.Forms.ToolStripButton _tbReplaceLongArray;
    }
}
