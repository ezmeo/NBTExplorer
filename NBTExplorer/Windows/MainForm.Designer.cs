namespace NBTExplorer.Windows
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemOpen = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemOpenFolder = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemOpenMinecraftSaveFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            this._menuItemOpenInExplorer = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this._menuItemSave = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this._menuItemRecentFiles = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemRecentFolders = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this._menuItemExit = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemCut = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemCopy = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemPaste = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this._menuItemRename = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemEditValue = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this._menuItemMoveUp = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemMoveDown = new System.Windows.Forms.ToolStripMenuItem();
            this.searchToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemFind = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemFindNext = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.replaceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.findBlockToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._menuItemAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this._buttonOpen = new System.Windows.Forms.ToolStripButton();
            this._buttonOpenFolder = new System.Windows.Forms.ToolStripButton();
            this._buttonSave = new System.Windows.Forms.ToolStripButton();
            this._buttonRefresh = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this._buttonCut = new System.Windows.Forms.ToolStripButton();
            this._buttonCopy = new System.Windows.Forms.ToolStripButton();
            this._buttonPaste = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this._buttonRename = new System.Windows.Forms.ToolStripButton();
            this._buttonEdit = new System.Windows.Forms.ToolStripButton();
            this._buttonDelete = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this._buttonAddTagByte = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagShort = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagInt = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagLong = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagFloat = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagDouble = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagByteArray = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagIntArray = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagLongArray = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagString = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagList = new System.Windows.Forms.ToolStripButton();
            this._buttonAddTagCompound = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this._buttonFindNext = new System.Windows.Forms.ToolStripButton();
            this.BottomToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.TopToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.RightToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.LeftToolStripPanel = new System.Windows.Forms.ToolStripPanel();
            this.ContentPanel = new System.Windows.Forms.ToolStripContentPanel();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.testToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this._nodeTree = new NBTExplorer.Vendor.MultiSelectTreeView.MultiSelectTreeView();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            resources.ApplyResources(this.menuStrip1, "menuStrip1");
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.searchToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Name = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            resources.ApplyResources(this.fileToolStripMenuItem, "fileToolStripMenuItem");
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuItemOpen,
            this._menuItemOpenFolder,
            this._menuItemOpenMinecraftSaveFolder,
            this.toolStripSeparator12,
            this._menuItemOpenInExplorer,
            this.toolStripSeparator3,
            this._menuItemSave,
            this._menuItemRefresh,
            this.toolStripSeparator4,
            this._menuItemRecentFiles,
            this._menuItemRecentFolders,
            this.toolStripSeparator8,
            this._menuItemExit});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            // 
            // _menuItemOpen
            // 
            resources.ApplyResources(this._menuItemOpen, "_menuItemOpen");
            this._menuItemOpen.Name = "_menuItemOpen";
            // 
            // _menuItemOpenFolder
            // 
            resources.ApplyResources(this._menuItemOpenFolder, "_menuItemOpenFolder");
            this._menuItemOpenFolder.Name = "_menuItemOpenFolder";
            // 
            // _menuItemOpenMinecraftSaveFolder
            // 
            resources.ApplyResources(this._menuItemOpenMinecraftSaveFolder, "_menuItemOpenMinecraftSaveFolder");
            this._menuItemOpenMinecraftSaveFolder.Name = "_menuItemOpenMinecraftSaveFolder";
            // 
            // toolStripSeparator12
            // 
            resources.ApplyResources(this.toolStripSeparator12, "toolStripSeparator12");
            this.toolStripSeparator12.Name = "toolStripSeparator12";
            // 
            // _menuItemOpenInExplorer
            // 
            resources.ApplyResources(this._menuItemOpenInExplorer, "_menuItemOpenInExplorer");
            this._menuItemOpenInExplorer.Name = "_menuItemOpenInExplorer";
            // 
            // toolStripSeparator3
            // 
            resources.ApplyResources(this.toolStripSeparator3, "toolStripSeparator3");
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            // 
            // _menuItemSave
            // 
            resources.ApplyResources(this._menuItemSave, "_menuItemSave");
            this._menuItemSave.Name = "_menuItemSave";
            // 
            // _menuItemRefresh
            // 
            resources.ApplyResources(this._menuItemRefresh, "_menuItemRefresh");
            this._menuItemRefresh.Name = "_menuItemRefresh";
            this._menuItemRefresh.Click += new System.EventHandler(this.refreshToolStripMenuItem_Click);
            // 
            // toolStripSeparator4
            // 
            resources.ApplyResources(this.toolStripSeparator4, "toolStripSeparator4");
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            // 
            // _menuItemRecentFiles
            // 
            resources.ApplyResources(this._menuItemRecentFiles, "_menuItemRecentFiles");
            this._menuItemRecentFiles.Name = "_menuItemRecentFiles";
            // 
            // _menuItemRecentFolders
            // 
            resources.ApplyResources(this._menuItemRecentFolders, "_menuItemRecentFolders");
            this._menuItemRecentFolders.Name = "_menuItemRecentFolders";
            // 
            // toolStripSeparator8
            // 
            resources.ApplyResources(this.toolStripSeparator8, "toolStripSeparator8");
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            // 
            // _menuItemExit
            // 
            resources.ApplyResources(this._menuItemExit, "_menuItemExit");
            this._menuItemExit.Name = "_menuItemExit";
            // 
            // editToolStripMenuItem
            // 
            resources.ApplyResources(this.editToolStripMenuItem, "editToolStripMenuItem");
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuItemCut,
            this._menuItemCopy,
            this._menuItemPaste,
            this.toolStripSeparator7,
            this._menuItemRename,
            this._menuItemEditValue,
            this._menuItemDelete,
            this.toolStripSeparator10,
            this._menuItemMoveUp,
            this._menuItemMoveDown});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            // 
            // _menuItemCut
            // 
            resources.ApplyResources(this._menuItemCut, "_menuItemCut");
            this._menuItemCut.Name = "_menuItemCut";
            // 
            // _menuItemCopy
            // 
            resources.ApplyResources(this._menuItemCopy, "_menuItemCopy");
            this._menuItemCopy.Name = "_menuItemCopy";
            // 
            // _menuItemPaste
            // 
            resources.ApplyResources(this._menuItemPaste, "_menuItemPaste");
            this._menuItemPaste.Name = "_menuItemPaste";
            // 
            // toolStripSeparator7
            // 
            resources.ApplyResources(this.toolStripSeparator7, "toolStripSeparator7");
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            // 
            // _menuItemRename
            // 
            resources.ApplyResources(this._menuItemRename, "_menuItemRename");
            this._menuItemRename.Name = "_menuItemRename";
            // 
            // _menuItemEditValue
            // 
            resources.ApplyResources(this._menuItemEditValue, "_menuItemEditValue");
            this._menuItemEditValue.Name = "_menuItemEditValue";
            // 
            // _menuItemDelete
            // 
            resources.ApplyResources(this._menuItemDelete, "_menuItemDelete");
            this._menuItemDelete.Name = "_menuItemDelete";
            // 
            // toolStripSeparator10
            // 
            resources.ApplyResources(this.toolStripSeparator10, "toolStripSeparator10");
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            // 
            // _menuItemMoveUp
            // 
            resources.ApplyResources(this._menuItemMoveUp, "_menuItemMoveUp");
            this._menuItemMoveUp.Name = "_menuItemMoveUp";
            this._menuItemMoveUp.Click += new System.EventHandler(this._menuItemMoveUp_Click);
            // 
            // _menuItemMoveDown
            // 
            resources.ApplyResources(this._menuItemMoveDown, "_menuItemMoveDown");
            this._menuItemMoveDown.Name = "_menuItemMoveDown";
            this._menuItemMoveDown.Click += new System.EventHandler(this._menuItemMoveDown_Click);
            // 
            // searchToolStripMenuItem
            // 
            resources.ApplyResources(this.searchToolStripMenuItem, "searchToolStripMenuItem");
            this.searchToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuItemFind,
            this._menuItemFindNext,
            this.toolStripSeparator9,
            this.replaceToolStripMenuItem,
            this.toolStripSeparator11,
            this.findBlockToolStripMenuItem});
            this.searchToolStripMenuItem.Name = "searchToolStripMenuItem";
            // 
            // _menuItemFind
            // 
            resources.ApplyResources(this._menuItemFind, "_menuItemFind");
            this._menuItemFind.Name = "_menuItemFind";
            // 
            // _menuItemFindNext
            // 
            resources.ApplyResources(this._menuItemFindNext, "_menuItemFindNext");
            this._menuItemFindNext.Name = "_menuItemFindNext";
            // 
            // toolStripSeparator9
            // 
            resources.ApplyResources(this.toolStripSeparator9, "toolStripSeparator9");
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            // 
            // replaceToolStripMenuItem
            // 
            resources.ApplyResources(this.replaceToolStripMenuItem, "replaceToolStripMenuItem");
            this.replaceToolStripMenuItem.Name = "replaceToolStripMenuItem";
            this.replaceToolStripMenuItem.Click += new System.EventHandler(this.replaceToolStripMenuItem_Click);
            // 
            // toolStripSeparator11
            // 
            resources.ApplyResources(this.toolStripSeparator11, "toolStripSeparator11");
            this.toolStripSeparator11.Name = "toolStripSeparator11";
            // 
            // findBlockToolStripMenuItem
            // 
            resources.ApplyResources(this.findBlockToolStripMenuItem, "findBlockToolStripMenuItem");
            this.findBlockToolStripMenuItem.Name = "findBlockToolStripMenuItem";
            this.findBlockToolStripMenuItem.Click += new System.EventHandler(this.findBlockToolStripMenuItem_Click);
            // 
            // helpToolStripMenuItem
            // 
            resources.ApplyResources(this.helpToolStripMenuItem, "helpToolStripMenuItem");
            this.helpToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._menuItemAbout});
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            // 
            // _menuItemAbout
            // 
            resources.ApplyResources(this._menuItemAbout, "_menuItemAbout");
            this._menuItemAbout.Name = "_menuItemAbout";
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
            // 
            // toolStrip1
            // 
            resources.ApplyResources(this.toolStrip1, "toolStrip1");
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this._buttonOpen,
            this._buttonOpenFolder,
            this._buttonSave,
            this._buttonRefresh,
            this.toolStripSeparator1,
            this._buttonCut,
            this._buttonCopy,
            this._buttonPaste,
            this.toolStripSeparator6,
            this._buttonRename,
            this._buttonEdit,
            this._buttonDelete,
            this.toolStripSeparator2,
            this._buttonAddTagByte,
            this._buttonAddTagShort,
            this._buttonAddTagInt,
            this._buttonAddTagLong,
            this._buttonAddTagFloat,
            this._buttonAddTagDouble,
            this._buttonAddTagByteArray,
            this._buttonAddTagIntArray,
            this._buttonAddTagLongArray,
            this._buttonAddTagString,
            this._buttonAddTagList,
            this._buttonAddTagCompound,
            this.toolStripSeparator5,
            this._buttonFindNext});
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Stretch = true;
            // 
            // _buttonOpen
            // 
            resources.ApplyResources(this._buttonOpen, "_buttonOpen");
            this._buttonOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonOpen.Name = "_buttonOpen";
            // 
            // _buttonOpenFolder
            // 
            resources.ApplyResources(this._buttonOpenFolder, "_buttonOpenFolder");
            this._buttonOpenFolder.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonOpenFolder.Name = "_buttonOpenFolder";
            // 
            // _buttonSave
            // 
            resources.ApplyResources(this._buttonSave, "_buttonSave");
            this._buttonSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonSave.Name = "_buttonSave";
            // 
            // _buttonRefresh
            // 
            resources.ApplyResources(this._buttonRefresh, "_buttonRefresh");
            this._buttonRefresh.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonRefresh.Name = "_buttonRefresh";
            this._buttonRefresh.Click += new System.EventHandler(this._buttonRefresh_Click);
            // 
            // toolStripSeparator1
            // 
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // _buttonCut
            // 
            resources.ApplyResources(this._buttonCut, "_buttonCut");
            this._buttonCut.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonCut.Name = "_buttonCut";
            // 
            // _buttonCopy
            // 
            resources.ApplyResources(this._buttonCopy, "_buttonCopy");
            this._buttonCopy.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonCopy.Name = "_buttonCopy";
            // 
            // _buttonPaste
            // 
            resources.ApplyResources(this._buttonPaste, "_buttonPaste");
            this._buttonPaste.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonPaste.Name = "_buttonPaste";
            // 
            // toolStripSeparator6
            // 
            resources.ApplyResources(this.toolStripSeparator6, "toolStripSeparator6");
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            // 
            // _buttonRename
            // 
            resources.ApplyResources(this._buttonRename, "_buttonRename");
            this._buttonRename.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonRename.Name = "_buttonRename";
            // 
            // _buttonEdit
            // 
            resources.ApplyResources(this._buttonEdit, "_buttonEdit");
            this._buttonEdit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonEdit.Name = "_buttonEdit";
            // 
            // _buttonDelete
            // 
            resources.ApplyResources(this._buttonDelete, "_buttonDelete");
            this._buttonDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonDelete.Name = "_buttonDelete";
            // 
            // toolStripSeparator2
            // 
            resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // _buttonAddTagByte
            // 
            resources.ApplyResources(this._buttonAddTagByte, "_buttonAddTagByte");
            this._buttonAddTagByte.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagByte.Name = "_buttonAddTagByte";
            // 
            // _buttonAddTagShort
            // 
            resources.ApplyResources(this._buttonAddTagShort, "_buttonAddTagShort");
            this._buttonAddTagShort.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagShort.Name = "_buttonAddTagShort";
            // 
            // _buttonAddTagInt
            // 
            resources.ApplyResources(this._buttonAddTagInt, "_buttonAddTagInt");
            this._buttonAddTagInt.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagInt.Name = "_buttonAddTagInt";
            // 
            // _buttonAddTagLong
            // 
            resources.ApplyResources(this._buttonAddTagLong, "_buttonAddTagLong");
            this._buttonAddTagLong.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagLong.Name = "_buttonAddTagLong";
            // 
            // _buttonAddTagFloat
            // 
            resources.ApplyResources(this._buttonAddTagFloat, "_buttonAddTagFloat");
            this._buttonAddTagFloat.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagFloat.Name = "_buttonAddTagFloat";
            // 
            // _buttonAddTagDouble
            // 
            resources.ApplyResources(this._buttonAddTagDouble, "_buttonAddTagDouble");
            this._buttonAddTagDouble.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagDouble.Name = "_buttonAddTagDouble";
            // 
            // _buttonAddTagByteArray
            // 
            resources.ApplyResources(this._buttonAddTagByteArray, "_buttonAddTagByteArray");
            this._buttonAddTagByteArray.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagByteArray.Name = "_buttonAddTagByteArray";
            // 
            // _buttonAddTagIntArray
            // 
            resources.ApplyResources(this._buttonAddTagIntArray, "_buttonAddTagIntArray");
            this._buttonAddTagIntArray.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagIntArray.Name = "_buttonAddTagIntArray";
            // 
            // _buttonAddTagLongArray
            // 
            resources.ApplyResources(this._buttonAddTagLongArray, "_buttonAddTagLongArray");
            this._buttonAddTagLongArray.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagLongArray.Name = "_buttonAddTagLongArray";
            // 
            // _buttonAddTagString
            // 
            resources.ApplyResources(this._buttonAddTagString, "_buttonAddTagString");
            this._buttonAddTagString.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagString.Name = "_buttonAddTagString";
            // 
            // _buttonAddTagList
            // 
            resources.ApplyResources(this._buttonAddTagList, "_buttonAddTagList");
            this._buttonAddTagList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagList.Name = "_buttonAddTagList";
            // 
            // _buttonAddTagCompound
            // 
            resources.ApplyResources(this._buttonAddTagCompound, "_buttonAddTagCompound");
            this._buttonAddTagCompound.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonAddTagCompound.Name = "_buttonAddTagCompound";
            // 
            // toolStripSeparator5
            // 
            resources.ApplyResources(this.toolStripSeparator5, "toolStripSeparator5");
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            // 
            // _buttonFindNext
            // 
            resources.ApplyResources(this._buttonFindNext, "_buttonFindNext");
            this._buttonFindNext.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this._buttonFindNext.Name = "_buttonFindNext";
            // 
            // BottomToolStripPanel
            // 
            resources.ApplyResources(this.BottomToolStripPanel, "BottomToolStripPanel");
            this.BottomToolStripPanel.Name = "BottomToolStripPanel";
            this.BottomToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.BottomToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            // 
            // TopToolStripPanel
            // 
            resources.ApplyResources(this.TopToolStripPanel, "TopToolStripPanel");
            this.TopToolStripPanel.Name = "TopToolStripPanel";
            this.TopToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.TopToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            // 
            // RightToolStripPanel
            // 
            resources.ApplyResources(this.RightToolStripPanel, "RightToolStripPanel");
            this.RightToolStripPanel.Name = "RightToolStripPanel";
            this.RightToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.RightToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            // 
            // LeftToolStripPanel
            // 
            resources.ApplyResources(this.LeftToolStripPanel, "LeftToolStripPanel");
            this.LeftToolStripPanel.Name = "LeftToolStripPanel";
            this.LeftToolStripPanel.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.LeftToolStripPanel.RowMargin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            // 
            // ContentPanel
            // 
            resources.ApplyResources(this.ContentPanel, "ContentPanel");
            // 
            // contextMenuStrip1
            // 
            resources.ApplyResources(this.contextMenuStrip1, "contextMenuStrip1");
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.testToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            // 
            // testToolStripMenuItem
            // 
            resources.ApplyResources(this.testToolStripMenuItem, "testToolStripMenuItem");
            this.testToolStripMenuItem.Name = "testToolStripMenuItem";
            // 
            // _nodeTree
            // 
            resources.ApplyResources(this._nodeTree, "_nodeTree");
            this._nodeTree.AllowDrop = true;
            this._nodeTree.ImageList = this.imageList1;
            this._nodeTree.ItemHeight = 30;
            this._nodeTree.Name = "_nodeTree";
            this._nodeTree.SelectedNodes = ((System.Collections.Generic.List<System.Windows.Forms.TreeNode>)(resources.GetObject("_nodeTree.SelectedNodes")));
            // 
            // MainForm
            // 
            resources.ApplyResources(this, "$this");
            this.AllowDrop = true;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this._nodeTree);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainForm";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem searchToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private NBTExplorer.Vendor.MultiSelectTreeView.MultiSelectTreeView _nodeTree;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton _buttonOpen;
        private System.Windows.Forms.ToolStripButton _buttonSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton _buttonRename;
        private System.Windows.Forms.ToolStripButton _buttonEdit;
        private System.Windows.Forms.ToolStripButton _buttonDelete;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton _buttonAddTagByte;
        private System.Windows.Forms.ToolStripButton _buttonAddTagShort;
        private System.Windows.Forms.ToolStripButton _buttonAddTagInt;
        private System.Windows.Forms.ToolStripButton _buttonAddTagLong;
        private System.Windows.Forms.ToolStripButton _buttonAddTagFloat;
        private System.Windows.Forms.ToolStripButton _buttonAddTagDouble;
        private System.Windows.Forms.ToolStripButton _buttonAddTagByteArray;
        private System.Windows.Forms.ToolStripButton _buttonAddTagList;
        private System.Windows.Forms.ToolStripButton _buttonAddTagCompound;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ToolStripButton _buttonAddTagString;
        private System.Windows.Forms.ToolStripMenuItem _menuItemAbout;
        private System.Windows.Forms.ToolStripMenuItem _menuItemOpen;
        private System.Windows.Forms.ToolStripMenuItem _menuItemOpenFolder;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem _menuItemSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem _menuItemExit;
        private System.Windows.Forms.ToolStripMenuItem _menuItemFind;
        private System.Windows.Forms.ToolStripMenuItem _menuItemFindNext;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton _buttonFindNext;
        private System.Windows.Forms.ToolStripButton _buttonOpenFolder;
        private System.Windows.Forms.ToolStripMenuItem _menuItemOpenMinecraftSaveFolder;
        private System.Windows.Forms.ToolStripPanel BottomToolStripPanel;
        private System.Windows.Forms.ToolStripPanel TopToolStripPanel;
        private System.Windows.Forms.ToolStripPanel RightToolStripPanel;
        private System.Windows.Forms.ToolStripPanel LeftToolStripPanel;
        private System.Windows.Forms.ToolStripContentPanel ContentPanel;
        private System.Windows.Forms.ToolStripButton _buttonAddTagIntArray;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _menuItemCut;
        private System.Windows.Forms.ToolStripMenuItem _menuItemCopy;
        private System.Windows.Forms.ToolStripMenuItem _menuItemPaste;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem _menuItemRename;
        private System.Windows.Forms.ToolStripMenuItem _menuItemEditValue;
        private System.Windows.Forms.ToolStripMenuItem _menuItemDelete;
        private System.Windows.Forms.ToolStripButton _buttonCut;
        private System.Windows.Forms.ToolStripButton _buttonCopy;
        private System.Windows.Forms.ToolStripButton _buttonPaste;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem testToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem _menuItemRecentFiles;
        private System.Windows.Forms.ToolStripMenuItem _menuItemRecentFolders;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripButton _buttonRefresh;
        private System.Windows.Forms.ToolStripMenuItem _menuItemRefresh;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripMenuItem replaceToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripMenuItem _menuItemMoveUp;
        private System.Windows.Forms.ToolStripMenuItem _menuItemMoveDown;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripMenuItem findBlockToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;
        private System.Windows.Forms.ToolStripMenuItem _menuItemOpenInExplorer;
        private System.Windows.Forms.ToolStripButton _buttonAddTagLongArray;
    }
}

