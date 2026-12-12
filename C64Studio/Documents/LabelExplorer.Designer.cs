namespace RetroDevStudio.Documents
{
  partial class LabelExplorer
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
      components = new System.ComponentModel.Container();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LabelExplorer));
      treeProject = new DecentForms.TreeView();
      m_ImageListOutline = new System.Windows.Forms.ImageList( components );
      toolStripOutline = new System.Windows.Forms.ToolStrip();
      checkShowLocalLabels = new System.Windows.Forms.ToolStripButton();
      checkShowShortCutLabels = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
      checkSortBySource = new System.Windows.Forms.ToolStripButton();
      checkSortAlphabetically = new System.Windows.Forms.ToolStripButton();
      checkSortByType = new System.Windows.Forms.ToolStripButton();
      toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
      editLabelExplorerFilter = new System.Windows.Forms.ToolStripTextBox();
      ( (System.ComponentModel.ISupportInitialize)m_FileWatcher ).BeginInit();
      toolStripOutline.SuspendLayout();
      SuspendLayout();
      // 
      // treeProject
      // 
      treeProject.AllowDrag = false;
      treeProject.Anchor =    System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Bottom   |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      treeProject.BorderStyle = DecentForms.BorderStyle.FLAT;
      treeProject.DisplayAntiAliased = true;
      treeProject.ImageList = m_ImageListOutline;
      treeProject.LabelEdit = false;
      treeProject.Location = new System.Drawing.Point( 0, 28 );
      treeProject.Name = "treeProject";
      treeProject.ScrollAlwaysVisible = false;
      treeProject.SelectionMode = DecentForms.SelectionMode.NONE;
      treeProject.Size = new System.Drawing.Size( 534, 364 );
      treeProject.TabIndex = 0;
      treeProject.Text = "NoDblClkTreeView";
      treeProject.AfterSelect +=  treeProject_AfterSelect ;
      treeProject.NodeMouseDoubleClick +=  treeProject_NodeMouseDoubleClick ;
      treeProject.KeyDown +=  treeProject_KeyDown ;
      // 
      // m_ImageListOutline
      // 
      m_ImageListOutline.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
      m_ImageListOutline.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject( "m_ImageListOutline.ImageStream" );
      m_ImageListOutline.TransparentColor = System.Drawing.Color.Transparent;
      m_ImageListOutline.Images.SetKeyName( 0, "outline-zone.ico" );
      m_ImageListOutline.Images.SetKeyName( 1, "outline-label.ico" );
      m_ImageListOutline.Images.SetKeyName( 2, "outline-constant.ico" );
      m_ImageListOutline.Images.SetKeyName( 3, "outline-preprocessor-constant.ico" );
      // 
      // toolStripOutline
      // 
      toolStripOutline.Items.AddRange( new System.Windows.Forms.ToolStripItem[] { checkShowLocalLabels, checkShowShortCutLabels, toolStripSeparator1, checkSortBySource, checkSortAlphabetically, checkSortByType, toolStripSeparator2, editLabelExplorerFilter } );
      toolStripOutline.Location = new System.Drawing.Point( 0, 0 );
      toolStripOutline.Name = "toolStripOutline";
      toolStripOutline.Size = new System.Drawing.Size( 534, 25 );
      toolStripOutline.TabIndex = 1;
      toolStripOutline.Text = "toolStrip1";
      // 
      // checkShowLocalLabels
      // 
      checkShowLocalLabels.CheckOnClick = true;
      checkShowLocalLabels.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      checkShowLocalLabels.Image = (System.Drawing.Image)resources.GetObject( "checkShowLocalLabels.Image" );
      checkShowLocalLabels.ImageTransparentColor = System.Drawing.Color.Magenta;
      checkShowLocalLabels.Name = "checkShowLocalLabels";
      checkShowLocalLabels.Size = new System.Drawing.Size( 23, 22 );
      checkShowLocalLabels.Text = "show/hide local labels";
      checkShowLocalLabels.Click +=  checkShowLocalLabels_Click ;
      // 
      // checkShowShortCutLabels
      // 
      checkShowShortCutLabels.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      checkShowShortCutLabels.Image = (System.Drawing.Image)resources.GetObject( "checkShowShortCutLabels.Image" );
      checkShowShortCutLabels.ImageTransparentColor = System.Drawing.Color.Magenta;
      checkShowShortCutLabels.Name = "checkShowShortCutLabels";
      checkShowShortCutLabels.Size = new System.Drawing.Size( 23, 22 );
      checkShowShortCutLabels.Text = "show/hide short cut labels";
      checkShowShortCutLabels.Click +=  checkShowShortCutLabels_Click ;
      // 
      // toolStripSeparator1
      // 
      toolStripSeparator1.Name = "toolStripSeparator1";
      toolStripSeparator1.Size = new System.Drawing.Size( 6, 25 );
      // 
      // checkSortBySource
      // 
      checkSortBySource.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      checkSortBySource.Enabled = false;
      checkSortBySource.Image = (System.Drawing.Image)resources.GetObject( "checkSortBySource.Image" );
      checkSortBySource.ImageTransparentColor = System.Drawing.Color.Magenta;
      checkSortBySource.Name = "checkSortBySource";
      checkSortBySource.Size = new System.Drawing.Size( 23, 22 );
      checkSortBySource.Text = "Sort by Source";
      checkSortBySource.Click +=  checkSortBySource_Click ;
      // 
      // checkSortAlphabetically
      // 
      checkSortAlphabetically.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      checkSortAlphabetically.Image = (System.Drawing.Image)resources.GetObject( "checkSortAlphabetically.Image" );
      checkSortAlphabetically.ImageTransparentColor = System.Drawing.Color.Magenta;
      checkSortAlphabetically.Name = "checkSortAlphabetically";
      checkSortAlphabetically.Size = new System.Drawing.Size( 23, 22 );
      checkSortAlphabetically.Text = "Sort alphabetically";
      checkSortAlphabetically.Click +=  checkSortAlphabetically_Click ;
      // 
      // checkSortByType
      // 
      checkSortByType.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      checkSortByType.Enabled = false;
      checkSortByType.Image = (System.Drawing.Image)resources.GetObject( "checkSortByType.Image" );
      checkSortByType.ImageTransparentColor = System.Drawing.Color.Magenta;
      checkSortByType.Name = "checkSortByType";
      checkSortByType.Size = new System.Drawing.Size( 23, 22 );
      checkSortByType.Text = "Sort by type";
      checkSortByType.Click +=  checkSortByType_Click ;
      // 
      // toolStripSeparator2
      // 
      toolStripSeparator2.Name = "toolStripSeparator2";
      toolStripSeparator2.Size = new System.Drawing.Size( 6, 25 );
      // 
      // editLabelExplorerFilter
      // 
      editLabelExplorerFilter.AutoSize = false;
      editLabelExplorerFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
      editLabelExplorerFilter.Name = "editLabelExplorerFilter";
      editLabelExplorerFilter.Size = new System.Drawing.Size( 200, 23 );
      editLabelExplorerFilter.ToolTipText = "Label Filter";
      editLabelExplorerFilter.TextChanged +=  editLabelExplorerFilter_TextChanged ;
      // 
      // LabelExplorer
      // 
      ClientSize = new System.Drawing.Size( 534, 390 );
      Controls.Add( toolStripOutline );
      Controls.Add( treeProject );
      Icon = (System.Drawing.Icon)resources.GetObject( "$this.Icon" );
      Name = "LabelExplorer";
      Text = "Label Explorer";
      ( (System.ComponentModel.ISupportInitialize)m_FileWatcher ).EndInit();
      toolStripOutline.ResumeLayout( false );
      toolStripOutline.PerformLayout();
      ResumeLayout( false );
      PerformLayout();

    }

    #endregion

    public DecentForms.TreeView treeProject;
    private System.Windows.Forms.ImageList m_ImageListOutline;
    private System.Windows.Forms.ToolStrip toolStripOutline;
    public System.Windows.Forms.ToolStripButton checkShowLocalLabels;
    public System.Windows.Forms.ToolStripButton checkShowShortCutLabels;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    public System.Windows.Forms.ToolStripTextBox editLabelExplorerFilter;
    public System.Windows.Forms.ToolStripButton checkSortBySource;
    public System.Windows.Forms.ToolStripButton checkSortAlphabetically;
    public System.Windows.Forms.ToolStripButton checkSortByType;
  }
}
