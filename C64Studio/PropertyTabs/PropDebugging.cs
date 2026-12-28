using RetroDevStudio.Dialogs;
using RetroDevStudio.Types;
using System;



namespace RetroDevStudio
{
  public partial class PropDebugging : PropertyTabs.PropertyTabBase
  {
    ProjectElement        Element;
    StudioCore            Core;



    public PropDebugging( ProjectElement Element, StudioCore Core )
    {
      this.Element = Element;
      this.Core = Core;
      TopLevel = false;
      Text = "Debug";
      InitializeComponent();

      AddType( CompileTargetType.NONE );
      AddType( CompileTargetType.PLAIN );
      AddType( CompileTargetType.PRG );
      AddType( CompileTargetType.T64 );
      AddType( CompileTargetType.TAP );
      AddType( CompileTargetType.D64 );
      AddType( CompileTargetType.D81 );

      if ( Element.DocumentInfo.Type == ProjectElement.ElementType.ASM_SOURCE )
      {
        foreach ( CompileTargetType tType in Enum.GetValues( typeof( CompileTargetType ) ) )
        {
          if ( GR.EnumHelper.GetAttributeOfType<MediaTypeAttribute>( tType ).Type == MediaType.CARTRIDGE )
          {
            AddType( tType );
          }
        }
      }

      foreach ( var configName in Element.DocumentInfo.Project.Settings.GetConfigurationNames() )
      {
        comboConfig.Items.Add( configName );
      }
      comboConfig.SelectedItem = Element.DocumentInfo.Project.Settings.CurrentConfig.Name;

      ProjectElement.PerConfigSettings    configSettings = Element.Settings[Element.DocumentInfo.Project.Settings.CurrentConfig.Name];

      SelectDebugType( configSettings.DebugFileType );
      editDebugCommand.Text             = configSettings.DebugFile;
    }



    private void SelectDebugType( CompileTargetType Type )
    {
      int     itemIndex = 0;
      foreach ( GR.Generic.Tupel<string, CompileTargetType> item in comboDebugFileType.Items )
      {
        if ( item.second == Type )
        {
          comboDebugFileType.SelectedIndex = itemIndex;
          return;
        }
        ++itemIndex;
      }
    }



    private void AddType( CompileTargetType Type )
    {
      comboDebugFileType.Items.Add( new GR.Generic.Tupel<string, CompileTargetType>( GR.EnumHelper.GetDescription( Type ), Type ) );
    }



    private void btnMacros_Click( DecentForms.ControlBase Sender )
    {
      FormMacros    formMacro = new FormMacros( Core, Element.DocumentInfo, editDebugCommand, true, true, "Macros.Debugging" );

      formMacro.ShowDialog();
    }



    private void comboConfig_SelectedIndexChanged( object sender, EventArgs e )
    {
      string    selectedConfig = comboConfig.SelectedItem.ToString();

      ProjectElement.PerConfigSettings    configSettings = Element.Settings[selectedConfig];

      SelectDebugType( configSettings.DebugFileType );
      editDebugCommand.Text = configSettings.DebugFile;
    }



    private void editDebugCommand_TextChanged( object sender, EventArgs e )
    {
      string    selectedConfig = comboConfig.SelectedItem.ToString();

      ProjectElement.PerConfigSettings    configSettings = Element.Settings[selectedConfig];

      if ( configSettings.DebugFile != editDebugCommand.Text )
      {
        configSettings.DebugFile = editDebugCommand.Text;
        Element.DocumentInfo.Project.SetModified();
      }
    }



    private void comboDebugFileType_SelectedIndexChanged( object sender, EventArgs e )
    {
      string    selectedConfig = comboConfig.SelectedItem.ToString();

      ProjectElement.PerConfigSettings    configSettings = Element.Settings[selectedConfig];

      var debugType = ( (GR.Generic.Tupel<string, CompileTargetType>)comboDebugFileType.SelectedItem ).second;

      if ( configSettings.DebugFileType != debugType )
      {
        configSettings.DebugFileType = debugType;
        Element.DocumentInfo.Project.SetModified();
      }
    }



  }
}
