namespace RetroDevStudio.Documents
{
  partial class DebugBreakpoints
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
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DebugBreakpoints));
      listBreakpoints = new DecentForms.ListControl();
      columnHeader1 = new System.Windows.Forms.ColumnHeader();
      columnHeader4 = new System.Windows.Forms.ColumnHeader();
      columnHeader5 = new System.Windows.Forms.ColumnHeader();
      columnHeader6 = new System.Windows.Forms.ColumnHeader();
      columnHeader3 = new System.Windows.Forms.ColumnHeader();
      columnHeader2 = new System.Windows.Forms.ColumnHeader();
      btnDeleteBreakpoint = new DecentForms.Button();
      groupBreakpointData = new System.Windows.Forms.GroupBox();
      comboSymbols = new System.Windows.Forms.ComboBox();
      checkTriggerStore = new System.Windows.Forms.CheckBox();
      checkTriggerLoad = new System.Windows.Forms.CheckBox();
      checkTriggerExec = new System.Windows.Forms.CheckBox();
      editTriggerConditions = new System.Windows.Forms.TextBox();
      label3 = new System.Windows.Forms.Label();
      label2 = new System.Windows.Forms.Label();
      editBPAddress = new System.Windows.Forms.TextBox();
      label1 = new System.Windows.Forms.Label();
      btnDeleteAll = new DecentForms.Button();
      btnApplyChanges = new DecentForms.Button();
      btnAddBreakpoint = new DecentForms.Button();
      ( (System.ComponentModel.ISupportInitialize)m_FileWatcher ).BeginInit();
      groupBreakpointData.SuspendLayout();
      SuspendLayout();
      // 
      // listBreakpoints
      // 
      listBreakpoints.AllowSort = true;
      listBreakpoints.Anchor =   System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      listBreakpoints.BorderStyle = DecentForms.BorderStyle.SUNKEN;
      listBreakpoints.CheckBoxes = false;
      listBreakpoints.DisplayAntiAliased = true;
      listBreakpoints.HasHeader = true;
      listBreakpoints.HeaderHeight = 24;
      listBreakpoints.ImageList = null;
      listBreakpoints.ItemHeight = 15;
      listBreakpoints.Location = new System.Drawing.Point( 12, 12 );
      listBreakpoints.MultiSelected = false;
      listBreakpoints.Name = "listBreakpoints";
      listBreakpoints.ScrollAlwaysVisible = false;
      listBreakpoints.SelectionMode = DecentForms.SelectionMode.NONE;
      listBreakpoints.Size = new System.Drawing.Size( 510, 166 );
      listBreakpoints.SortColumn = -1;
      listBreakpoints.SortOrder = DecentForms.SortOrder.NONE;
      listBreakpoints.TabIndex = 0;
      listBreakpoints.ItemActivate +=  listBreakpoints_ItemActivate ;
      listBreakpoints.SelectedIndexChanged +=  listBreakpoints_SelectedIndexChanged ;
      listBreakpoints.KeyDown +=  listBreakpoints_KeyDown ;
      // 
      // columnHeader1
      // 
      columnHeader1.Text = "No";
      columnHeader1.Width = 32;
      // 
      // columnHeader4
      // 
      columnHeader4.Text = "Document";
      columnHeader4.Width = 102;
      // 
      // columnHeader5
      // 
      columnHeader5.Text = "Line";
      // 
      // columnHeader6
      // 
      columnHeader6.Text = "Trigger";
      // 
      // columnHeader3
      // 
      columnHeader3.Text = "Conditions";
      columnHeader3.Width = 127;
      // 
      // columnHeader2
      // 
      columnHeader2.Text = "Address";
      columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
      columnHeader2.Width = 59;
      // 
      // btnDeleteBreakpoint
      // 
      btnDeleteBreakpoint.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
      btnDeleteBreakpoint.BorderStyle = DecentForms.BorderStyle.FLAT;
      btnDeleteBreakpoint.ButtonBorder = DecentForms.Button.ButtonStyle.RAISED;
      btnDeleteBreakpoint.DialogResult = System.Windows.Forms.DialogResult.OK;
      btnDeleteBreakpoint.DisplayAntiAliased = true;
      btnDeleteBreakpoint.Enabled = false;
      btnDeleteBreakpoint.Image = null;
      btnDeleteBreakpoint.Location = new System.Drawing.Point( 93, 184 );
      btnDeleteBreakpoint.Name = "btnDeleteBreakpoint";
      btnDeleteBreakpoint.Size = new System.Drawing.Size( 75, 23 );
      btnDeleteBreakpoint.TabIndex = 2;
      btnDeleteBreakpoint.Text = "Del";
      btnDeleteBreakpoint.Click +=  btnDeleteBreakpoint_Click ;
      // 
      // groupBreakpointData
      // 
      groupBreakpointData.Anchor =   System.Windows.Forms.AnchorStyles.Top  |  System.Windows.Forms.AnchorStyles.Left   |  System.Windows.Forms.AnchorStyles.Right ;
      groupBreakpointData.Controls.Add( comboSymbols );
      groupBreakpointData.Controls.Add( checkTriggerStore );
      groupBreakpointData.Controls.Add( checkTriggerLoad );
      groupBreakpointData.Controls.Add( checkTriggerExec );
      groupBreakpointData.Controls.Add( editTriggerConditions );
      groupBreakpointData.Controls.Add( label3 );
      groupBreakpointData.Controls.Add( label2 );
      groupBreakpointData.Controls.Add( editBPAddress );
      groupBreakpointData.Controls.Add( label1 );
      groupBreakpointData.Location = new System.Drawing.Point( 12, 213 );
      groupBreakpointData.Name = "groupBreakpointData";
      groupBreakpointData.Size = new System.Drawing.Size( 510, 99 );
      groupBreakpointData.TabIndex = 2;
      groupBreakpointData.TabStop = false;
      groupBreakpointData.Text = "Breakpoint Settings";
      // 
      // comboSymbols
      // 
      comboSymbols.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      comboSymbols.FormattingEnabled = true;
      comboSymbols.Location = new System.Drawing.Point( 210, 19 );
      comboSymbols.Name = "comboSymbols";
      comboSymbols.Size = new System.Drawing.Size( 145, 21 );
      comboSymbols.TabIndex = 1;
      comboSymbols.SelectedIndexChanged +=  comboSymbols_SelectedIndexChanged ;
      // 
      // checkTriggerStore
      // 
      checkTriggerStore.AutoSize = true;
      checkTriggerStore.Location = new System.Drawing.Point( 210, 71 );
      checkTriggerStore.Name = "checkTriggerStore";
      checkTriggerStore.Size = new System.Drawing.Size( 51, 17 );
      checkTriggerStore.TabIndex = 5;
      checkTriggerStore.Text = "Store";
      checkTriggerStore.UseVisualStyleBackColor = true;
      checkTriggerStore.CheckedChanged +=  checkTriggerStore_CheckedChanged ;
      // 
      // checkTriggerLoad
      // 
      checkTriggerLoad.AutoSize = true;
      checkTriggerLoad.Location = new System.Drawing.Point( 146, 71 );
      checkTriggerLoad.Name = "checkTriggerLoad";
      checkTriggerLoad.Size = new System.Drawing.Size( 50, 17 );
      checkTriggerLoad.TabIndex = 4;
      checkTriggerLoad.Text = "Load";
      checkTriggerLoad.UseVisualStyleBackColor = true;
      checkTriggerLoad.CheckedChanged +=  checkTriggerLoad_CheckedChanged ;
      // 
      // checkTriggerExec
      // 
      checkTriggerExec.AutoSize = true;
      checkTriggerExec.Checked = true;
      checkTriggerExec.CheckState = System.Windows.Forms.CheckState.Checked;
      checkTriggerExec.Location = new System.Drawing.Point( 67, 71 );
      checkTriggerExec.Name = "checkTriggerExec";
      checkTriggerExec.Size = new System.Drawing.Size( 65, 17 );
      checkTriggerExec.TabIndex = 3;
      checkTriggerExec.Text = "Execute";
      checkTriggerExec.UseVisualStyleBackColor = true;
      checkTriggerExec.CheckedChanged +=  checkTriggerExec_CheckedChanged ;
      // 
      // editTriggerConditions
      // 
      editTriggerConditions.Location = new System.Drawing.Point( 67, 45 );
      editTriggerConditions.Name = "editTriggerConditions";
      editTriggerConditions.Size = new System.Drawing.Size( 288, 20 );
      editTriggerConditions.TabIndex = 2;
      editTriggerConditions.TextChanged +=  editTriggerConditions_TextChanged ;
      // 
      // label3
      // 
      label3.AutoSize = true;
      label3.Location = new System.Drawing.Point( 2, 72 );
      label3.Name = "label3";
      label3.Size = new System.Drawing.Size( 58, 13 );
      label3.TabIndex = 0;
      label3.Text = "Trigger on:";
      // 
      // label2
      // 
      label2.AutoSize = true;
      label2.Location = new System.Drawing.Point( 2, 48 );
      label2.Name = "label2";
      label2.Size = new System.Drawing.Size( 59, 13 );
      label2.TabIndex = 0;
      label2.Text = "Conditions:";
      // 
      // editBPAddress
      // 
      editBPAddress.Location = new System.Drawing.Point( 67, 19 );
      editBPAddress.Name = "editBPAddress";
      editBPAddress.Size = new System.Drawing.Size( 129, 20 );
      editBPAddress.TabIndex = 0;
      editBPAddress.TextChanged +=  editBPAddress_TextChanged ;
      // 
      // label1
      // 
      label1.AutoSize = true;
      label1.Location = new System.Drawing.Point( 2, 22 );
      label1.Name = "label1";
      label1.Size = new System.Drawing.Size( 48, 13 );
      label1.TabIndex = 0;
      label1.Text = "Address:";
      // 
      // btnDeleteAll
      // 
      btnDeleteAll.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
      btnDeleteAll.BorderStyle = DecentForms.BorderStyle.FLAT;
      btnDeleteAll.ButtonBorder = DecentForms.Button.ButtonStyle.RAISED;
      btnDeleteAll.DialogResult = System.Windows.Forms.DialogResult.OK;
      btnDeleteAll.DisplayAntiAliased = true;
      btnDeleteAll.Image = null;
      btnDeleteAll.Location = new System.Drawing.Point( 174, 184 );
      btnDeleteAll.Name = "btnDeleteAll";
      btnDeleteAll.Size = new System.Drawing.Size( 75, 23 );
      btnDeleteAll.TabIndex = 3;
      btnDeleteAll.Text = "Del All";
      btnDeleteAll.Click +=  btnDeleteAllBreakpoints_Click ;
      // 
      // btnApplyChanges
      // 
      btnApplyChanges.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
      btnApplyChanges.BorderStyle = DecentForms.BorderStyle.FLAT;
      btnApplyChanges.ButtonBorder = DecentForms.Button.ButtonStyle.RAISED;
      btnApplyChanges.DialogResult = System.Windows.Forms.DialogResult.OK;
      btnApplyChanges.DisplayAntiAliased = true;
      btnApplyChanges.Enabled = false;
      btnApplyChanges.Image = null;
      btnApplyChanges.Location = new System.Drawing.Point( 277, 184 );
      btnApplyChanges.Name = "btnApplyChanges";
      btnApplyChanges.Size = new System.Drawing.Size( 75, 23 );
      btnApplyChanges.TabIndex = 4;
      btnApplyChanges.Text = "Apply";
      btnApplyChanges.Click +=  btnApplyChanges_Click ;
      // 
      // btnAddBreakpoint
      // 
      btnAddBreakpoint.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
      btnAddBreakpoint.BorderStyle = DecentForms.BorderStyle.FLAT;
      btnAddBreakpoint.ButtonBorder = DecentForms.Button.ButtonStyle.RAISED;
      btnAddBreakpoint.DialogResult = System.Windows.Forms.DialogResult.OK;
      btnAddBreakpoint.DisplayAntiAliased = true;
      btnAddBreakpoint.Enabled = false;
      btnAddBreakpoint.Image = null;
      btnAddBreakpoint.Location = new System.Drawing.Point( 12, 184 );
      btnAddBreakpoint.Name = "btnAddBreakpoint";
      btnAddBreakpoint.Size = new System.Drawing.Size( 75, 23 );
      btnAddBreakpoint.TabIndex = 1;
      btnAddBreakpoint.Text = "Add";
      btnAddBreakpoint.Click +=  btnAddBreakpoint_Click ;
      // 
      // DebugBreakpoints
      // 
      ClientSize = new System.Drawing.Size( 534, 390 );
      Controls.Add( groupBreakpointData );
      Controls.Add( btnDeleteAll );
      Controls.Add( btnDeleteBreakpoint );
      Controls.Add( btnAddBreakpoint );
      Controls.Add( btnApplyChanges );
      Controls.Add( listBreakpoints );
      Icon = (System.Drawing.Icon)resources.GetObject( "$this.Icon" );
      Name = "DebugBreakpoints";
      Text = "Breakpoints";
      ( (System.ComponentModel.ISupportInitialize)m_FileWatcher ).EndInit();
      groupBreakpointData.ResumeLayout( false );
      groupBreakpointData.PerformLayout();
      ResumeLayout( false );

    }

    #endregion

    private DecentForms.ListControl listBreakpoints;
    private System.Windows.Forms.ColumnHeader columnHeader1;
    private System.Windows.Forms.ColumnHeader columnHeader2;
    private System.Windows.Forms.ColumnHeader columnHeader3;
    private System.Windows.Forms.GroupBox groupBreakpointData;
    private System.Windows.Forms.TextBox editTriggerConditions;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.TextBox editBPAddress;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.ColumnHeader columnHeader4;
    private System.Windows.Forms.ColumnHeader columnHeader5;
    private System.Windows.Forms.CheckBox checkTriggerStore;
    private System.Windows.Forms.CheckBox checkTriggerLoad;
    private System.Windows.Forms.CheckBox checkTriggerExec;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.ColumnHeader columnHeader6;
    private System.Windows.Forms.ComboBox comboSymbols;
    private DecentForms.Button btnDeleteBreakpoint;
    private DecentForms.Button btnDeleteAll;
    private DecentForms.Button btnApplyChanges;
    private DecentForms.Button btnAddBreakpoint;
  }
}
