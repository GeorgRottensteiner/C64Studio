namespace RetroDevStudio.Documents
{
  partial class FileManager
  {
    /// <summary>
    /// Erforderliche Designervariable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Verwendete Ressourcen bereinigen.
    /// </summary>
    /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
    protected override void Dispose( bool disposing )
    {
      if ( disposing && ( components != null ) )
      {
        components.Dispose();
      }
      base.Dispose( disposing );
    }

    #region Vom Komponenten-Designer generierter Code

    /// <summary>
    /// Erforderliche Methode für die Designerunterstützung.
    /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
    /// </summary>
    private void InitializeComponent()
    {
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FileManager));
      menuFileManager = new System.Windows.Forms.MenuStrip();
      toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
      openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      saveasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
      createEmptyTapeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      newDiskToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      d64ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      d64With40TracksToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      d71ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      d81ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
      cPCDSKToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      cPCDSKExtendedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
      validateMediumToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
      importFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      importDirArtFilesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
      closeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      debugToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      dumpBAMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      statusMedia = new System.Windows.Forms.StatusStrip();
      statusFileManager = new System.Windows.Forms.ToolStripStatusLabel();
      toolStrip1 = new System.Windows.Forms.ToolStrip();
      btnAddNew = new System.Windows.Forms.ToolStripButton();
      toolStripBtnImportFile = new System.Windows.Forms.ToolStripButton();
      toolStripBtnSave = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
      toolStripBtnMoveFileUp = new System.Windows.Forms.ToolStripButton();
      toolStripBtnMoveFileDown = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
      toolStripBtnExportToFile = new System.Windows.Forms.ToolStripButton();
      toolStripBtnOpenHex = new System.Windows.Forms.ToolStripButton();
      toolStripBtnOpenBASIC = new System.Windows.Forms.ToolStripSplitButton();
      labelMediaTitle = new System.Windows.Forms.ToolStripLabel();
      labelFolder = new System.Windows.Forms.Label();
      btnUp = new DecentForms.Button();
      listFiles2 = new DecentForms.ListControl();
      ( (System.ComponentModel.ISupportInitialize)m_FileWatcher ).BeginInit();
      menuFileManager.SuspendLayout();
      statusMedia.SuspendLayout();
      toolStrip1.SuspendLayout();
      SuspendLayout();
      // 
      // menuFileManager
      // 
      menuFileManager.ImageScalingSize = new System.Drawing.Size( 28, 28 );
      menuFileManager.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { toolStripMenuItem1, debugToolStripMenuItem } );
      menuFileManager.Location = new System.Drawing.Point( 0, 0 );
      menuFileManager.Name = "menuFileManager";
      menuFileManager.Size = new System.Drawing.Size( 677, 24 );
      menuFileManager.TabIndex = 0;
      menuFileManager.Text = "menuStrip1";
      // 
      // toolStripMenuItem1
      // 
      toolStripMenuItem1.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] { openToolStripMenuItem, saveToolStripMenuItem, saveasToolStripMenuItem, toolStripSeparator1, createEmptyTapeToolStripMenuItem, newDiskToolStripMenuItem, toolStripSeparator2, validateMediumToolStripMenuItem, toolStripSeparator3, importFileToolStripMenuItem, importDirArtFilesToolStripMenuItem, toolStripSeparator4, closeToolStripMenuItem } );
      toolStripMenuItem1.Name = "toolStripMenuItem1";
      toolStripMenuItem1.Size = new System.Drawing.Size( 87, 20 );
      toolStripMenuItem1.Text = "&File Manager";
      // 
      // openToolStripMenuItem
      // 
      openToolStripMenuItem.Name = "openToolStripMenuItem";
      openToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      openToolStripMenuItem.Text = "&Open...";
      openToolStripMenuItem.Click +=  openToolStripMenuItem_Click ;
      // 
      // saveToolStripMenuItem
      // 
      saveToolStripMenuItem.Name = "saveToolStripMenuItem";
      saveToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      saveToolStripMenuItem.Text = "&Save...";
      saveToolStripMenuItem.Click +=  saveToolStripMenuItem_Click ;
      // 
      // saveasToolStripMenuItem
      // 
      saveasToolStripMenuItem.Enabled = false;
      saveasToolStripMenuItem.Name = "saveasToolStripMenuItem";
      saveasToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      saveasToolStripMenuItem.Text = "Save &as...";
      saveasToolStripMenuItem.Click +=  saveasToolStripMenuItem_Click ;
      // 
      // toolStripSeparator1
      // 
      toolStripSeparator1.Name = "toolStripSeparator1";
      toolStripSeparator1.Size = new System.Drawing.Size( 179, 6 );
      // 
      // createEmptyTapeToolStripMenuItem
      // 
      createEmptyTapeToolStripMenuItem.Name = "createEmptyTapeToolStripMenuItem";
      createEmptyTapeToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      createEmptyTapeToolStripMenuItem.Text = "Create empty &Tape";
      createEmptyTapeToolStripMenuItem.Click +=  createEmptyTapeToolStripMenuItem_Click ;
      // 
      // newDiskToolStripMenuItem
      // 
      newDiskToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] { d64ToolStripMenuItem, d64With40TracksToolStripMenuItem, d71ToolStripMenuItem, d81ToolStripMenuItem, toolStripSeparator7, cPCDSKToolStripMenuItem, cPCDSKExtendedToolStripMenuItem } );
      newDiskToolStripMenuItem.Name = "newDiskToolStripMenuItem";
      newDiskToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      newDiskToolStripMenuItem.Text = "Create empty &Disk";
      // 
      // d64ToolStripMenuItem
      // 
      d64ToolStripMenuItem.Name = "d64ToolStripMenuItem";
      d64ToolStripMenuItem.Size = new System.Drawing.Size( 172, 22 );
      d64ToolStripMenuItem.Text = "D64";
      d64ToolStripMenuItem.Click +=  d64ToolStripMenuItem_Click ;
      // 
      // d64With40TracksToolStripMenuItem
      // 
      d64With40TracksToolStripMenuItem.Name = "d64With40TracksToolStripMenuItem";
      d64With40TracksToolStripMenuItem.Size = new System.Drawing.Size( 172, 22 );
      d64With40TracksToolStripMenuItem.Text = "D64 with 40 tracks";
      d64With40TracksToolStripMenuItem.Click +=  d64With40TracksToolStripMenuItem_Click ;
      // 
      // d71ToolStripMenuItem
      // 
      d71ToolStripMenuItem.Name = "d71ToolStripMenuItem";
      d71ToolStripMenuItem.Size = new System.Drawing.Size( 172, 22 );
      d71ToolStripMenuItem.Text = "D71";
      d71ToolStripMenuItem.Click +=  d71ToolStripMenuItem_Click ;
      // 
      // d81ToolStripMenuItem
      // 
      d81ToolStripMenuItem.Name = "d81ToolStripMenuItem";
      d81ToolStripMenuItem.Size = new System.Drawing.Size( 172, 22 );
      d81ToolStripMenuItem.Text = "D81";
      d81ToolStripMenuItem.Click +=  d81ToolStripMenuItem_Click ;
      // 
      // toolStripSeparator7
      // 
      toolStripSeparator7.Name = "toolStripSeparator7";
      toolStripSeparator7.Size = new System.Drawing.Size( 169, 6 );
      // 
      // cPCDSKToolStripMenuItem
      // 
      cPCDSKToolStripMenuItem.Name = "cPCDSKToolStripMenuItem";
      cPCDSKToolStripMenuItem.Size = new System.Drawing.Size( 172, 22 );
      cPCDSKToolStripMenuItem.Text = "CPC DSK";
      // 
      // cPCDSKExtendedToolStripMenuItem
      // 
      cPCDSKExtendedToolStripMenuItem.Name = "cPCDSKExtendedToolStripMenuItem";
      cPCDSKExtendedToolStripMenuItem.Size = new System.Drawing.Size( 172, 22 );
      cPCDSKExtendedToolStripMenuItem.Text = "CPC DSK extended";
      cPCDSKExtendedToolStripMenuItem.Click +=  cPCDSKExtendedToolStripMenuItem_Click ;
      // 
      // toolStripSeparator2
      // 
      toolStripSeparator2.Name = "toolStripSeparator2";
      toolStripSeparator2.Size = new System.Drawing.Size( 179, 6 );
      // 
      // validateMediumToolStripMenuItem
      // 
      validateMediumToolStripMenuItem.Enabled = false;
      validateMediumToolStripMenuItem.Name = "validateMediumToolStripMenuItem";
      validateMediumToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      validateMediumToolStripMenuItem.Text = "&Validate medium";
      validateMediumToolStripMenuItem.Click +=  validateMediumToolStripMenuItem_Click ;
      // 
      // toolStripSeparator3
      // 
      toolStripSeparator3.Name = "toolStripSeparator3";
      toolStripSeparator3.Size = new System.Drawing.Size( 179, 6 );
      // 
      // importFileToolStripMenuItem
      // 
      importFileToolStripMenuItem.Name = "importFileToolStripMenuItem";
      importFileToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      importFileToolStripMenuItem.Text = "Import File...";
      importFileToolStripMenuItem.Click +=  importFileToolStripMenuItem_Click ;
      // 
      // importDirArtFilesToolStripMenuItem
      // 
      importDirArtFilesToolStripMenuItem.Name = "importDirArtFilesToolStripMenuItem";
      importDirArtFilesToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      importDirArtFilesToolStripMenuItem.Text = "Import Dir Art Files...";
      importDirArtFilesToolStripMenuItem.Click +=  importDirArtFilesToolStripMenuItem_Click ;
      // 
      // toolStripSeparator4
      // 
      toolStripSeparator4.Name = "toolStripSeparator4";
      toolStripSeparator4.Size = new System.Drawing.Size( 179, 6 );
      // 
      // closeToolStripMenuItem
      // 
      closeToolStripMenuItem.Enabled = false;
      closeToolStripMenuItem.Name = "closeToolStripMenuItem";
      closeToolStripMenuItem.Size = new System.Drawing.Size( 182, 22 );
      closeToolStripMenuItem.Text = "&Close";
      // 
      // debugToolStripMenuItem
      // 
      debugToolStripMenuItem.DropDownItems.AddRange( new System.Windows.Forms.ToolStripItem[] { dumpBAMToolStripMenuItem } );
      debugToolStripMenuItem.Name = "debugToolStripMenuItem";
      debugToolStripMenuItem.Size = new System.Drawing.Size( 54, 20 );
      debugToolStripMenuItem.Text = "Debug";
      // 
      // dumpBAMToolStripMenuItem
      // 
      dumpBAMToolStripMenuItem.Name = "dumpBAMToolStripMenuItem";
      dumpBAMToolStripMenuItem.Size = new System.Drawing.Size( 136, 22 );
      dumpBAMToolStripMenuItem.Text = "Dump BAM";
      dumpBAMToolStripMenuItem.Click +=  dumpBAMToolStripMenuItem_Click ;
      // 
      // statusMedia
      // 
      statusMedia.ImageScalingSize = new System.Drawing.Size( 28, 28 );
      statusMedia.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { statusFileManager } );
      statusMedia.Location = new System.Drawing.Point( 0, 413 );
      statusMedia.Name = "statusMedia";
      statusMedia.Size = new System.Drawing.Size( 677, 22 );
      statusMedia.TabIndex = 2;
      statusMedia.Text = "statusStrip1";
      // 
      // statusFileManager
      // 
      statusFileManager.AutoSize = false;
      statusFileManager.Name = "statusFileManager";
      statusFileManager.Size = new System.Drawing.Size( 300, 17 );
      statusFileManager.Text = "toolStripStatusLabel1";
      statusFileManager.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // toolStrip1
      // 
      toolStrip1.Anchor =   System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      toolStrip1.AutoSize = false;
      toolStrip1.Dock = System.Windows.Forms.DockStyle.None;
      toolStrip1.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { btnAddNew, toolStripBtnImportFile, toolStripBtnSave, toolStripSeparator6, toolStripBtnMoveFileUp, toolStripBtnMoveFileDown, toolStripSeparator5, toolStripBtnExportToFile, toolStripBtnOpenHex, toolStripBtnOpenBASIC, labelMediaTitle } );
      toolStrip1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
      toolStrip1.Location = new System.Drawing.Point( 0, 24 );
      toolStrip1.Name = "toolStrip1";
      toolStrip1.Size = new System.Drawing.Size( 631, 20 );
      toolStrip1.TabIndex = 3;
      toolStrip1.Text = "toolStrip1";
      // 
      // btnAddNew
      // 
      btnAddNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      btnAddNew.Image = (System.Drawing.Image)resources.GetObject( "btnAddNew.Image" );
      btnAddNew.ImageTransparentColor = System.Drawing.Color.Magenta;
      btnAddNew.Name = "btnAddNew";
      btnAddNew.Size = new System.Drawing.Size( 23, 17 );
      btnAddNew.Text = "Add New File";
      btnAddNew.Click +=  btnAddNew_Click ;
      // 
      // toolStripBtnImportFile
      // 
      toolStripBtnImportFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnImportFile.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnImportFile.Image" );
      toolStripBtnImportFile.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnImportFile.Name = "toolStripBtnImportFile";
      toolStripBtnImportFile.Size = new System.Drawing.Size( 23, 17 );
      toolStripBtnImportFile.Text = "Import File";
      toolStripBtnImportFile.ToolTipText = "Import File";
      toolStripBtnImportFile.Click +=  toolStripBtnImportFile_Click ;
      // 
      // toolStripBtnSave
      // 
      toolStripBtnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnSave.Image = Properties.Resources.ToolSave;
      toolStripBtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnSave.Name = "toolStripBtnSave";
      toolStripBtnSave.Size = new System.Drawing.Size( 23, 17 );
      toolStripBtnSave.Text = "Save";
      toolStripBtnSave.Click +=  toolStripBtnSave_Click ;
      // 
      // toolStripSeparator6
      // 
      toolStripSeparator6.Name = "toolStripSeparator6";
      toolStripSeparator6.Size = new System.Drawing.Size( 6, 20 );
      // 
      // toolStripBtnMoveFileUp
      // 
      toolStripBtnMoveFileUp.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnMoveFileUp.Enabled = false;
      toolStripBtnMoveFileUp.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnMoveFileUp.Image" );
      toolStripBtnMoveFileUp.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnMoveFileUp.Name = "toolStripBtnMoveFileUp";
      toolStripBtnMoveFileUp.Size = new System.Drawing.Size( 23, 17 );
      toolStripBtnMoveFileUp.Text = "toolStripButton1";
      toolStripBtnMoveFileUp.ToolTipText = "Move File Up";
      toolStripBtnMoveFileUp.Click +=  toolStripBtnMoveFileUp_Click ;
      // 
      // toolStripBtnMoveFileDown
      // 
      toolStripBtnMoveFileDown.AutoSize = false;
      toolStripBtnMoveFileDown.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnMoveFileDown.Enabled = false;
      toolStripBtnMoveFileDown.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnMoveFileDown.Image" );
      toolStripBtnMoveFileDown.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnMoveFileDown.Name = "toolStripBtnMoveFileDown";
      toolStripBtnMoveFileDown.Size = new System.Drawing.Size( 23, 32 );
      toolStripBtnMoveFileDown.Text = "toolStripButton1";
      toolStripBtnMoveFileDown.ToolTipText = "Move File Down";
      toolStripBtnMoveFileDown.Click +=  toolStripBtnMoveFileDown_Click ;
      // 
      // toolStripSeparator5
      // 
      toolStripSeparator5.Name = "toolStripSeparator5";
      toolStripSeparator5.Size = new System.Drawing.Size( 6, 20 );
      // 
      // toolStripBtnExportToFile
      // 
      toolStripBtnExportToFile.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnExportToFile.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnExportToFile.Image" );
      toolStripBtnExportToFile.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnExportToFile.Name = "toolStripBtnExportToFile";
      toolStripBtnExportToFile.Size = new System.Drawing.Size( 23, 17 );
      toolStripBtnExportToFile.Text = "toolStripButton1";
      toolStripBtnExportToFile.ToolTipText = "Export to File";
      toolStripBtnExportToFile.Click +=  toolStripBtnExportToFile_Click ;
      // 
      // toolStripBtnOpenHex
      // 
      toolStripBtnOpenHex.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnOpenHex.Enabled = false;
      toolStripBtnOpenHex.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnOpenHex.Image" );
      toolStripBtnOpenHex.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnOpenHex.Name = "toolStripBtnOpenHex";
      toolStripBtnOpenHex.Size = new System.Drawing.Size( 23, 17 );
      toolStripBtnOpenHex.Text = "toolStripButton1";
      toolStripBtnOpenHex.ToolTipText = "Open in Hex Editor";
      toolStripBtnOpenHex.Click +=  toolStripBtnOpenHex_Click ;
      // 
      // toolStripBtnOpenBASIC
      // 
      toolStripBtnOpenBASIC.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      toolStripBtnOpenBASIC.Enabled = false;
      toolStripBtnOpenBASIC.Image = (System.Drawing.Image)resources.GetObject( "toolStripBtnOpenBASIC.Image" );
      toolStripBtnOpenBASIC.ImageTransparentColor = System.Drawing.Color.Magenta;
      toolStripBtnOpenBASIC.Name = "toolStripBtnOpenBASIC";
      toolStripBtnOpenBASIC.Size = new System.Drawing.Size( 32, 17 );
      toolStripBtnOpenBASIC.Text = "toolStripButton1";
      toolStripBtnOpenBASIC.ToolTipText = "Open in BASIC editor";
      // 
      // labelMediaTitle
      // 
      labelMediaTitle.AutoSize = false;
      labelMediaTitle.Name = "labelMediaTitle";
      labelMediaTitle.Size = new System.Drawing.Size( 300, 22 );
      labelMediaTitle.Text = "toolStripLabel1";
      labelMediaTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      labelMediaTitle.Click +=  labelMediaTitle_Click ;
      // 
      // labelFolder
      // 
      labelFolder.Anchor =   System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      labelFolder.Enabled = false;
      labelFolder.Location = new System.Drawing.Point( 43, 48 );
      labelFolder.Name = "labelFolder";
      labelFolder.Size = new System.Drawing.Size( 622, 20 );
      labelFolder.TabIndex = 6;
      labelFolder.Text = "/";
      labelFolder.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // btnUp
      // 
      btnUp.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
      btnUp.BorderStyle = DecentForms.BorderStyle.FLAT;
      btnUp.ButtonBorder = DecentForms.Button.ButtonStyle.RAISED;
      btnUp.DialogResult = System.Windows.Forms.DialogResult.OK;
      btnUp.DisplayAntiAliased = true;
      btnUp.Enabled = false;
      btnUp.Image = null;
      btnUp.Location = new System.Drawing.Point( 0, 47 );
      btnUp.Name = "btnUp";
      btnUp.Size = new System.Drawing.Size( 37, 23 );
      btnUp.TabIndex = 7;
      btnUp.Text = "Up";
      btnUp.Click +=  btnUp_Click ;
      // 
      // listFiles2
      // 
      listFiles2.AllowDrop = true;
      listFiles2.AllowSort = false;
      listFiles2.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      listFiles2.BorderStyle = DecentForms.BorderStyle.SUNKEN;
      listFiles2.CheckBoxes = false;
      listFiles2.DisplayAntiAliased = true;
      listFiles2.HasHeader = true;
      listFiles2.HeaderHeight = 24;
      listFiles2.ImageList = null;
      listFiles2.ItemHeight = 15;
      listFiles2.Location = new System.Drawing.Point( 0, 76 );
      listFiles2.MultiSelected = false;
      listFiles2.Name = "listFiles2";
      listFiles2.ScrollAlwaysVisible = false;
      listFiles2.SelectionMode = DecentForms.SelectionMode.ONE;
      listFiles2.Size = new System.Drawing.Size( 677, 334 );
      listFiles2.SortColumn = -1;
      listFiles2.SortOrder = DecentForms.SortOrder.NONE;
      listFiles2.TabIndex = 8;
      listFiles2.SelectedIndexChanged +=  listFiles_SelectedIndexChanged ;
      listFiles2.ItemDrag +=  listFiles2_ItemDrag ;
      listFiles2.MouseClick +=  listFiles2_MouseClick ;
      listFiles2.DrawSubItem +=  listFiles2_DrawSubItem ;
      listFiles2.DragDrop +=  listFiles2_DragDrop ;
      listFiles2.DragEnter +=  listFiles2_DragEnter ;
      listFiles2.MouseDoubleClick +=  listFiles2_MouseDoubleClick ;
      listFiles2.PreviewKeyDown +=  listFiles2_PreviewKeyDown ;
      // 
      // FileManager
      // 
      AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      ClientSize = new System.Drawing.Size( 677, 435 );
      Controls.Add( listFiles2 );
      Controls.Add( btnUp );
      Controls.Add( labelFolder );
      Controls.Add( toolStrip1 );
      Controls.Add( statusMedia );
      Controls.Add( menuFileManager );
      Icon = (System.Drawing.Icon)resources.GetObject( "$this.Icon" );
      MainMenuStrip = menuFileManager;
      Name = "FileManager";
      Text = "File Manager";
      ( (System.ComponentModel.ISupportInitialize)m_FileWatcher ).EndInit();
      menuFileManager.ResumeLayout( false );
      menuFileManager.PerformLayout();
      statusMedia.ResumeLayout( false );
      statusMedia.PerformLayout();
      toolStrip1.ResumeLayout( false );
      toolStrip1.PerformLayout();
      ResumeLayout( false );
      PerformLayout();

    }

    #endregion

    private System.Windows.Forms.MenuStrip menuFileManager;
    private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
    private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem closeToolStripMenuItem;
    private System.Windows.Forms.StatusStrip statusMedia;
    private System.Windows.Forms.ToolStripStatusLabel statusFileManager;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripMenuItem createEmptyTapeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem newDiskToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripMenuItem validateMediumToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripButton toolStripBtnMoveFileUp;
    private System.Windows.Forms.ToolStripButton toolStripBtnMoveFileDown;
    private System.Windows.Forms.ToolStripMenuItem importFileToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripMenuItem saveasToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
    private System.Windows.Forms.ToolStripLabel labelMediaTitle;
    private System.Windows.Forms.ToolStripMenuItem d64ToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem d81ToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem d64With40TracksToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripButton toolStripBtnOpenHex;
    private System.Windows.Forms.ToolStripSplitButton toolStripBtnOpenBASIC;
    private System.Windows.Forms.ToolStripButton toolStripBtnExportToFile;
    private System.Windows.Forms.ToolStripButton toolStripBtnImportFile;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
    private System.Windows.Forms.ToolStripMenuItem d71ToolStripMenuItem;
    private System.Windows.Forms.ToolStripButton toolStripBtnSave;
    private System.Windows.Forms.ToolStripButton btnAddNew;
    private System.Windows.Forms.ToolStripMenuItem importDirArtFilesToolStripMenuItem;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
    private System.Windows.Forms.ToolStripMenuItem cPCDSKToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem cPCDSKExtendedToolStripMenuItem;
    private System.Windows.Forms.Label labelFolder;
    private DecentForms.Button btnUp;
    private System.Windows.Forms.ToolStripMenuItem debugToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem dumpBAMToolStripMenuItem;
    private DecentForms.ListControl listFiles2;
  }
}
