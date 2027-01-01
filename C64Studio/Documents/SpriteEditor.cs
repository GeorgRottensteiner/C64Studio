using GR.Collections;
using GR.Generic;
using GR.Image;
using GR.Memory;
using RetroDevStudio.Controls;
using RetroDevStudio.Converter;
using RetroDevStudio.Dialogs;
using RetroDevStudio.Displayer;
using RetroDevStudio.Formats;
using RetroDevStudio.Types;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Windows.Forms;

namespace RetroDevStudio.Documents
{
  public partial class SpriteEditor : BaseDocument
  {
    enum ToolMode
    {
      SINGLE_PIXEL,
      FILL
    }

    private int                         m_CurrentSprite = 0;

    private string                      m_ImportError = "";

    private bool                        m_IsSpriteProject = true;

    private Formats.SpriteProject       m_SpriteProject = new RetroDevStudio.Formats.SpriteProject();

    private Formats.SpriteProject.Layer m_CurrentLayer = null;

    private bool                        m_ButtonReleased = false;

    private ToolMode                    m_Mode = ToolMode.SINGLE_PIXEL;

    private Timer                       m_AnimTimer = new Timer();

    private int                         m_AnimFramePos = 0;
    private int                         m_AnimFrameTicks = 0;

    public int                          m_SpriteWidth = 24;
    public int                          m_SpriteHeight = 21;

    private int                         m_SpriteEditorOrigWidth = -1;
    private int                         m_SpriteEditorOrigHeight = -1;
    private int                         m_ColorPaletteOffset = 0;

    private ColorSettingsBase           _ColorSettingsDlg = null;
    private ColorPaletteBase            _ColorPalette = null;

    private System.Drawing.Font         m_DefaultOutputFont = null;
    private ExportSpriteFormBase        m_ExportForm = null;
    private ImportSpriteFormBase        m_ImportForm = null;

    private bool                        _ShowPreviewAsOverlay = false;



    public SpriteEditor( StudioCore Core )
    {
      this.Core = Core;
      DocumentInfo.Type = ProjectElement.ElementType.SPRITE_SET;
      DocumentInfo.UndoManager.MainForm = Core.MainForm;

      m_IsSaveable = true;
      InitializeComponent();
      GR.Image.DPIHandler.ResizeControlsForDPI( this );
      SuspendLayout();

      c64HiResMultiColorToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC;
      mega65_16x2116ColorsToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.MEGA65_16_X_21_16_COLORS;
      mega65_24x214ColorsToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC;
      mega65_64x214ColorsToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.MEGA65_64_X_21_HIRES_OR_MC;
      x16_8x8ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_8_16_COLORS;
      x16_16x8ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_8_16_COLORS;
      x16_32x8ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_8_16_COLORS;
      x16_64x8ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_8_16_COLORS;
      x16_8x16ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_16_16_COLORS;
      x16_16x16ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_16_16_COLORS;
      x16_32x16ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_16_16_COLORS;
      x16_64x16ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_16_16_COLORS;
      x16_8x32ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_32_16_COLORS;
      x16_16x32ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_32_16_COLORS;
      x16_32x32ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_32_16_COLORS;
      x16_64x32ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_32_16_COLORS;
      x16_8x64ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_64_16_COLORS;
      x16_16x64ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_64_16_COLORS;
      x16_32x64ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_64_16_COLORS;
      x16_64x64ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_64_16_COLORS;
      x16_8x8x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_8_256_COLORS;
      x16_16x8x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_8_256_COLORS;
      x16_32x8x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_8_256_COLORS;
      x16_64x8x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_8_256_COLORS;
      x16_8x16x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_16_256_COLORS;
      x16_16x16x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_16_256_COLORS;
      x16_32x16x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_16_256_COLORS;
      x16_64x16x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_16_256_COLORS;
      x16_8x32x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_32_256_COLORS;
      x16_16x32x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_32_256_COLORS;
      x16_32x32x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_32_256_COLORS;
      x16_64x32x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_32_256_COLORS;
      x16_8x64x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_8_64_256_COLORS;
      x16_16x64x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_16_64_256_COLORS;
      x16_32x64x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_32_64_256_COLORS;
      x16_64x64x256ToolStripMenuItem.Tag = SpriteProject.SpriteProjectMode.COMMANDER_X16_64_64_256_COLORS;

      m_DefaultOutputFont = editDataExport.Font;
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "as assembly", typeof( ExportSpriteAsAssembly ) ) );
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "as BASIC DATA statements", typeof( ExportSpriteAsBASICData ) ) );
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "to binary file", typeof( ExportSpriteAsBinaryFile ) ) );
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "to C array", typeof( ExportSpriteAsCArray ) ) );
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "to image file", typeof( ExportSpriteAsImageFile ) ) );
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "to image (clipboard)", typeof( ExportSpriteAsImage ) ) );
      comboExportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "to Mega65 S-BASIC Spritedef", typeof( ExportSpriteAsSBASICFCSpritedef ) ) );
      comboExportMethod.SelectedIndex = 0;

      comboImportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "from assembly", typeof( ImportSpriteFromASM ) ) );
      comboImportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "from BASIC DATA statements", typeof( ImportSpriteFromBASICDATA ) ) );
      comboImportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "from HEX", typeof( ImportSpriteFromHEX ) ) );
      comboImportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "from sprite set/binary file", typeof( ImportSpriteFromBinaryFile ) ) );
      comboImportMethod.Items.Add( new GR.Generic.Tupel<string, Type>( "from image file", typeof( ImportSpriteFromImageFile ) ) );
      comboImportMethod.SelectedIndex = 0;

      m_SpriteEditorOrigWidth = pictureEditor.ClientSize.Width;
      m_SpriteEditorOrigHeight = pictureEditor.ClientSize.Height;
      m_ColorPaletteOffset = panelColorPalette.Location.X - pictureEditor.Right;

      listLayers.ItemAdded += new ArrangedItemList.ItemModifiedEventHandler( listLayers_ItemAdded );

      pictureEditor.DisplayPage.Create( m_SpriteWidth, m_SpriteHeight, GR.Drawing.PixelFormat.Format32bppRgb );
      layerPreview.DisplayPage.Create( 320, 200, GR.Drawing.PixelFormat.Format32bppRgb );
      panelSprites.PixelFormat = GR.Drawing.PixelFormat.Format32bppRgb;
      panelSprites.SetDisplaySize( 4 * m_SpriteWidth, 6 * m_SpriteHeight );
      panelSprites.ClientSize = new System.Drawing.Size( 4 * m_SpriteWidth * 2 + System.Windows.Forms.SystemInformation.VerticalScrollBarWidth, 6 * m_SpriteHeight * 2 );

      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        panelSprites.Items.Add( i.ToString(), m_SpriteProject.Sprites[i].Tile.Image );
        comboSprite.Items.Add( i );
      }
      ChangeColorSettingsDialog();

      for ( int i = 0; i < 16; ++i )
      {
        comboLayerColor.Items.Add( i.ToString( "d2" ) );
        comboLayerBGColor.Items.Add( i.ToString( "d2" ) );
      }
      comboLayerColor.SelectedIndex = 1;
      comboLayerBGColor.SelectedIndex = 0;
      comboSprite.SelectedIndex = 0;

      pictureEditor.SetImageSize( m_SpriteWidth, m_SpriteHeight );
      panelSprites.SelectedIndex = 0;

      pictureEditor.PostPaint += new GR.Forms.FastPictureBox.PostPaintCallback( pictureEditor_PostPaint );

      comboExportRange.Items.Add( "All" );
      comboExportRange.Items.Add( "Selection" );
      comboExportRange.Items.Add( "Range" );
      comboExportRange.SelectedIndex = 0;

      btnChangeMode.Text = GR.EnumHelper.GetDescription( m_SpriteProject.Mode );

      panelSprites.KeyDown += new KeyEventHandler( HandleKeyDown );
      pictureEditor.PreviewKeyDown += new PreviewKeyDownEventHandler( pictureEditor_PreviewKeyDown );

      RebuildSpriteImage( m_CurrentSprite );

      m_CurrentLayer = new Formats.SpriteProject.Layer();
      m_CurrentLayer.Name = "Default";
      m_SpriteProject.SpriteLayers.Add( m_CurrentLayer );
      foreach ( var layer in m_SpriteProject.SpriteLayers )
      {
        ArrangedItemEntry item = new ArrangedItemEntry( layer.Name );
        item.Tag = layer;
        listLayers.Items.Add( item );
      }

      labelCharNo.Text = "Sprite: " + m_CurrentSprite.ToString();
      RedrawEditor();

      panelSprites_SelectedIndexChanged( null, null );
      ChangeColorPalette();

      m_AnimTimer.Tick += animTimer_Tick;
      AdjustSpriteSizes();
      UpdateSpriteSelectionInfo();
      ResumeLayout();
    }



    private void RedrawEditor()
    {
      if ( ( _ShowPreviewAsOverlay )
      && ( m_CurrentLayer != null )
      && ( listLayerSprites.SelectedIndex != -1 ) )
      {
        var mainSprite = m_CurrentLayer.Sprites[listLayerSprites.SelectedIndex];

        int mainXFactor = mainSprite.ExpandX ? 2 : 1;
        int mainYFactor = mainSprite.ExpandY ? 2 : 1;

        pictureEditor.SetImageSize( m_SpriteWidth * mainXFactor, m_SpriteHeight * mainYFactor );

        var finalImage = new MemoryImage( m_SpriteProject.Sprites[m_CurrentSprite].Tile.Image.Width * mainXFactor,
                                          m_SpriteProject.Sprites[m_CurrentSprite].Tile.Image.Height * mainYFactor,
                                          m_SpriteProject.Sprites[m_CurrentSprite].Tile.Image.PixelFormat );
        finalImage.Box( 0, 0, finalImage.Width, finalImage.Height, m_SpriteProject.Colors.Palette.ColorValues[m_SpriteProject.Colors.BackgroundColor] );
        foreach ( var layerSprite in m_CurrentLayer.Sprites )
        {
          var sprite = m_SpriteProject.Sprites[layerSprite.Index];

          DrawSpriteImage( finalImage,
                           ( layerSprite.X - mainSprite.X ) * mainXFactor,
                           ( layerSprite.Y - mainSprite.Y ) * mainYFactor,
                           sprite.Tile.Data, sprite.Tile.Colors.Palette, sprite.Tile.Width, sprite.Tile.Height,
                           sprite.Tile.CustomColor,
                           sprite.Mode,
                           m_SpriteProject.Colors.BackgroundColor,
                           m_SpriteProject.Colors.MultiColor1, m_SpriteProject.Colors.MultiColor2,
                           layerSprite.ExpandX, layerSprite.ExpandY, true, sprite.Tile.Colors.PaletteOffset );
        }

        pictureEditor.Image = finalImage;
      }
      else
      {
        pictureEditor.SetImageSize( m_SpriteWidth, m_SpriteHeight );

        pictureEditor.Image = m_SpriteProject.Sprites[m_CurrentSprite].Tile.Image;
      }
    }



    private void animTimer_Tick( object sender, EventArgs e )
    {
      if ( m_AnimFramePos >= m_SpriteProject.SpriteLayers.Count )
      {
        m_AnimFramePos = 0;
        m_AnimFrameTicks = 0;
        listLayers.SelectedIndex = m_AnimFramePos;
      }
      m_AnimFrameTicks += 100;
      if ( m_AnimFrameTicks >= m_CurrentLayer.DelayMS )
      {
        m_AnimFrameTicks -= m_CurrentLayer.DelayMS;
        m_AnimFramePos = ( m_AnimFramePos + 1 ) % m_SpriteProject.SpriteLayers.Count;
        listLayers.SelectedIndex = m_AnimFramePos;
      }
    }



    void pictureEditor_PreviewKeyDown( object sender, PreviewKeyDownEventArgs e )
    {
      KeyEventArgs ke = new KeyEventArgs( e.KeyData );
      HandleKeyDown( sender, ke );
    }



    void DrawSpriteImage( GR.Image.IImage Target, int X, int Y, GR.Memory.ByteBuffer Data, Palette Palette, int Width, int Height, int CustomColor, SpriteMode Mode, int BackgroundColor, int MultiColor1, int MultiColor2, bool ExpandX, bool ExpandY, bool TransparentBackground, int PaletteOffset )
    {
      switch ( Mode )
      {
        case SpriteMode.COMMODORE_24_X_21_MULTICOLOR:
        case SpriteMode.MEGA65_64_X_21_16_MULTICOLOR:
          SpriteDisplayer.DisplayMultiColorSprite( Data, Palette, Width, Height, BackgroundColor, MultiColor1, MultiColor2, CustomColor, Target, X, Y, ExpandX, ExpandY, TransparentBackground );
          break;
        case SpriteMode.COMMODORE_24_X_21_HIRES:
        case SpriteMode.MEGA65_64_X_21_16_HIRES:
          SpriteDisplayer.DisplayHiResSprite( Data, Palette, Width, Height, BackgroundColor, CustomColor, Target, X, Y, ExpandX, ExpandY, TransparentBackground );
          break;
        case SpriteMode.MEGA65_16_X_21_16_COLORS:
          SpriteDisplayer.DisplayNCMSprite( Data, Palette, Width, Height, BackgroundColor, Target, X, Y, ExpandX, ExpandY, TransparentBackground );
          break;
        case SpriteMode.COMMANDER_X16_8_8_16_COLORS:
        case SpriteMode.COMMANDER_X16_8_16_16_COLORS:
        case SpriteMode.COMMANDER_X16_8_32_16_COLORS:
        case SpriteMode.COMMANDER_X16_8_64_16_COLORS:
        case SpriteMode.COMMANDER_X16_16_8_16_COLORS:
        case SpriteMode.COMMANDER_X16_16_16_16_COLORS:
        case SpriteMode.COMMANDER_X16_16_32_16_COLORS:
        case SpriteMode.COMMANDER_X16_16_64_16_COLORS:
        case SpriteMode.COMMANDER_X16_32_8_16_COLORS:
        case SpriteMode.COMMANDER_X16_32_16_16_COLORS:
        case SpriteMode.COMMANDER_X16_32_32_16_COLORS:
        case SpriteMode.COMMANDER_X16_32_64_16_COLORS:
        case SpriteMode.COMMANDER_X16_64_8_16_COLORS:
        case SpriteMode.COMMANDER_X16_64_16_16_COLORS:
        case SpriteMode.COMMANDER_X16_64_32_16_COLORS:
        case SpriteMode.COMMANDER_X16_64_64_16_COLORS:
          SpriteDisplayer.DisplayX1616ColorSprite( Data, Palette, PaletteOffset, Width, Height, BackgroundColor, Target, X, Y, TransparentBackground );
          break;
        case SpriteMode.COMMANDER_X16_8_8_256_COLORS:
        case SpriteMode.COMMANDER_X16_8_16_256_COLORS:
        case SpriteMode.COMMANDER_X16_8_32_256_COLORS:
        case SpriteMode.COMMANDER_X16_8_64_256_COLORS:
        case SpriteMode.COMMANDER_X16_16_8_256_COLORS:
        case SpriteMode.COMMANDER_X16_16_16_256_COLORS:
        case SpriteMode.COMMANDER_X16_16_32_256_COLORS:
        case SpriteMode.COMMANDER_X16_16_64_256_COLORS:
        case SpriteMode.COMMANDER_X16_32_8_256_COLORS:
        case SpriteMode.COMMANDER_X16_32_16_256_COLORS:
        case SpriteMode.COMMANDER_X16_32_32_256_COLORS:
        case SpriteMode.COMMANDER_X16_32_64_256_COLORS:
        case SpriteMode.COMMANDER_X16_64_8_256_COLORS:
        case SpriteMode.COMMANDER_X16_64_16_256_COLORS:
        case SpriteMode.COMMANDER_X16_64_32_256_COLORS:
        case SpriteMode.COMMANDER_X16_64_64_256_COLORS:
          SpriteDisplayer.DisplayX16256ColorSprite( Data, Palette, PaletteOffset, Width, Height, BackgroundColor, Target, X, Y, TransparentBackground );
          break;
        default:
          Debug.Log( "DrawSpriteImage unsupported mode " + Mode );
          break;
      }
    }



    void RebuildSpriteImage( int SpriteIndex )
    {
      var Data = m_SpriteProject.Sprites[SpriteIndex];

      DrawSpriteImage( Data.Tile.Image, 0, 0, Data.Tile.Data, Data.Tile.Colors.Palette, Data.Tile.Width, Data.Tile.Height,
        Data.Tile.CustomColor,
        Data.Mode,
        m_SpriteProject.Colors.BackgroundColor,
        m_SpriteProject.Colors.MultiColor1, m_SpriteProject.Colors.MultiColor2,
        false, false, false, Data.Tile.Colors.PaletteOffset );
    }



    private new bool Modified
    {
      get
      {
        return base.Modified;
      }
      set
      {
        if ( value )
        {
          SetModified();
        }
        else
        {
          SetUnmodified();
        }
        saveSpriteProjectToolStripMenuItem.Enabled = Modified;
      }
    }



    void MirrorX()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int y = 0; y < m_SpriteHeight; ++y )
        {
          for ( int x = 0; x < m_SpriteWidth / 2; x += Lookup.PixelWidth( sprite.Tile.Mode ) )
          {
            var tempColor = sprite.Tile.GetPixel( x, y );
            sprite.Tile.SetPixel( x, y, sprite.Tile.GetPixel( m_SpriteWidth - Lookup.PixelWidth( sprite.Tile.Mode ) - x, y ) );
            sprite.Tile.SetPixel( m_SpriteWidth - Lookup.PixelWidth( sprite.Tile.Mode ) - x, y, tempColor );
          }
        }
        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    void MirrorY()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int y = 0; y < m_SpriteHeight / 2; ++y )
        {
          for ( int x = 0; x < m_SpriteWidth; x += Lookup.PixelWidth( sprite.Tile.Mode ) )
          {
            var oldValue = sprite.Tile.GetPixel( x, y );
            sprite.Tile.SetPixel( x, y, sprite.Tile.GetPixel( x, m_SpriteHeight - 1 - y ) );
            sprite.Tile.SetPixel( x, m_SpriteHeight - 1 - y, oldValue );
          }
        }
        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    void HandleKeyDown( object sender, KeyEventArgs e )
    {
      if ( ( e.Modifiers == Keys.Control )
      && ( e.KeyCode == Keys.C ) )
      {
        // copy
        CopySpriteToClipboard();
      }
      else if ( ( e.Modifiers == Keys.Control )
      && ( e.KeyCode == Keys.V ) )
      {
        PasteFromClipboard();
        if ( m_ImportError.Length > 0 )
        {
          Core.Notification.MessageBox( "Error while converting", m_ImportError );
        }
      }
    }



    private void comboColor_DrawItem( object sender, DrawItemEventArgs e )
    {
      ComboBox combo = (ComboBox)sender;

      Core.Theming.DrawSingleColorComboBox( combo, e, ConstantData.Palette );
    }



    private void comboMulticolor_DrawItem( object sender, DrawItemEventArgs e )
    {
      ComboBox combo = (ComboBox)sender;

      Core.Theming.DrawMultiColorComboBox( combo, e, ConstantData.Palette );
    }



    private void pictureEditor_MouseDown( object sender, MouseEventArgs e )
    {
      pictureEditor.Focus();
      HandleMouseOnEditor( e.X, e.Y, e.Button );
    }



    private void HandleMouseOnEditor( int X, int Y, MouseButtons Buttons )
    {
      if ( !pictureEditor.ClientRectangle.Contains( X, Y ) )
      {
        return;
      }

      int     charX = ( X * m_SpriteWidth ) / pictureEditor.ClientRectangle.Width;
      int     charY = ( Y * m_SpriteHeight ) / pictureEditor.ClientRectangle.Height;

      var affectedSprite = m_SpriteProject.Sprites[m_CurrentSprite];

      var     newColor = _ColorPalette.SelectedColor;

      if ( ( Core.Settings.BehaviourRightClickIsBGColorPaint )
      &&   ( ( Buttons & MouseButtons.Right ) != 0 ) )
      {
        Buttons = MouseButtons.Left;
        newColor = new ColorEntry( ColorType.BACKGROUND, (byte)m_SpriteProject.Colors.BackgroundColor );
      }
      if ( newColor.Type == ColorType.BACKGROUND )
      {
        newColor.ColorIndex = 0;
      }

      if ( ( ( Buttons & MouseButtons.Middle ) != 0 )
      ||   ( ( ( Buttons & MouseButtons.Left ) != 0 )
      &&     ( ( Control.ModifierKeys & Keys.Shift ) != 0 ) ) )
      {
        Buttons &= ~MouseButtons.Left;

        if ( m_ButtonReleased )
        {
          // middle button toggles selected color
          _ColorPalette.ToggleSelectedColor();
          m_ButtonReleased = false;
        }
        return;
      }

      if ( ( Buttons & MouseButtons.Left ) != 0 )
      {
        Undo.UndoTask undo = null;
        if ( m_ButtonReleased )
        {
          undo = new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, m_CurrentSprite );
          m_ButtonReleased = false;
        }

        bool  modified = false;
        switch ( m_Mode )
        {
          case ToolMode.SINGLE_PIXEL:
            modified = affectedSprite.Tile.SetPixel( charX, charY, newColor );
            break;
          case ToolMode.FILL:
            modified = affectedSprite.Tile.Fill( charX, charY, newColor );
            break;
        }

        if ( modified )
        {
          Modified = true;

          if ( undo != null )
          {
            DocumentInfo.UndoManager.AddUndoTask( undo );
          }

          SpriteChanged( m_CurrentSprite );
        }
      }
      else
      {
        m_ButtonReleased = true;
      }
      if ( ( Buttons & MouseButtons.Right ) != 0 )
      {
        var pickedColor = affectedSprite.Tile.GetPixel( charX, charY );

        _ColorPalette.SelectedColor = pickedColor;
      }
    }



    private void pictureEditor_MouseMove( object sender, MouseEventArgs e )
    {
      MouseButtons    buttons = e.Button;
      if ( !pictureEditor.Focused )
      {
        buttons = 0;
      }
      HandleMouseOnEditor( e.X, e.Y, buttons );
    }



    private void panelSprites_SelectedIndexChanged( object sender, EventArgs e )
    {
      int newSpriteIndex = panelSprites.SelectedIndex;
      if ( newSpriteIndex != -1 )
      {
        SelectSprite( newSpriteIndex );
      }
    }



    private void SelectSprite( int spriteIndex )
    {
      if ( m_CurrentSprite != spriteIndex )
      {
        labelCharNo.Text = "Sprite: " + spriteIndex.ToString();
        m_CurrentSprite = spriteIndex;

        DoNotUpdateFromControls = true;

        _ColorSettingsDlg.PaletteOffset = m_SpriteProject.Sprites[m_CurrentSprite].Tile.Colors.PaletteOffset;
        if ( ( !Lookup.HasCustomPalette( m_SpriteProject.Mode ) )
        &&   ( !Lookup.HasCustomPalette( m_SpriteProject.Sprites[m_CurrentSprite].Tile.Mode ) ) )
        {
          _ColorSettingsDlg.CustomColor = m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor;
          _ColorSettingsDlg.MultiColorEnabled = ( m_SpriteProject.Sprites[m_CurrentSprite].Mode == SpriteMode.COMMODORE_24_X_21_MULTICOLOR );
        }
        else
        {
          _ColorSettingsDlg.ActivePalette = m_SpriteProject.Sprites[m_CurrentSprite].Tile.Colors.ActivePalette;
          m_SpriteProject.Colors.ActivePalette = m_SpriteProject.Sprites[m_CurrentSprite].Tile.Colors.ActivePalette;
        }
        ChangeColorPalette();
        DoNotUpdateFromControls = false;

        RedrawEditor();
      }
      if ( panelSprites.SelectedIndex != m_CurrentSprite )
      {
        panelSprites.SelectedIndex = m_CurrentSprite;
      }
      btnClearSprite.Enabled = ( panelSprites.SelectedIndex != -1 );
      btnDeleteSprite.Enabled = ( panelSprites.SelectedIndex != -1 );
    }



    private void openToolStripMenuItem_Click( object sender, EventArgs e )
    {
      string filename;

      if ( OpenFile( "Open Sprite Project or File", Types.Constants.FILEFILTER_SPRITE + Types.Constants.FILEFILTER_SPRITE_SPRITEPAD + Types.Constants.FILEFILTER_ALL, out filename ) )
      {
        ImportSprites( filename, true, true, 0 );
      }
    }



    public void Clear()
    {
      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        m_SpriteProject.Sprites[i].Tile.CustomColor = 0;
        m_SpriteProject.Sprites[i].Mode = SpriteMode.COMMODORE_24_X_21_HIRES;
      }
      //DocumentInfo.DocumentFilename = "";
      m_SpriteProject.SpriteLayers.Clear();

      m_CurrentSprite = 0;
      m_CurrentLayer = new RetroDevStudio.Formats.SpriteProject.Layer();
      m_CurrentLayer.Name = "Default";
      m_SpriteProject.SpriteLayers.Add( m_CurrentLayer );
      listLayerSprites.Items.Clear();
      listLayers.Items.Clear();

      foreach ( var layer in m_SpriteProject.SpriteLayers )
      {
        ArrangedItemEntry item = new ArrangedItemEntry( layer.Name );
        item.Tag = layer;
        listLayers.Items.Add( item );
      }
      CurrentSpriteModified();
      RedrawPreviewLayer();
    }



    private void CurrentSpriteModified()
    {
      // check if preview needs to be redrawn
      if ( m_CurrentLayer != null )
      {
        foreach ( var sprite in m_CurrentLayer.Sprites )
        {
          if ( sprite.Index == m_CurrentSprite )
          {
            RedrawPreviewLayer();
            break;
          }
        }
      }
    }



    public bool ImportSprites( string Filename, bool OnlyImportFromProject, bool AddUndo, int startIndex, int BytesToSkip = 0, bool ExpectPadding = false )
    {
      GR.Memory.ByteBuffer projectFile = GR.IO.File.ReadAllBytes( Filename );
      if ( projectFile == null )
      {
        return false;
      }

      GR.IO.MemoryReader memIn = projectFile.MemoryReader();

      if ( GR.Path.GetExtension( Filename ).ToUpper() == ".SPD" )
      {
        var spritePad = new SpritePadProject();

        if ( !spritePad.ReadFromBuffer( projectFile ) )
        {
          return false;
        }
        btnChangeMode.Text = GR.EnumHelper.GetDescription( SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC );

        m_SpriteProject.Colors.BackgroundColor = spritePad.BackgroundColor;
        m_SpriteProject.Colors.MultiColor1 = spritePad.MultiColor1;
        m_SpriteProject.Colors.MultiColor2 = spritePad.MultiColor2;
        for ( int i = 0; i < spritePad.NumSprites; ++i )
        {
          if ( startIndex + i < m_SpriteProject.Sprites.Count )
          {
            if ( AddUndo )
            {
              DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, startIndex + i ), i == 0 );
            }

            spritePad.Sprites[i].Data.CopyTo( m_SpriteProject.Sprites[startIndex + i].Tile.Data, 0, 63 );
            m_SpriteProject.Sprites[startIndex + i].Tile.CustomColor = (byte)spritePad.Sprites[i].Color;
            m_SpriteProject.Sprites[startIndex + i].Mode = spritePad.Sprites[i].Multicolor ? SpriteMode.COMMODORE_24_X_21_MULTICOLOR : SpriteMode.COMMODORE_24_X_21_HIRES;
            m_SpriteProject.Sprites[startIndex + i].Tile.Mode = Lookup.GraphicTileModeFromSpriteMode( m_SpriteProject.Sprites[startIndex + i].Mode );
          }
        }
        ChangeColorSettingsDialog();
        ChangeColorPalette();
        OnPaletteChanged();

        editSpriteFrom.Text = "0";
        editSpriteCount.Text = spritePad.NumSprites.ToString();

        if ( ( m_SpriteProject.ExportStartIndex != 0 )
        ||   ( ( m_SpriteProject.ExportSpriteCount != 256 )
        &&     ( m_SpriteProject.ExportSpriteCount != 0 ) ) )
        {
          comboExportRange.SelectedIndex = 2;
        }

        panelSprites.Invalidate();
        pictureEditor.Invalidate();
        Modified = false;

        saveSpriteProjectToolStripMenuItem.Enabled = true;
        closeCharsetProjectToolStripMenuItem.Enabled = true;
        EnableFileWatcher();
        return true;
      }
      else if ( GR.Path.GetExtension( Filename ).ToUpper() != ".SPRITEPROJECT" )
      {
        bool allFillBytesZero = true;

        if ( ( BytesToSkip > 0 )
        && ( BytesToSkip < projectFile.Length ) )
        {
          projectFile = projectFile.SubBuffer( BytesToSkip );
          memIn = projectFile.MemoryReader();
        }

        int numBytesPerSprite = Lookup.NumBytesOfSingleSprite( m_SpriteProject.Mode );
        int numBytesPerSpritePadded = Lookup.NumPaddedBytesOfSingleSprite( m_SpriteProject.Mode );
        int numSprites = 0;
        if ( ExpectPadding )
        {
          numSprites = (int)( projectFile.Length - numBytesPerSprite ) / numBytesPerSpritePadded + 1;
        }
        else
        {
          numSprites = (int)( projectFile.Length ) / numBytesPerSprite;
        }
        for ( int i = 0; i < numSprites; ++i )
        {
          GR.Memory.ByteBuffer tempBuffer = new GR.Memory.ByteBuffer();

          if ( ExpectPadding )
          {
            memIn.ReadBlock( tempBuffer, (uint)numBytesPerSpritePadded );
          }
          else
          {
            memIn.ReadBlock( tempBuffer, (uint)numBytesPerSprite );
          }
          if ( startIndex + i < m_SpriteProject.Sprites.Count )
          {
            if ( AddUndo )
            {
              DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, startIndex + i ), i == 0 );
            }

            tempBuffer.CopyTo( m_SpriteProject.Sprites[startIndex + i].Tile.Data, 0, numBytesPerSprite );

            if ( tempBuffer.ByteAt( numBytesPerSprite ) != 0 )
            {
              allFillBytesZero = false;
            }
            if ( m_SpriteProject.Mode == SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC )
            {
              m_SpriteProject.Sprites[startIndex + i].Tile.CustomColor = (byte)( tempBuffer.ByteAt( numBytesPerSprite ) & 0xf );
              m_SpriteProject.Sprites[startIndex + i].Mode = ( ( tempBuffer.ByteAt( numBytesPerSprite ) & 0x80 ) != 0 ) ? SpriteMode.COMMODORE_24_X_21_MULTICOLOR : SpriteMode.COMMODORE_24_X_21_HIRES;
            }
          }
        }
        if ( allFillBytesZero )
        {
          // sanity check, this means we have black on black, 
          for ( int i = 0; i < numSprites; ++i )
          {
            if ( startIndex + i < m_SpriteProject.Sprites.Count )
            {
              m_SpriteProject.Sprites[startIndex + i].Tile.CustomColor = 1;
            }
          }
        }

        ChangeColorSettingsDialog();
        ChangeColorPalette();
        OnPaletteChanged();
        RedrawPreviewLayer();

        editSpriteFrom.Text = "0";
        editSpriteCount.Text = numSprites.ToString();

        panelSprites.Invalidate();
        pictureEditor.Invalidate();
        Modified = false;

        saveSpriteProjectToolStripMenuItem.Enabled = true;
        closeCharsetProjectToolStripMenuItem.Enabled = true;
        EnableFileWatcher();
        return true;
      }

      // sprite project
      if ( OnlyImportFromProject )
      {
        // only import sprite data
        Formats.SpriteProject   sprites = new RetroDevStudio.Formats.SpriteProject();

        if ( !sprites.ReadFromBuffer( projectFile ) )
        {
          return false;
        }

        if ( AddUndo )
        {
          for ( int spriteIndex = startIndex; spriteIndex < sprites.TotalNumberOfSprites; ++spriteIndex )
          {
            DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), spriteIndex == startIndex );
          }
        }

        for ( int i = 0; i < sprites.TotalNumberOfSprites; ++i )
        {
          if ( startIndex + i >= m_SpriteProject.Sprites.Count )
          {
            break;
          }
          m_SpriteProject.Sprites[startIndex + i] = new SpriteProject.SpriteData( sprites.Sprites[i] );

          panelSprites.Items[startIndex + i].Image?.Dispose();
          panelSprites.Items[startIndex + i].Image = null;
          panelSprites.Items[startIndex + i].MemoryImage = m_SpriteProject.Sprites[startIndex + i].Tile.Image;
        }
        ChangeColorSettingsDialog();
        ChangeColorPalette();
        OnPaletteChanged();
        comboSprite.SelectedIndex = 0;
        panelSprites.Invalidate();
        pictureEditor.Invalidate();
        Modified = false;
        return true;
      }

      if ( AddUndo )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ), true );
        for ( int spriteIndex = startIndex; spriteIndex < m_SpriteProject.TotalNumberOfSprites; ++spriteIndex )
        {
          DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ) );
        }
      }

      m_IsSpriteProject = true;
      m_CurrentLayer = null;
      m_SpriteProject.SpriteLayers.Clear();
      listLayerSprites.Items.Clear();
      listLayers.Items.Clear();

      if ( !m_SpriteProject.ReadFromBuffer( projectFile ) )
      {
        return false;
      }
      AdjustSpriteSizes();

      btnChangeMode.Text = GR.EnumHelper.GetDescription( m_SpriteProject.Mode );

      ChangeColorSettingsDialog();
      ChangeColorPalette();

      editSpriteFrom.Text = m_SpriteProject.ExportStartIndex.ToString();
      editSpriteCount.Text = m_SpriteProject.ExportSpriteCount.ToString();
      if ( ( m_SpriteProject.ExportStartIndex != 0 )
      ||   ( ( m_SpriteProject.ExportSpriteCount != 256 )
      &&     ( m_SpriteProject.ExportSpriteCount != 0 ) ) )
      {
        comboExportRange.SelectedIndex = 2;
      }

      // re-add item (update tags)
      for ( int i = startIndex; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        panelSprites.Items[i].Image?.Dispose();
        panelSprites.Items[i].Image = null;
        panelSprites.Items[i].MemoryImage = m_SpriteProject.Sprites[i].Tile.Image;
      }
      RedrawEditor();
      panelSprites.Invalidate();
      pictureEditor.Invalidate();

      if ( m_SpriteProject.SpriteLayers.Count == 0 )
      {
        m_CurrentLayer = new RetroDevStudio.Formats.SpriteProject.Layer();
        m_CurrentLayer.Name = "Default";
        m_SpriteProject.SpriteLayers.Add( m_CurrentLayer );
      }
      else
      {
        m_CurrentLayer = m_SpriteProject.SpriteLayers[0];
      }
      comboLayerBGColor.SelectedIndex = m_CurrentLayer.BackgroundColor;

      AddAllLayers();
      if ( listLayers.Items.Count > 0 )
      {
        listLayers.SelectedIndices.Add( 0 );
      }
      OnPaletteChanged();
      _ColorSettingsDlg.ActivePalette = m_SpriteProject.Sprites[m_CurrentSprite].Tile.Colors.ActivePalette;

      Modified = false;

      if ( DocumentInfo.Element == null )
      {
        DocumentInfo.DocumentFilename = Filename;
      }

      saveSpriteProjectToolStripMenuItem.Enabled = true;
      closeCharsetProjectToolStripMenuItem.Enabled = true;
      comboSprite.SelectedIndex = 0;
      RedrawPreviewLayer();
      EnableFileWatcher();
      return true;
    }



    private void AddAllLayers()
    {
      foreach ( var layer in m_SpriteProject.SpriteLayers )
      {
        ArrangedItemEntry item = new ArrangedItemEntry( layer.Name );
        item.Tag = layer;
        listLayers.Items.Add( item );
      }
      listLayers.UpdateUI();

      if ( m_CurrentLayer != null )
      {
        int   spriteIndex = 0;
        foreach ( var sprite in m_CurrentLayer.Sprites )
        {
          ArrangedItemEntry item = new ArrangedItemEntry();

          item.Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
          item.Tag = sprite;
          listLayerSprites.Items.Add( item );

          ++spriteIndex;
        }
      }
    }



    public override bool LoadDocument()
    {
      if ( string.IsNullOrEmpty( DocumentInfo.DocumentFilename ) )
      {
        return false;
      }
      try
      {
        ImportSprites( DocumentInfo.FullPath, false, false, 0 );
      }
      catch ( System.IO.IOException ex )
      {
        Core.Notification.MessageBox( "Could not load file", "Could not load sprite project file " + DocumentInfo.FullPath + ".\r\n" + ex.Message );
        return false;
      }
      SetUnmodified();
      return true;
    }



    protected override bool QueryFilename( string PreviousFilename, out string Filename )
    {
      Filename = "";

      System.Windows.Forms.SaveFileDialog saveDlg = new System.Windows.Forms.SaveFileDialog();

      saveDlg.Title = "Save Sprite Project as";
      saveDlg.Filter = "Sprite Projects|*.spriteproject|All Files|*.*";
      saveDlg.FileName = GR.Path.GetFileName( PreviousFilename );
      if ( DocumentInfo.Project != null )
      {
        saveDlg.InitialDirectory = DocumentInfo.Project.Settings.BasePath;
      }
      if ( saveDlg.ShowDialog() != System.Windows.Forms.DialogResult.OK )
      {
        return false;
      }

      Filename = saveDlg.FileName;
      return true;
    }



    protected override bool PerformSave( string FullPath )
    {
      GR.Memory.ByteBuffer dataToSave = SaveToBuffer();

      return SaveDocumentData( FullPath, dataToSave );
    }



    private void closeCharsetProjectToolStripMenuItem_Click( object sender, EventArgs e )
    {
      if ( DocumentInfo.DocumentFilename == "" )
      {
        return;
      }
      if ( Modified )
      {
        var endButtons = MessageBoxButtons.YesNoCancel;
        if ( Core.ShuttingDown )
        {
          endButtons = MessageBoxButtons.YesNo;
        }
        DialogResult doSave = MessageBox.Show( "There are unsaved changes in your sprite set. Save now?", "Save changes?", endButtons );
        if ( doSave == DialogResult.Cancel )
        {
          return;
        }
        if ( doSave == DialogResult.Yes )
        {
          Save( SaveMethod.SAVE );
        }
      }
      Clear();
      DocumentInfo.DocumentFilename = "";
      Modified = false;
      panelSprites.Invalidate();
      pictureEditor.Invalidate();

      closeCharsetProjectToolStripMenuItem.Enabled = false;
      saveSpriteProjectToolStripMenuItem.Enabled = false;
    }



    private void saveCharsetProjectToolStripMenuItem_Click( object sender, EventArgs e )
    {
      Save( SaveMethod.SAVE );
    }



    public override GR.Memory.ByteBuffer SaveToBuffer()
    {
      GR.Memory.ByteBuffer projectFile = new GR.Memory.ByteBuffer();

      List<int> exportIndices = GetExportIndices();

      if ( m_IsSpriteProject )
      {
        projectFile = m_SpriteProject.SaveToBuffer();
      }
      else
      {
        for ( int i = 0; i < exportIndices.Count; ++i )
        {
          projectFile.Append( m_SpriteProject.Sprites[exportIndices[i]].Tile.Data );
          projectFile.AppendU8( (byte)m_SpriteProject.Sprites[exportIndices[i]].Tile.CustomColor );
        }
      }
      return projectFile;
    }



    private List<int> GetExportIndices()
    {
      List<int>     exportIndices = new List<int>();

      switch ( comboExportRange.SelectedIndex )
      {
        case 0:
          // all
          for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
          {
            exportIndices.Add( i );
          }
          break;
        case 1:
          // selection
          exportIndices = panelSprites.SelectedIndices;
          break;
        case 2:
          // rage
          {
            int     startIndex = GR.Convert.ToI32( editSpriteFrom.Text );
            int     numSprites = GR.Convert.ToI32( editSpriteCount.Text );

            if ( startIndex < 0 )
            {
              startIndex = 0;
            }
            if ( startIndex >= m_SpriteProject.TotalNumberOfSprites )
            {
              startIndex = m_SpriteProject.TotalNumberOfSprites - 1;
            }
            if ( numSprites < 0 )
            {
              numSprites = 1;
            }
            if ( startIndex + numSprites > m_SpriteProject.TotalNumberOfSprites )
            {
              numSprites = m_SpriteProject.TotalNumberOfSprites - startIndex;
            }
            for ( int i = 0; i < numSprites; ++i )
            {
              exportIndices.Add( startIndex + i );
            }
          }
          break;
      }
      return exportIndices;
    }



    private void btnPasteFromClipboard_Click( DecentForms.ControlBase Sender )
    {
      PasteFromClipboard();
      if ( m_ImportError.Length > 0 )
      {
        Core.Notification.MessageBox( "Error while converting", m_ImportError );
      }
    }



    private void PasteFromClipboard()
    {
      m_ImportError = "";
      IDataObject dataObj = Clipboard.GetDataObject();
      if ( dataObj == null )
      {
        Core.MessageBox( "No image on clipboard", "Cannot paste" );
        return;
      }

      var clipList = new ClipboardImageList();

      if ( clipList.GetFromClipboard() )
      {
        int pastePos = panelSprites.SelectedIndex;
        if ( pastePos == -1 )
        {
          pastePos = 0;
        }
        bool firstEntry = true;
        foreach ( var entry in clipList.Entries )
        {
          int indexGap =  entry.Index;
          pastePos += indexGap;

          if ( pastePos >= m_SpriteProject.Sprites.Count )
          {
            break;
          }

          DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, pastePos ), firstEntry );
          firstEntry = false;

          var targetTile = m_SpriteProject.Sprites[pastePos].Tile;

          if ( ( ( entry.Tile.Mode == GraphicTileMode.COMMODORE_HIRES )
          || ( entry.Tile.Mode == GraphicTileMode.COMMODORE_MULTICOLOR_SPRITES ) )
          && ( ( targetTile.Mode == GraphicTileMode.COMMODORE_HIRES )
          || ( targetTile.Mode == GraphicTileMode.COMMODORE_MULTICOLOR_SPRITES ) ) )
          {
            // can copy mode
            targetTile.Mode = entry.Tile.Mode;

            m_SpriteProject.Sprites[pastePos].Mode = Lookup.SpriteModeFromTileMode( targetTile.Mode );
          }

          if ( Lookup.HaveCustomSpriteColor( m_SpriteProject.Mode ) )
          {
            targetTile.CustomColor = entry.Tile.CustomColor;
          }
          else
          {
            targetTile.Colors.ActivePalette = entry.Tile.Colors.ActivePalette;
          }

          int copyWidth = Math.Min( m_SpriteWidth, entry.Tile.Width );
          int copyHeight = Math.Min( m_SpriteHeight, entry.Tile.Height );

          for ( int x = 0; x < copyWidth; ++x )
          {
            for ( int y = 0; y < copyHeight; ++y )
            {
              targetTile.SetPixel( x, y, entry.Tile.MapPixelColor( x, y, targetTile ) );
            }
          }

          RebuildSpriteImage( pastePos );
          panelSprites.InvalidateItemRect( pastePos );

          if ( pastePos == m_CurrentSprite )
          {
            _ColorSettingsDlg.CustomColor = m_SpriteProject.Sprites[pastePos].Tile.CustomColor;
            _ColorSettingsDlg.MultiColorEnabled = ( m_SpriteProject.Sprites[pastePos].Tile.Mode == GraphicTileMode.COMMODORE_MULTICOLOR_SPRITES );
            _ColorSettingsDlg.ActivePalette = m_SpriteProject.Sprites[pastePos].Tile.Colors.ActivePalette;
          }
        }
        pictureEditor.Invalidate();
        SetModified();
        return;
      }
      else if ( !Clipboard.ContainsImage() )
      {
        Core.MessageBox( "No image on clipboard", "Cannot paste" );
        return;
      }
      GR.Image.FastImage    imgClip = null;
      foreach ( string format in dataObj.GetFormats() )
      {
        if ( format == "DeviceIndependentBitmap" )
        {
          object dibData = dataObj.GetData( format );
          imgClip = GR.Image.FastImage.CreateImageFromHDIB( dibData );
          break;
        }
      }
      if ( imgClip == null )
      {
        Core.Notification.MessageBox( "No image on clipboard", "No image on clipboard" );
        return;
      }
      var mcSettings = new ColorSettings( m_SpriteProject.Colors );

      bool pasteAsBlock = false;

      var importType = Lookup.GraphicImportTypeFromMode( m_SpriteProject.Mode );

      if ( !Core.MainForm.ImportImage( "", imgClip, importType, mcSettings,
                                       Lookup.SpriteWidth( m_SpriteProject.Mode ), Lookup.SpriteHeight( m_SpriteProject.Mode ),
                                       out GR.Image.IImage mappedImage, out mcSettings, out pasteAsBlock, out importType ) )
      {
        imgClip.Dispose();
        m_ImportError = "";
        return;
      }

      if ( mcSettings.BackgroundColor != -1 )
      {
        m_SpriteProject.Colors.BackgroundColor = mcSettings.BackgroundColor;
      }
      if ( mcSettings.MultiColor1 != -1 )
      {
        m_SpriteProject.Colors.MultiColor1 = mcSettings.MultiColor1;
      }
      if ( mcSettings.MultiColor2 != -1 )
      {
        m_SpriteProject.Colors.MultiColor2 = mcSettings.MultiColor2;
      }

      bool firstUndoStep = true;

      if ( mcSettings.Palettes.Count > m_SpriteProject.Colors.Palettes.Count )
      {
        // a palette was imported!
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ), firstUndoStep );
        firstUndoStep = false;

        _ColorSettingsDlg.PalettesChanged();
        m_SpriteProject.Colors.Palettes.Add( mcSettings.Palettes[mcSettings.Palettes.Count - 1] );
      }

      int activePalette = mcSettings.ActivePalette;

      ChangeColorSettingsDialog();

      int spritesY = ( mappedImage.Height + m_SpriteHeight - 1 ) / m_SpriteHeight;
      int spritesX = ( mappedImage.Width + m_SpriteWidth - 1 ) / m_SpriteWidth;
      int spritesPerLine = panelSprites.ItemsPerLine;
      int currentTargetSprite = m_CurrentSprite;

      for ( int j = 0; j < spritesY; ++j )
      {
        for ( int i = 0; i < spritesX; ++i )
        {
          if ( pasteAsBlock )
          {
            int localX = ( m_CurrentSprite % spritesPerLine ) + i;
            int localY = m_CurrentSprite / spritesPerLine + j;
            if ( localX >= spritesPerLine )
            {
              continue;
            }
            if ( localY * spritesPerLine >= 256 )
            {
              break;
            }
            currentTargetSprite = localX + localY * spritesPerLine;
          }
          if ( currentTargetSprite >= m_SpriteProject.TotalNumberOfSprites )
          {
            // trying to paste too far
            break;
          }

          int copyWidth = mappedImage.Width - i * m_SpriteWidth;
          if ( copyWidth > m_SpriteWidth )
          {
            copyWidth = m_SpriteWidth;
          }
          int copyHeight = mappedImage.Height - j * m_SpriteHeight;
          if ( copyHeight > m_SpriteHeight )
          {
            copyHeight = m_SpriteHeight;
          }

          DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, currentTargetSprite ), firstUndoStep );
          firstUndoStep = false;

          GR.Image.FastImage imgSprite = mappedImage.GetImage( i * m_SpriteWidth, j * m_SpriteHeight, copyWidth, copyHeight ) as GR.Image.FastImage;

          m_ImportError = "";
          m_SpriteProject.Sprites[currentTargetSprite].Tile.Colors.ActivePalette = activePalette;
          m_SpriteProject.Sprites[currentTargetSprite].Tile.Colors.Palettes = m_SpriteProject.Colors.Palettes;
          ImportSprite( imgSprite, currentTargetSprite );
          imgSprite.Dispose();

          if ( !string.IsNullOrEmpty( m_ImportError ) )
          {
            Core.AddToOutput( $"Error importing sprite {currentTargetSprite}: {m_ImportError}\r\n" );
          }


          if ( currentTargetSprite == m_CurrentSprite )
          {
            CurrentSpriteModified();
            DoNotUpdateFromControls = true;

            _ColorSettingsDlg.CustomColor = m_SpriteProject.Sprites[currentTargetSprite].Tile.CustomColor;
            _ColorSettingsDlg.ActivePalette = m_SpriteProject.Sprites[currentTargetSprite].Tile.Colors.ActivePalette;
            DoNotUpdateFromControls = false;
          }
          RebuildSpriteImage( currentTargetSprite );

          panelSprites.InvalidateItemRect( currentTargetSprite );

          if ( !pasteAsBlock )
          {
            ++currentTargetSprite;
          }
        }
      }

      // update all palettes for all sprites
      for ( int i = 0; i < m_SpriteProject.Sprites.Count; ++i )
      {
        m_SpriteProject.Sprites[i].Tile.Colors.Palettes = m_SpriteProject.Colors.Palettes;
      }
      mappedImage.Dispose();
      imgClip.Dispose();
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void CopySpriteToClipboard()
    {
      // copy selected range/column (put custom data in clipboard)
      List<int>     selectedImages = panelSprites.SelectedIndices;
      if ( selectedImages.Count == 0 )
      {
        return;
      }

      var clipList = new ClipboardImageList();
      clipList.Mode = Lookup.GraphicTileModeFromSpriteProjectMode( m_SpriteProject.Mode );
      clipList.Colors = m_SpriteProject.Colors;
      clipList.ColumnBased = panelSprites.IsSelectionColumnBased;

      foreach ( int index in selectedImages )
      {
        var entry = new ClipboardImageList.Entry();
        var sprite = m_SpriteProject.Sprites[index];

        entry.Tile = sprite.Tile;
        entry.Index = index;

        clipList.Entries.Add( entry );
      }
      clipList.CopyToClipboard();
    }



    private void btnCopyToClipboard_Click( DecentForms.ControlBase Sender )
    {
      CopySpriteToClipboard();
    }



    public bool ImportSprite( GR.Image.FastImage Image, int SpriteIndex )
    {
      m_ImportError = "";
      if ( Image.PixelFormat != GR.Drawing.PixelFormat.Format8bppIndexed )
      {
        // invalid format
        m_ImportError = "Invalid image format, must be 8 bit index";
        return false;
      }

      // Match image data
      GR.Memory.ByteBuffer Buffer = new GR.Memory.ByteBuffer( m_SpriteProject.Sprites[SpriteIndex].Tile.Data );

      int   ChosenSpriteColor = -1;

      SpriteMode insertMode = SpriteMode.COMMODORE_24_X_21_HIRES;
      if ( m_SpriteProject.Mode == SpriteProject.SpriteProjectMode.MEGA65_64_X_21_HIRES_OR_MC )
      {
        insertMode = SpriteMode.MEGA65_64_X_21_16_HIRES;
      }

      if ( ( m_SpriteProject.Mode == SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC )
      || ( m_SpriteProject.Mode == SpriteProject.SpriteProjectMode.MEGA65_64_X_21_HIRES_OR_MC ) )
      {
        // determine single/multi color
        bool[]  usedColor = new bool[16];
        int     numColors = 0;
        bool    hasSinglePixel = false;
        bool    usedBackgroundColor = false;

        for ( int y = 0; y < Image.Height; ++y )
        {
          for ( int x = 0; x < Image.Width; ++x )
          {
            int     colorIndex = (int)Image.GetPixelData( x, y );
            if ( colorIndex >= 16 )
            {
              m_ImportError = $"Encountered color index >= 16 ({colorIndex}) at {x},{y}";
              return false;
            }
            if ( ( x % 2 ) == 0 )
            {
              if ( colorIndex != (int)Image.GetPixelData( x + 1, y ) )
              {
                // not a double pixel, must be single color then
                hasSinglePixel = true;
              }
            }

            if ( !usedColor[colorIndex] )
            {
              if ( colorIndex == m_SpriteProject.Colors.BackgroundColor )
              {
                usedBackgroundColor = true;
              }
              usedColor[colorIndex] = true;
              numColors++;
            }
          }
        }
        if ( ( hasSinglePixel )
        && ( numColors > 2 ) )
        {
          m_ImportError = "Has a single pixel, but more than two colors";
          return false;
        }
        if ( ( hasSinglePixel )
        && ( numColors == 2 )
        && ( !usedBackgroundColor ) )
        {
          m_ImportError = "Looks like single color, but doesn't use the set background color";
          return false;
        }
        if ( ( !hasSinglePixel )
        && ( numColors > 4 ) )
        {
          m_ImportError = "Uses more than 4 colors";
          return false;
        }
        if ( ( !hasSinglePixel )
        && ( numColors == 4 )
        && ( !usedBackgroundColor ) )
        {
          m_ImportError = "Uses 4 colors, but doesn't use the set background color";
          return false;
        }
        if ( ( hasSinglePixel )
        || ( ( numColors == 2 )
        && ( usedBackgroundColor ) ) )
        {
          // eligible for single color
          int usedFreeColor = -1;
          for ( int i = 0; i < 16; ++i )
          {
            if ( usedColor[i] )
            {
              if ( i != m_SpriteProject.Colors.BackgroundColor )
              {
                if ( usedFreeColor != -1 )
                {
                  m_ImportError = "Uses more than one free color";
                  return false;
                }
                usedFreeColor = i;
              }
            }
          }

          for ( int y = 0; y < Image.Height; ++y )
          {
            for ( int x = 0; x < Image.Width; ++x )
            {
              int ColorIndex = (int)Image.GetPixelData( x, y );

              int BitPattern = 0;

              if ( ColorIndex != m_SpriteProject.Colors.BackgroundColor )
              {
                BitPattern = 1;
              }

              // noch nicht verwendete Farbe
              if ( BitPattern == 1 )
              {
                ChosenSpriteColor = ColorIndex;
              }
              byte byteMask = (byte)( 255 - ( 1 << ( ( 7 - ( x % 8 ) ) ) ) );
              Buffer.SetU8At( y * m_SpriteWidth / 8 + x / 8, (byte)( ( Buffer.ByteAt( y * m_SpriteWidth / 8 + x / 8 ) & byteMask ) | ( BitPattern << ( ( 7 - ( x % 8 ) ) ) ) ) );
            }
          }
        }
        else
        {
          // multi color
          SetMulticolorMode( ref insertMode, true );
          int     usedMultiColors = 0;
          int     usedFreeColor = -1;
          for ( int i = 0; i < 16; ++i )
          {
            if ( usedColor[i] )
            {
              if ( ( i == m_SpriteProject.Colors.MultiColor1 )
              || ( i == m_SpriteProject.Colors.MultiColor2 )
              || ( i == m_SpriteProject.Colors.BackgroundColor ) )
              {
                ++usedMultiColors;
              }
              else
              {
                usedFreeColor = i;
              }
            }
          }
          if ( numColors - usedMultiColors > 1 )
          {
            // only one free color allowed
            m_ImportError = "Uses more than one free color";
            return false;
          }
          for ( int y = 0; y < Image.Height; ++y )
          {
            for ( int x = 0; x < Image.Width / 2; ++x )
            {
              int ColorIndex = (int)Image.GetPixelData( 2 * x, y );

              byte BitPattern = 0;

              if ( ColorIndex == m_SpriteProject.Colors.BackgroundColor )
              {
                BitPattern = 0x00;
              }
              else if ( ColorIndex == m_SpriteProject.Colors.MultiColor1 )
              {
                BitPattern = 0x01;
              }
              else if ( ColorIndex == m_SpriteProject.Colors.MultiColor2 )
              {
                BitPattern = 0x03;
              }
              else
              {
                // noch nicht verwendete Farbe
                ChosenSpriteColor = usedFreeColor;
                BitPattern = 0x02;
              }
              byte byteMask = (byte)( 255 - ( 3 << ( ( 3 - ( x % 4 ) ) * 2 ) ) );
              Buffer.SetU8At( y * m_SpriteWidth / 8 + x / 4, (byte)( ( Buffer.ByteAt( y * m_SpriteWidth / 8 + x / 4 ) & byteMask ) | ( BitPattern << ( ( 3 - ( x % 4 ) ) * 2 ) ) ) );
            }
          }
        }
        m_SpriteProject.Sprites[SpriteIndex].Mode = insertMode;
        m_SpriteProject.Sprites[SpriteIndex].Tile.Mode = Lookup.GraphicTileModeFromSpriteMode( insertMode );
        for ( int i = 0; i < Buffer.Length; ++i )
        {
          m_SpriteProject.Sprites[SpriteIndex].Tile.Data.SetU8At( i, Buffer.ByteAt( i ) );
        }
        if ( SpriteIndex == m_CurrentSprite )
        {
          ChangeColorSettingsDialog();
        }
      }
      else if ( Lookup.GraphicImportTypeFromMode( m_SpriteProject.Mode ) == GraphicType.SPRITES_16_COLORS )
      {
        ChosenSpriteColor = 0;
        insertMode = Lookup.SpriteModeFromSpriteProjectMode( m_SpriteProject.Mode );

        for ( int y = 0; y < Image.Height; ++y )
        {
          for ( int x = 0; x < Image.Width; ++x )
          {
            byte colorIndex = (byte)Image.GetPixelData( x, y );
            if ( colorIndex >= 16 )
            {
              m_ImportError = $"Encountered color index >= 16 ({colorIndex}) at {x},{y}";
              return false;
            }
            m_SpriteProject.Sprites[SpriteIndex].Tile.SetPixel( x, y, new ColorEntry( ColorType.CUSTOM_COLOR, colorIndex ) );
          }
        }
      }
      else
      {
        // 256 colors
        ChosenSpriteColor = 0;
        insertMode = Lookup.SpriteModeFromSpriteProjectMode( m_SpriteProject.Mode );

        for ( int y = 0; y < Image.Height; ++y )
        {
          for ( int x = 0; x < Image.Width; ++x )
          {
            byte colorIndex = (byte)Image.GetPixelData( x, y );
            m_SpriteProject.Sprites[SpriteIndex].Tile.SetPixel( x, y, new ColorEntry( ColorType.CUSTOM_COLOR, colorIndex ) );
          }
        }
      }
      m_SpriteProject.Sprites[SpriteIndex].Tile.CustomColor = (byte)ChosenSpriteColor;
      m_SpriteProject.Sprites[SpriteIndex].Mode = insertMode;
      RebuildSpriteImage( SpriteIndex );

      return true;
    }



    private void btnShiftLeft_Click( DecentForms.ControlBase Sender )
    {
      ShiftLeft();
    }



    private void ShiftLeft()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int y = 0; y < m_SpriteHeight; ++y )
        {
          var     tempColor = sprite.Tile.GetPixel( 0, y );
          for ( int x = 0; x < m_SpriteWidth - 1; ++x )
          {
            sprite.Tile.SetPixel( x, y, sprite.Tile.GetPixel( x + 1, y ) );
          }
          sprite.Tile.SetPixel( m_SpriteWidth - 1, y, tempColor );
        }
        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void btnShiftRight_Click( DecentForms.ControlBase Sender )
    {
      ShiftRight();
    }



    private void ShiftRight()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int y = 0; y < m_SpriteHeight; ++y )
        {
          var     tempColor = sprite.Tile.GetPixel( m_SpriteWidth - 1, y );
          for ( int x = 0; x < m_SpriteWidth - 1; ++x )
          {

            sprite.Tile.SetPixel( m_SpriteWidth - 1 - x, y, sprite.Tile.GetPixel( m_SpriteWidth - x - 2, y ) );
          }
          sprite.Tile.SetPixel( 0, y, tempColor );
        }
        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void btnShiftUp_Click( DecentForms.ControlBase Sender )
    {
      ShiftUp();
    }



    private void ShiftUp()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int x = 0; x < m_SpriteWidth; x += Lookup.PixelWidth( sprite.Tile.Mode ) )
        {
          var tempPixel = sprite.Tile.GetPixel( x, 0 );
          for ( int y = 0; y < m_SpriteHeight - 1; ++y )
          {
            sprite.Tile.SetPixel( x, y, sprite.Tile.GetPixel( x, y + 1 ) );
          }
          sprite.Tile.SetPixel( x, m_SpriteHeight - 1, tempPixel );
        }

        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void btnShiftDown_Click( DecentForms.ControlBase Sender )
    {
      ShiftDown();
    }



    private void ShiftDown()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int x = 0; x < m_SpriteWidth; x += Lookup.PixelWidth( sprite.Tile.Mode ) )
        {
          var   tempPixel = sprite.Tile.GetPixel( x, m_SpriteHeight - 1 );
          for ( int y = 0; y < m_SpriteHeight - 1; ++y )
          {
            sprite.Tile.SetPixel( x, m_SpriteHeight - 1 - y, sprite.Tile.GetPixel( x, m_SpriteHeight - 1 - y - 1 ) );
          }
          sprite.Tile.SetPixel( x, 0, tempPixel );
        }

        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void btnMirrorX_Click( DecentForms.ControlBase Sender )
    {
      MirrorX();
    }



    private void btnMirrorY_Click( DecentForms.ControlBase Sender )
    {
      MirrorY();
    }



    void pictureEditor_PostPaint( GR.Image.FastImage TargetBuffer )
    {
      if ( m_SpriteProject.ShowGrid )
      {
        if ( Lookup.SpriteHasMulticolorEnabled( m_SpriteProject.Sprites[m_CurrentSprite].Mode ) )
        {
          for ( int i = 0; i < m_SpriteWidth / 2; ++i )
          {
            for ( int j = 0; j < TargetBuffer.Height; ++j )
            {
              TargetBuffer.SetPixel( ( i * pictureEditor.ClientRectangle.Width / ( m_SpriteWidth / 2 ) ), j, 0xffffffff );
            }
          }
          for ( int i = 0; i < m_SpriteHeight; ++i )
          {
            for ( int j = 0; j < TargetBuffer.Width; ++j )
            {
              TargetBuffer.SetPixel( j, ( i * pictureEditor.ClientRectangle.Height / m_SpriteHeight ), 0xffffffff );
            }
          }
        }
        else
        {
          for ( int i = 0; i < m_SpriteWidth; ++i )
          {
            for ( int j = 0; j < TargetBuffer.Height; ++j )
            {
              TargetBuffer.SetPixel( i * pictureEditor.ClientRectangle.Width / m_SpriteWidth, j, 0xffffffff );
            }
          }
          for ( int i = 0; i < m_SpriteHeight; ++i )
          {
            for ( int j = 0; j < TargetBuffer.Width; ++j )
            {
              TargetBuffer.SetPixel( j, ( i * pictureEditor.ClientRectangle.Height / m_SpriteHeight ), 0xffffffff );
            }
          }
        }
      }
    }



    private void checkShowGrid_CheckedChanged( object sender, EventArgs e )
    {
      m_SpriteProject.ShowGrid = checkShowGrid.Checked;
      pictureEditor.Invalidate();
    }



    private void btnInvert_Click( DecentForms.ControlBase Sender )
    {
      Invert();
    }



    private void Invert()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        for ( int i = 0; i < sprite.Tile.Data.Length; ++i )
        {
          byte value = (byte)( ~sprite.Tile.Data.ByteAt( i ) );
          sprite.Tile.Data.SetU8At( i, value );
        }
        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void btnRotateLeft_Click( DecentForms.ControlBase Sender )
    {
      RotateLeft();
    }



    private void RotateLeft()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        int     side = Math.Min( m_SpriteHeight, m_SpriteWidth );

        var resultTile = new GraphicTile( sprite.Tile );

        for ( int i = 0; i < side; ++i )
        {
          for ( int j = 0; j < side; ++j )
          {
            int sourceX = i;
            int sourceY = j;
            int targetX = j;
            int targetY = side - 1 - i;

            var sourceColor = sprite.Tile.GetPixel( sourceX, sourceY );
            resultTile.SetPixel( targetX, targetY, sourceColor );
          }
        }
        // need to black out unrotated parts
        if ( side < m_SpriteWidth )
        {
          for ( int i = side; i < m_SpriteWidth; ++i )
          {
            for ( int j = 0; j < m_SpriteHeight; ++j )
            {
              resultTile.SetPixel( i, j, new ColorEntry( ColorType.BACKGROUND, 0 ) );
            }
          }
        }
        if ( side < m_SpriteHeight )
        {
          for ( int i = 0; i < m_SpriteWidth; ++i )
          {
            for ( int j = side; j < m_SpriteHeight; ++j )
            {
              resultTile.SetPixel( i, j, new ColorEntry( ColorType.BACKGROUND, 0 ) );
            }
          }
        }
        sprite.Tile.Data = resultTile.Data;
        SpriteChanged( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void btnRotateRight_Click( DecentForms.ControlBase Sender )
    {
      RotateRight();
    }



    private void RotateRight()
    {
      var selectedSprites = panelSprites.SelectedIndices;

      bool firstEntry = true;
      foreach ( var spriteIndex in selectedSprites )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        int     side = Math.Min( m_SpriteHeight, m_SpriteWidth );

        var resultTile = new GraphicTile( sprite.Tile );

        for ( int i = 0; i < side; ++i )
        {
          for ( int j = 0; j < side; ++j )
          {
            int sourceX = i;
            int sourceY = j;
            int targetX = side - 1 - j;
            int targetY = i;

            var   sourceColor = sprite.Tile.GetPixel( sourceX, sourceY );
            resultTile.SetPixel( targetX, targetY, sourceColor );
          }
        }
        // need to black out unrotated parts
        if ( side < m_SpriteWidth )
        {
          for ( int i = side; i < m_SpriteWidth; ++i )
          {
            for ( int j = 0; j < m_SpriteHeight; ++j )
            {
              resultTile.SetPixel( i, j, new ColorEntry( ColorType.BACKGROUND, 0 ) );
            }
          }
        }
        if ( side < m_SpriteHeight )
        {
          for ( int i = 0; i < m_SpriteWidth; ++i )
          {
            for ( int j = side; j < m_SpriteHeight; ++j )
            {
              resultTile.SetPixel( i, j, new ColorEntry( ColorType.BACKGROUND, 0 ) );
            }
          }
        }
        sprite.Tile.Data = resultTile.Data;
        SpriteChanged( spriteIndex );
      }
      pictureEditor.Invalidate();
      Modified = true;
    }



    private void comboSprite_DrawItem( object sender, DrawItemEventArgs e )
    {
      e.DrawBackground();
      if ( e.Index == -1 )
      {
        return;
      }
      System.Drawing.RectangleF textRect = new System.Drawing.RectangleF( e.Bounds.Left, e.Bounds.Top + 10, e.Bounds.Width, e.Bounds.Height );
      System.Drawing.Brush textBrush = new System.Drawing.SolidBrush( e.ForeColor );
      e.Graphics.DrawString( e.Index.ToString(), e.Font, textBrush, textRect );

      GR.Image.FastImage    fastImage = new GR.Image.FastImage( m_SpriteWidth, m_SpriteHeight, GR.Drawing.PixelFormat.Format32bppRgb );
      GR.Image.MemoryImage  memImage = new GR.Image.MemoryImage( m_SpriteWidth, m_SpriteHeight, GR.Drawing.PixelFormat.Format32bppRgb );

      DrawSpriteImage( memImage, 0, 0,
                       m_SpriteProject.Sprites[e.Index].Tile.Data,
                       m_SpriteProject.Sprites[e.Index].Tile.Colors.Palette,
                       m_SpriteProject.Sprites[e.Index].Tile.Width, m_SpriteProject.Sprites[e.Index].Tile.Height,
                       comboLayerColor.SelectedIndex,
                       m_SpriteProject.Sprites[e.Index].Mode,
                       m_SpriteProject.Colors.BackgroundColor,
                       m_SpriteProject.Colors.MultiColor1, m_SpriteProject.Colors.MultiColor2,
                       false, false, false, m_SpriteProject.Sprites[e.Index].Tile.Colors.PaletteOffset );
      fastImage.DrawImage( memImage, 0, 0 );
      System.Drawing.Rectangle drawRect = new System.Drawing.Rectangle( e.Bounds.Location, e.Bounds.Size );
      drawRect.X += 20;
      drawRect.Width = 48;
      drawRect.Height = 42;
      fastImage.DrawToHDC( e.Graphics.GetHdc(), drawRect );
      e.Graphics.ReleaseHdc();
      fastImage.Dispose();
    }



    private void comboLayerColor_SelectedIndexChanged( object sender, EventArgs e )
    {
      comboSprite.Invalidate();

      if ( listLayerSprites.SelectedIndices.Count > 0 )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

        if ( sprite.Color != comboLayerColor.SelectedIndex )
        {
          sprite.Color = comboLayerColor.SelectedIndex;
          _ColorSettingsDlg?.ColorChanged( ColorType.CUSTOM_COLOR, sprite.Color );
          if ( _ShowPreviewAsOverlay )
          {
            RedrawEditor();
          }
          RedrawPreviewLayer();
          SetModified();
        }
      }
    }



    private void btnAdd_Click( object sender, EventArgs e )
    {
    }



    private void RedrawPreviewLayer()
    {
      if ( m_CurrentLayer != null )
      {
        layerPreview.DisplayPage.Box( 0, 0, layerPreview.Width, layerPreview.Height, m_SpriteProject.Colors.Palette.ColorValues[m_CurrentLayer.BackgroundColor] );
        foreach ( Formats.SpriteProject.LayerSprite sprite in m_CurrentLayer.Sprites )
        {
          DrawSpriteImage( layerPreview.DisplayPage,
                           sprite.X, sprite.Y,
                           m_SpriteProject.Sprites[sprite.Index].Tile.Data,
                           m_SpriteProject.Sprites[sprite.Index].Tile.Colors.Palette,
                           m_SpriteProject.Sprites[sprite.Index].Tile.Width, m_SpriteProject.Sprites[sprite.Index].Tile.Height,
                           sprite.Color,
                           m_SpriteProject.Sprites[sprite.Index].Mode,
                           m_SpriteProject.Colors.BackgroundColor,
                           m_SpriteProject.Colors.MultiColor1,
                           m_SpriteProject.Colors.MultiColor2,
                           sprite.ExpandX, sprite.ExpandY, true,
                           m_SpriteProject.Sprites[sprite.Index].Tile.Colors.PaletteOffset );
        }
      }
      else
      {
        layerPreview.DisplayPage.Box( 0, 0, layerPreview.Width, layerPreview.Height, 0 );
      }
      layerPreview.Invalidate();
    }



    private void btnDelete_Click( object sender, EventArgs e )
    {
      if ( listLayerSprites.SelectedIndices.Count == 0 )
      {
        return;
      }
      Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

      m_CurrentLayer.Sprites.Remove( sprite );
      listLayerSprites.Items.Remove( listLayerSprites.SelectedItems[0] );
      RedrawPreviewLayer();
      SetModified();
    }



    private void btnUp_Click( object sender, EventArgs e )
    {
      if ( ( listLayerSprites.SelectedIndices.Count > 0 )
      && ( listLayerSprites.SelectedIndices[0] > 0 ) )
      {
        int insertIndex = listLayerSprites.SelectedIndices[0] - 1;

        Formats.SpriteProject.LayerSprite sprite1 = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;
        Formats.SpriteProject.LayerSprite sprite2 = (Formats.SpriteProject.LayerSprite)listLayerSprites.Items[insertIndex].Tag;

        m_CurrentLayer.Sprites.Remove( sprite1 );
        m_CurrentLayer.Sprites.Insert( insertIndex, sprite1 );

        ArrangedItemEntry itemToSwap = listLayerSprites.SelectedItems[0];
        listLayerSprites.Items.Remove( itemToSwap );
        listLayerSprites.Items.Insert( insertIndex, itemToSwap );
        itemToSwap.Selected = true;
        RedrawPreviewLayer();
        SetModified();
      }
    }



    private void btnDown_Click( object sender, EventArgs e )
    {
      if ( ( listLayerSprites.SelectedIndices.Count > 0 )
      && ( listLayerSprites.SelectedIndices[0] + 1 < listLayerSprites.Items.Count ) )
      {
        int insertIndex = listLayerSprites.SelectedIndices[0] + 1;

        Formats.SpriteProject.LayerSprite sprite1 = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;
        Formats.SpriteProject.LayerSprite sprite2 = (Formats.SpriteProject.LayerSprite)listLayerSprites.Items[insertIndex].Tag;

        m_CurrentLayer.Sprites.Remove( sprite1 );
        m_CurrentLayer.Sprites.Insert( insertIndex, sprite1 );

        ArrangedItemEntry itemToSwap = listLayerSprites.SelectedItems[0];
        listLayerSprites.Items.Remove( itemToSwap );
        listLayerSprites.Items.Insert( insertIndex, itemToSwap );
        itemToSwap.Selected = true;
        RedrawPreviewLayer();
        SetModified();
      }

    }



    private void comboSprite_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( DoNotUpdateFromControls )
      {
        return;
      }
      if ( listLayerSprites.SelectedIndices.Count > 0 )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

        if ( sprite.Index != comboSprite.SelectedIndex )
        {
          sprite.Index = comboSprite.SelectedIndex;
          listLayerSprites.SelectedItems[0].Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
          RedrawPreviewLayer();
          SetModified();
        }
      }
    }



    private void editLayerX_TextChanged( object sender, EventArgs e )
    {
      if ( listLayerSprites.SelectedIndices.Count > 0 )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

        int newPos = GR.Convert.ToI32( editLayerX.Text );
        if ( sprite.X != newPos )
        {
          sprite.X = newPos;
          listLayerSprites.SelectedItems[0].Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
          if ( IsSpriteChangeTriggeringARedraw( sprite.Index ) )
          {
            RedrawEditor();
          }
          RedrawPreviewLayer();
          SetModified();
        }
      }
    }



    private void editLayerY_TextChanged( object sender, EventArgs e )
    {
      if ( listLayerSprites.SelectedIndices.Count > 0 )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

        int newPos = GR.Convert.ToI32( editLayerY.Text );
        if ( sprite.Y != newPos )
        {
          sprite.Y = newPos;
          listLayerSprites.SelectedItems[0].Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
          if ( IsSpriteChangeTriggeringARedraw( sprite.Index ) )
          {
            RedrawEditor();
          }
          RedrawPreviewLayer();
          SetModified();
        }
      }
    }



    private void comboLayerBGColor_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_CurrentLayer == null )
      {
        return;
      }

      if ( comboLayerBGColor.SelectedIndex != m_CurrentLayer.BackgroundColor )
      {
        m_CurrentLayer.BackgroundColor = comboLayerBGColor.SelectedIndex;
        RedrawPreviewLayer();
        SetModified();
      }
    }



    private void btnDeleteSprite_Click( DecentForms.ControlBase Sender )
    {
      if ( panelSprites.SelectedIndex == -1 )
      {
        return;
      }

      for ( int i = 0; i < m_SpriteProject.Sprites.Count; ++i )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ), i == 0 );
      }

      List<int>     selectedSprites = panelSprites.SelectedIndices;

      int     firstSelectedIndex = 0;
      if ( selectedSprites.Count > 0 )
      {
        firstSelectedIndex = selectedSprites[0];
      }

      selectedSprites.Reverse();

      foreach ( var index in selectedSprites )
      {
        int indexToRemove = index;

        m_SpriteProject.Sprites.RemoveAt( indexToRemove );
        panelSprites.Items.RemoveAt( indexToRemove );

        // add empty sprite in back
        m_SpriteProject.Sprites.Add( new SpriteProject.SpriteData( m_SpriteProject.Colors ) );
        panelSprites.Items.Add( ( m_SpriteProject.Sprites.Count - 1 ).ToString(), m_SpriteProject.Sprites[m_SpriteProject.Sprites.Count - 1].Tile.Image );
      }
      if ( firstSelectedIndex < panelSprites.Items.Count )
      {
        panelSprites.SelectedIndex = firstSelectedIndex;
      }
      else
      {
        panelSprites.SelectedIndex = 0;
      }
      panelSprites_SelectedIndexChanged( null, null );

      SetModified();
    }



    private void editDataExport_KeyPress( object sender, KeyPressEventArgs e )
    {
      if ( ( System.Windows.Forms.Control.ModifierKeys == Keys.Control )
      && ( e.KeyChar == 1 ) )
      {
        editDataExport.SelectAll();
        e.Handled = true;
      }
    }



    private ArrangedItemEntry listLayerSprites_AddingItem( object sender )
    {
      Formats.SpriteProject.LayerSprite sprite = new Formats.SpriteProject.LayerSprite();
      sprite.X = GR.Convert.ToI32( editLayerX.Text );
      sprite.Y = GR.Convert.ToI32( editLayerY.Text );
      sprite.Index = comboSprite.SelectedIndex;
      sprite.Color = comboLayerColor.SelectedIndex;
      sprite.ExpandX = checkExpandX.Checked;
      sprite.ExpandY = checkExpandY.Checked;

      m_CurrentLayer.Sprites.Add( sprite );

      ArrangedItemEntry item = new ArrangedItemEntry();
      item.Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
      item.Tag = sprite;

      return item;
    }



    private void listLayerSprites_ItemMoved( object sender, ArrangedItemEntry Item, int originalIndex )
    {
      m_CurrentLayer.Sprites.Clear();
      foreach ( ArrangedItemEntry item in listLayerSprites.Items )
      {
        var sprite = (Formats.SpriteProject.LayerSprite)item.Tag;

        m_CurrentLayer.Sprites.Add( sprite );
      }
      SetModified();
      if ( _ShowPreviewAsOverlay )
      {
        RedrawEditor();
      }
      RedrawPreviewLayer();
    }



    private void listLayerSprites_ItemRemoved( object sender, ArrangedItemEntry Item )
    {
      m_CurrentLayer.Sprites.Clear();
      foreach ( ArrangedItemEntry item in listLayerSprites.Items )
      {
        var sprite = (Formats.SpriteProject.LayerSprite)item.Tag;

        m_CurrentLayer.Sprites.Add( sprite );
      }
      SetModified();
      if ( _ShowPreviewAsOverlay )
      {
        RedrawEditor();
      }
      RedrawPreviewLayer();
    }



    private void listLayerSprites_SelectedIndexChanged( object sender, ArrangedItemEntry Item )
    {
      if ( Item != null )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)Item.Tag;
        editLayerX.Text = sprite.X.ToString();
        editLayerY.Text = sprite.Y.ToString();
        comboLayerColor.SelectedIndex = sprite.Color;
        comboSprite.SelectedIndex = sprite.Index;
        checkExpandX.Checked = sprite.ExpandX;
        checkExpandY.Checked = sprite.ExpandY;

        SelectSprite( sprite.Index );
      }
    }



    private void listLayers_ItemAdded( object sender, ArrangedItemEntry Item )
    {
      m_CurrentLayer = (Formats.SpriteProject.Layer)Item.Tag;
      SetModified();
      RedrawPreviewLayer();
    }



    private void listLayerSprites_ItemAdded( object sender, ArrangedItemEntry Item )
    {
      var sprite = (Formats.SpriteProject.LayerSprite)Item.Tag;
      SetModified();
      if ( _ShowPreviewAsOverlay )
      {
        RedrawEditor();
      }
      RedrawPreviewLayer();
    }



    private ArrangedItemEntry listLayers_AddingItem( object sender )
    {
      DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetAddLayer( this, m_SpriteProject, m_SpriteProject.SpriteLayers.Count ) );

      Formats.SpriteProject.Layer   layer = new RetroDevStudio.Formats.SpriteProject.Layer();

      layer.Name = editLayerName.Text;

      var item = new ArrangedItemEntry( editLayerName.Text );
      item.Tag = layer;

      m_SpriteProject.SpriteLayers.Add( layer );

      return item;
    }



    private void listLayers_SelectedIndexChanged( object sender, ArrangedItemEntry Item )
    {
      int   curSelectedSpriteIndex = listLayerSprites.SelectedIndex;
      listLayerSprites.Items.Clear();
      if ( Item == null )
      {
        m_CurrentLayer = null;
        editLayerName.Text = "";
        editLayerDelay.Text = "";
        RedrawPreviewLayer();
        RedrawEditor();
        return;
      }
      m_CurrentLayer = (Formats.SpriteProject.Layer)Item.Tag;
      if ( editLayerName.Text != m_CurrentLayer.Name )
      {
        editLayerName.Text = m_CurrentLayer.Name;
      }
      string  delayText = m_CurrentLayer.DelayMS.ToString();
      if ( editLayerDelay.Text != delayText )
      {
        editLayerDelay.Text = delayText;
      }

      comboLayerBGColor.SelectedIndex = m_CurrentLayer.BackgroundColor;

      int   spriteIndex = 0;
      foreach ( var sprite in m_CurrentLayer.Sprites )
      {
        var item = new ArrangedItemEntry();

        item.Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
        item.Tag = sprite;
        listLayerSprites.Items.Add( item );

        if ( spriteIndex == curSelectedSpriteIndex )
        {
          listLayerSprites.SelectedIndex = spriteIndex;
        }
        ++spriteIndex;
      }
      if ( ( listLayerSprites.SelectedIndex == -1 )
      && ( listLayerSprites.Items.Count > 0 ) )
      {
        listLayerSprites.SelectedIndex = 0;
      }
      RedrawEditor();
      RedrawPreviewLayer();
    }



    private void listLayers_ItemRemoved( object sender, ArrangedItemEntry Item )
    {
      int   removedLayerIndex = m_SpriteProject.SpriteLayers.IndexOf( (Formats.SpriteProject.Layer)Item.Tag );
      if ( removedLayerIndex >= 0 )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetRemoveLayer( this, m_SpriteProject, removedLayerIndex ) );
      }

      m_SpriteProject.SpriteLayers.Clear();
      foreach ( ArrangedItemEntry item in listLayers.Items )
      {
        var layer = (Formats.SpriteProject.Layer)item.Tag;

        m_SpriteProject.SpriteLayers.Add( layer );
      }
      SetModified();
      if ( m_CurrentLayer == (Formats.SpriteProject.Layer)Item.Tag )
      {
        m_CurrentLayer = null;
        RedrawPreviewLayer();
      }
    }



    private void editLayerName_TextChanged( object sender, EventArgs e )
    {
      if ( m_CurrentLayer != null )
      {
        if ( m_CurrentLayer.Name != editLayerName.Text )
        {
          m_CurrentLayer.Name = editLayerName.Text;
          listLayers.SelectedItems[0].Text = m_CurrentLayer.Name;
        }
      }
    }



    private void listLayers_ItemMoved( object sender, ArrangedItemEntry Item, int originalIndex )
    {
      m_SpriteProject.SpriteLayers.Clear();
      foreach ( ArrangedItemEntry item in listLayers.Items )
      {
        var layer = (Formats.SpriteProject.Layer)item.Tag;

        m_SpriteProject.SpriteLayers.Add( layer );
      }
      if ( _ShowPreviewAsOverlay )
      {
        RedrawEditor();
      }
      SetModified();
    }



    private void comboExportRange_SelectedIndexChanged( object sender, EventArgs e )
    {
      labelCharactersFrom.Enabled = ( comboExportRange.SelectedIndex == 2 );
      editSpriteFrom.Enabled = ( comboExportRange.SelectedIndex == 2 );
      labelCharactersTo.Enabled = ( comboExportRange.SelectedIndex == 2 );
      editSpriteCount.Enabled = ( comboExportRange.SelectedIndex == 2 );
    }



    private void editSpriteFrom_TextChanged( object sender, EventArgs e )
    {
      int   newStart = GR.Convert.ToI32( editSpriteFrom.Text );

      if ( m_SpriteProject.ExportStartIndex != newStart )
      {
        m_SpriteProject.ExportStartIndex = newStart;
        SetModified();
      }
    }



    private void editSpriteCount_TextChanged( object sender, EventArgs e )
    {
      int   newCount = GR.Convert.ToI32( editSpriteCount.Text );

      if ( m_SpriteProject.ExportSpriteCount != newCount )
      {
        m_SpriteProject.ExportSpriteCount = newCount;
        SetModified();
      }
    }



    public void SpriteChanged( int SpriteIndex )
    {
      RebuildSpriteImage( SpriteIndex );
      panelSprites.Items[SpriteIndex].MemoryImage = m_SpriteProject.Sprites[SpriteIndex].Tile.Image;
      if ( IsSpriteChangeTriggeringARedraw( SpriteIndex ) )
      {
        RedrawEditor();
      }
      panelSprites.InvalidateItemRect( SpriteIndex );
      if ( m_CurrentSprite == SpriteIndex )
      {
        // can only do those once a list of undo steps has been completely finished undoing
        DoNotUpdateFromControls = true;

        if ( ( m_SpriteProject.Sprites[SpriteIndex].Mode == SpriteMode.COMMODORE_24_X_21_MULTICOLOR ) != _ColorSettingsDlg.MultiColorEnabled )
        {
          _ColorSettingsDlg.MultiColorEnabled = ( m_SpriteProject.Sprites[SpriteIndex].Mode == SpriteMode.COMMODORE_24_X_21_MULTICOLOR );
        }
        if ( Lookup.HaveCustomSpriteColor( m_SpriteProject.Mode ) )
        {
          if ( m_SpriteProject.Sprites[SpriteIndex].Tile.CustomColor != _ColorSettingsDlg.CustomColor )
          {
            _ColorSettingsDlg.CustomColor = m_SpriteProject.Sprites[SpriteIndex].Tile.CustomColor;
          }
        }
        if ( m_SpriteProject.Sprites[SpriteIndex].Tile.Colors.ActivePalette != _ColorSettingsDlg.ActivePalette )
        {
          _ColorSettingsDlg.ActivePalette = m_SpriteProject.Sprites[SpriteIndex].Tile.Colors.ActivePalette;
        }
        DoNotUpdateFromControls = false;
      }
      if ( comboSprite.SelectedIndex == SpriteIndex )
      {
        comboSprite.Invalidate();
      }
      CurrentSpriteModified();
      SetModified();
    }



    private bool IsSpriteChangeTriggeringARedraw( int spriteIndex )
    {
      if ( ( m_CurrentSprite == spriteIndex )
      || ( ( _ShowPreviewAsOverlay )
      && ( m_CurrentLayer != null )
      && ( m_CurrentLayer.Sprites.Any( lsp => lsp.Index == spriteIndex ) ) ) )
      {
        return true;
      }
      return false;
    }



    public void ColorsChanged()
    {
      btnChangeMode.Text = GR.EnumHelper.GetDescription( m_SpriteProject.Mode );
      AdjustSpriteSizes();
      OnPaletteChanged();

      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        int   activePal = m_SpriteProject.Sprites[i].Tile.Colors.ActivePalette;
        m_SpriteProject.Sprites[i].Tile.Colors.Palettes = m_SpriteProject.Colors.Palettes;
        m_SpriteProject.Sprites[i].Tile.Colors.ActivePalette = activePal;

        RebuildSpriteImage( i );

        if ( i == m_CurrentSprite )
        {
          _ColorSettingsDlg.ActivePalette = activePal;
        }
      }
      pictureEditor.Invalidate();
      panelSprites.Invalidate();
      ChangeColorSettingsDialog();
      ChangeColorPalette();

      SetModified();
    }



    public void LayersChanged()
    {
      int   currentLayer = m_SpriteProject.SpriteLayers.IndexOf( m_CurrentLayer );

      listLayerSprites.Items.Clear();
      listLayers.Items.Clear();

      AddAllLayers();
      RedrawPreviewLayer();
    }



    private bool listLayerSprites_MovingItem( object sender, ArrangedItemEntry Item, int originalIndex )
    {
      return true;
    }



    private bool listLayers_MovingItem( object sender, ArrangedItemEntry Item, int originalIndex )
    {
      DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetExchangeLayer( this, m_SpriteProject, Item.Index, originalIndex ) );

      return true;
    }



    private void checkExpandX_CheckedChanged( object sender, EventArgs e )
    {
      if ( listLayerSprites.SelectedIndices.Count > 0 )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

        if ( sprite.ExpandX != checkExpandX.Checked )
        {
          sprite.ExpandX = checkExpandX.Checked;
          if ( _ShowPreviewAsOverlay )
          {
            RedrawEditor();
          }
          RedrawPreviewLayer();
          SetModified();
        }
      }
    }



    private void checkExpandY_CheckedChanged( object sender, EventArgs e )
    {
      if ( listLayerSprites.SelectedIndices.Count > 0 )
      {
        Formats.SpriteProject.LayerSprite sprite = (Formats.SpriteProject.LayerSprite)listLayerSprites.SelectedItems[0].Tag;

        if ( sprite.ExpandY != checkExpandY.Checked )
        {
          sprite.ExpandY = checkExpandY.Checked;
          if ( _ShowPreviewAsOverlay )
          {
            RedrawEditor();
          }
          RedrawPreviewLayer();
          SetModified();
        }
      }
    }



    private void editLayerX_KeyPress( object sender, KeyPressEventArgs e )
    {
      if ( ( char.IsDigit( e.KeyChar ) )
      || ( (Keys)e.KeyChar == Keys.Back )
      || ( ( e.KeyChar == '-' )
      && ( editLayerX.SelectionStart == 0 ) ) )
      {
        // ok
      }
      else
      {
        e.Handled = true;
      }
    }



    private void editLayerY_KeyPress( object sender, KeyPressEventArgs e )
    {
      if ( ( char.IsDigit( e.KeyChar ) )
      || ( (Keys)e.KeyChar == Keys.Back )
      || ( ( e.KeyChar == '-' )
      && ( editLayerY.SelectionStart == 0 ) ) )
      {
        // ok
      }
      else
      {
        e.Handled = true;
      }

    }



    public void ReplaceSpriteColors( ColorType Color1, ColorType Color2 )
    {
      foreach ( var spriteIndex in panelSprites.SelectedIndices )
      {
        ReplaceSpriteColors( m_SpriteProject.Sprites[spriteIndex], Color1, Color2 );
      }
    }



    private void ReplaceSpriteColors( SpriteProject.SpriteData Sprite, ColorType Color1, ColorType Color2 )
    {
      if ( Sprite == null )
      {
        Debug.Log( "ReplaceSpriteColors invalid sprite passed" );
        return;
      }
      for ( int y = 0; y < m_SpriteHeight; ++y )
      {
        for ( int x = 0; x < m_SpriteWidth; x += Lookup.PixelWidth( Sprite.Tile.Mode ) )
        {
          ColorType color = Sprite.Tile.GetPixel( x, y ).Type;
          if ( color == Color1 )
          {
            Sprite.Tile.SetPixel( x, y, new ColorEntry( Color2, 0 ) );
          }
          else if ( color == Color2 )
          {
            Sprite.Tile.SetPixel( x, y, new ColorEntry( Color1, 0 ) );
          }
        }
      }
    }



    public void ImportFromData( ByteBuffer SpriteData, int startIndex )
    {
      if ( SpriteData == null )
      {
        return;
      }
      int numBytesPerSprite = Lookup.NumBytesOfSingleSprite( m_SpriteProject.Mode );
      int numBytesPerSpritePadded = Lookup.NumPaddedBytesOfSingleSprite( m_SpriteProject.Mode );

      int numSprites = (int)SpriteData.Length / numBytesPerSprite;
      numSprites = Math.Min( numSprites, m_SpriteProject.TotalNumberOfSprites );
      for ( int i = 0; i < numSprites; ++i )
      {
        if ( startIndex + i >= m_SpriteProject.Sprites.Count )
        {
          break;
        }

        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, startIndex + i ), i == 0 );

        SpriteData.CopyTo( m_SpriteProject.Sprites[startIndex + i].Tile.Data, i * numBytesPerSpritePadded, numBytesPerSprite );
        if ( m_SpriteProject.Mode == SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC )
        {
          m_SpriteProject.Sprites[startIndex + i].Tile.CustomColor = (byte)( SpriteData.ByteAt( i * numBytesPerSpritePadded + numBytesPerSprite ) & 0xf );
        }
        else
        {
          m_SpriteProject.Sprites[startIndex + i].Tile.CustomColor = 1;
        }
        RebuildSpriteImage( startIndex + i );
      }

      editSpriteFrom.Text = "0";
      editSpriteCount.Text = numSprites.ToString();

      panelSprites.Invalidate();
      pictureEditor.Invalidate();
      Modified = false;

      saveSpriteProjectToolStripMenuItem.Enabled = true;
      closeCharsetProjectToolStripMenuItem.Enabled = true;
    }



    public override bool ApplyFunction( Function Function )
    {
      if ( !pictureEditor.Focused )
      {
        return false;
      }
      switch ( Function )
      {
        case Function.GRAPHIC_ELEMENT_MIRROR_H:
          MirrorX();
          return true;
        case Function.GRAPHIC_ELEMENT_MIRROR_V:
          MirrorY();
          return true;
        case Function.GRAPHIC_ELEMENT_SHIFT_D:
          ShiftDown();
          return true;
        case Function.GRAPHIC_ELEMENT_SHIFT_U:
          ShiftUp();
          return true;
        case Function.GRAPHIC_ELEMENT_SHIFT_L:
          ShiftLeft();
          return true;
        case Function.GRAPHIC_ELEMENT_SHIFT_R:
          ShiftRight();
          return true;
        case Function.GRAPHIC_ELEMENT_ROTATE_L:
          RotateLeft();
          return true;
        case Function.GRAPHIC_ELEMENT_ROTATE_R:
          RotateRight();
          return true;
        case Function.GRAPHIC_ELEMENT_INVERT:
          Invert();
          return true;
        case Function.GRAPHIC_ELEMENT_PREVIOUS:
          Previous();
          return true;
        case Function.GRAPHIC_ELEMENT_NEXT:
          Next();
          return true;
        case Function.GRAPHIC_ELEMENT_CUSTOM_COLOR:
          CustomColor();
          return true;
        case Function.GRAPHIC_ELEMENT_MULTI_COLOR_1:
          MultiColor1();
          return true;
        case Function.GRAPHIC_ELEMENT_MULTI_COLOR_2:
          MultiColor2();
          return true;
        case Function.GRAPHIC_ELEMENT_BACKGROUND_COLOR:
          BackgroundColor();
          return true;
      }
      return base.ApplyFunction( Function );
    }



    private void MultiColor2()
    {
      _ColorPalette.SelectedColor = new ColorEntry( ColorType.MULTICOLOR_2 );
    }



    private void BackgroundColor()
    {
      _ColorPalette.SelectedColor = new ColorEntry( ColorType.BACKGROUND );
    }



    private void MultiColor1()
    {
      _ColorPalette.SelectedColor = new ColorEntry( ColorType.MULTICOLOR_1 );
    }



    private void CustomColor()
    {
      _ColorPalette.SelectedColor = new ColorEntry( ColorType.CUSTOM_COLOR );
    }



    private void Next()
    {
      panelSprites.SelectedIndex = ( panelSprites.SelectedIndex + 1 ) % 256;
    }



    private void Previous()
    {
      panelSprites.SelectedIndex = ( panelSprites.SelectedIndex + 256 - 1 ) % 256;
    }



    private ByteBuffer GatherExportData()
    {
      GR.Memory.ByteBuffer exportData = new GR.Memory.ByteBuffer();

      var exportIndices = GetExportIndices();
      for ( int i = 0; i < exportIndices.Count; ++i )
      {
        exportData.Append( m_SpriteProject.Sprites[exportIndices[i]].Tile.Data );

        // C64 usually has 63 bytes, so 1 byte is padded with the color
        if ( m_SpriteProject.Mode == SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC )
        {
          byte color = (byte)m_SpriteProject.Sprites[exportIndices[i]].Tile.CustomColor;
          if ( m_SpriteProject.Sprites[exportIndices[i]].Mode == SpriteMode.COMMODORE_24_X_21_MULTICOLOR )
          {
            color |= 0x80;
          }
          exportData.AppendU8( color );
        }
      }
      return exportData;
    }



    private ArrangedItemEntry listLayers_CloningItem( object sender, ArrangedItemEntry Item )
    {
      DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetAddLayer( this, m_SpriteProject, m_SpriteProject.SpriteLayers.Count ) );

      var layer = new SpriteProject.Layer();
      var origLayer = (SpriteProject.Layer)Item.Tag;

      layer.Name = origLayer.Name;
      layer.BackgroundColor = origLayer.BackgroundColor;
      foreach ( var sprite in origLayer.Sprites )
      {
        layer.Sprites.Add( new SpriteProject.LayerSprite() { Color = sprite.Color, ExpandX = sprite.ExpandX, ExpandY = sprite.ExpandY, Index = sprite.Index, X = sprite.X, Y = sprite.Y } );
      }
      var item = new ArrangedItemEntry( layer.Name );
      item.Tag = layer;

      m_SpriteProject.SpriteLayers.Add( layer );

      return item;
    }



    private ArrangedItemEntry listLayerSprites_CloningItem( object sender, ArrangedItemEntry Item )
    {
      var origSprite = (SpriteProject.LayerSprite)Item.Tag;

      Formats.SpriteProject.LayerSprite sprite = new Formats.SpriteProject.LayerSprite();
      sprite.X = origSprite.X;
      sprite.Y = origSprite.Y;
      sprite.Index = origSprite.Index;
      sprite.Color = origSprite.Color;
      sprite.ExpandX = origSprite.ExpandX;
      sprite.ExpandY = origSprite.ExpandY;

      m_CurrentLayer.Sprites.Add( sprite );

      ArrangedItemEntry item = new ArrangedItemEntry();
      item.Text = sprite.Index.ToString() + ", " + sprite.X.ToString() + ", " + sprite.Y.ToString();
      item.Tag = sprite;

      return item;
    }



    private void editLayerDelay_TextChanged( object sender, EventArgs e )
    {
      if ( m_CurrentLayer != null )
      {
        if ( m_CurrentLayer.DelayMS != GR.Convert.ToI32( editLayerDelay.Text ) )
        {
          m_CurrentLayer.DelayMS = GR.Convert.ToI32( editLayerDelay.Text );
          SetModified();
        }
      }
    }



    private void checkAutoplayAnim_CheckedChanged( object sender, EventArgs e )
    {
      m_AnimTimer.Enabled = checkAutoplayAnim.Checked;
      if ( m_AnimTimer.Enabled )
      {
        m_AnimTimer.Interval = 100;
        m_AnimTimer.Start();
      }
      else
      {
        m_AnimTimer.Stop();
      }
    }



    private void btnSavePreviewToGIF_Click( DecentForms.ControlBase Sender )
    {
      System.Windows.Forms.SaveFileDialog saveDlg = new System.Windows.Forms.SaveFileDialog();

      saveDlg.Title = "Save Preview as GIF";
      saveDlg.Filter = "GIF Image|*.gif";
      if ( DocumentInfo.Project != null )
      {
        saveDlg.InitialDirectory = DocumentInfo.Project.Settings.BasePath;
      }
      if ( saveDlg.ShowDialog() != System.Windows.Forms.DialogResult.OK )
      {
        return;
      }

      // determine bounds
      int     minX = 64000;
      int     maxX = 0;
      int     minY = 48000;
      int     maxY = 0;
      foreach ( var layer in m_SpriteProject.SpriteLayers )
      {
        foreach ( var entry in layer.Sprites )
        {
          minX = Math.Min( entry.X, minX );

          if ( entry.ExpandX )
          {
            maxX = Math.Max( entry.X + 2 * m_SpriteWidth, maxX );
          }
          else
          {

            maxX = Math.Max( entry.X + m_SpriteWidth, maxX );
          }
          minY = Math.Min( entry.Y, minY );
          if ( entry.ExpandY )
          {
            maxY = Math.Max( entry.Y + 2 * m_SpriteHeight, maxY );
          }
          else
          {
            maxY = Math.Max( entry.Y + m_SpriteHeight, maxY );
          }
        }
      }
      Debug.Log( $"minX {minX}, maxX {maxX}, minY {minY}, maxY {maxY}" );

      try
      {
        var quantizer = new ColorQuantizer( 256 );

        using ( var outStream = new System.IO.FileStream( saveDlg.FileName, System.IO.FileMode.Create, System.IO.FileAccess.Write ) )
        using ( var gif = new GIFEncoder( outStream, maxX - minX, maxY - minY ) )
        {
          var images = new List<MemoryImage>();

          foreach ( var layer in m_SpriteProject.SpriteLayers )
          {
            var layerImage = new GR.Image.MemoryImage( maxX - minX, maxY - minY, GR.Drawing.PixelFormat.Format32bppRgb );
            layerImage.Box( 0, 0, maxX - minX, maxY - minY, m_SpriteProject.Colors.Palette.ColorValues[m_SpriteProject.Colors.BackgroundColor] );

            foreach ( var entry in layer.Sprites )
            {
              if ( m_SpriteProject.Sprites[entry.Index].Mode == SpriteMode.COMMODORE_24_X_21_MULTICOLOR )
              {
                SpriteDisplayer.DisplayMultiColorSprite( m_SpriteProject.Sprites[entry.Index].Tile.Data,
                                                         m_SpriteProject.Sprites[entry.Index].Tile.Colors.Palette,
                                                         m_SpriteProject.Sprites[entry.Index].Tile.Width,
                                                         m_SpriteProject.Sprites[entry.Index].Tile.Height,
                                                         layer.BackgroundColor,
                                                         m_SpriteProject.Colors.MultiColor1,
                                                         m_SpriteProject.Colors.MultiColor2,
                                                         entry.Color,
                                                         layerImage,
                                                         entry.X - minX,
                                                         entry.Y - minY,
                                                         entry.ExpandX,
                                                         entry.ExpandY,
                                                         true );
              }
              else if ( m_SpriteProject.Sprites[entry.Index].Mode == SpriteMode.COMMODORE_24_X_21_HIRES )
              {
                SpriteDisplayer.DisplayHiResSprite( m_SpriteProject.Sprites[entry.Index].Tile.Data,
                                                    m_SpriteProject.Sprites[entry.Index].Tile.Colors.Palette,
                                                    m_SpriteProject.Sprites[entry.Index].Tile.Width,
                                                    m_SpriteProject.Sprites[entry.Index].Tile.Height,
                                                    layer.BackgroundColor,
                                                    entry.Color,
                                                    layerImage,
                                                    entry.X - minX,
                                                    entry.Y - minY,
                                                    entry.ExpandX,
                                                    entry.ExpandY,
                                                    true );
              }
              else
              {
                Debug.Log( "SavePreviewToGIF unsupported mode " + m_SpriteProject.Sprites[entry.Index].Mode );
              }
            }

            images.Add( layerImage );
            quantizer.AddSourceToColorCube( layerImage );
          }

          for ( int i = 0; i < images.Count; ++i )
          {
            var image = images[i];
            var layer = m_SpriteProject.SpriteLayers[i];

            var reducedImage = (MemoryImage)quantizer.Reduce( image );
            var bitmap = reducedImage.GetAsBitmap();

            gif.AddFrame( bitmap, 0, 0, new TimeSpan( 0, 0, 0, 0, ( layer.DelayMS == 0 ) ? 100 : layer.DelayMS ) );
          }
          gif.Close();
        }
      }
      catch ( Exception ex )
      {
        Core.Notification.MessageBox( "Error saving GIF file", "An exception occurred during saving:\r\n" + ex.ToString() );
      }
    }



    private void AdjustSpriteSizes()
    {
      m_SpriteWidth = Lookup.SpriteWidth( m_SpriteProject.Mode );
      m_SpriteHeight = Lookup.SpriteHeight( m_SpriteProject.Mode );

      // adjust aspect ratio of the editor
      AdjustSpriteEditorSizeRatio();

      panelSprites.ItemWidth = m_SpriteWidth;
      panelSprites.ItemHeight = m_SpriteHeight;
      int   newWidth = ( panelSprites.ClientSize.Width / 2 ) * 2;
      int   newHeight = ( panelSprites.ClientSize.Height / 2 ) * 2;
      if ( ( newWidth != panelSprites.ClientSize.Width )
      || ( newHeight != panelSprites.ClientSize.Height ) )
      {
        panelSprites.ClientSize = new Size( newWidth, newHeight );
        panelSprites.SetDisplaySize( newWidth / 2, newHeight / 2 );
      }
      else
      {
        panelSprites.SetDisplaySize( panelSprites.ClientSize.Width / 2, panelSprites.ClientSize.Height / 2 );
      }
    }



    private void AdjustSpriteEditorSizeRatio()
    {
      int   biggerSize = Math.Max( m_SpriteWidth, m_SpriteHeight );

      int   gridCellWidth   = m_SpriteEditorOrigWidth / biggerSize;
      int   gridCellHeight  = m_SpriteEditorOrigHeight / biggerSize;

      int   gridCellSize = Math.Min( gridCellWidth, gridCellHeight );

      pictureEditor.ClientSize = new System.Drawing.Size( m_SpriteWidth * gridCellSize,
                                                          m_SpriteHeight * gridCellSize );

      pictureEditor.DisplayPage.Create( m_SpriteWidth, m_SpriteHeight, GR.Drawing.PixelFormat.Format32bppRgb );

      panelColorPalette.Location = new Point( pictureEditor.Right + m_ColorPaletteOffset, panelColorPalette.Location.Y );
    }



    private void OnPaletteChanged()
    {
      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        RebuildSpriteImage( i );
        panelSprites.Items[i].MemoryImage = m_SpriteProject.Sprites[i].Tile.Image;
      }

      panelSprites.Invalidate();
      pictureEditor.Invalidate();
    }



    private void btnEditPalette_Click( object sender, EventArgs e )
    {
      var dlgPalette = new DlgPaletteEditor( Core, m_SpriteProject.Colors );
      if ( dlgPalette.ShowDialog() == DialogResult.OK )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ) );
        m_SpriteProject.Colors.Palettes = dlgPalette.Colors.Palettes;

        SetModified();
        OnPaletteChanged();
      }
    }



    private void comboSpriteColor_DrawItem( object sender, DrawItemEventArgs e )
    {
      ComboBox combo = (ComboBox)sender;

      if ( Lookup.SpriteModeSupportsMulticolorFlag( m_SpriteProject.Mode ) )
      {
        Core?.Theming.DrawMultiColorComboBox( combo, e, m_SpriteProject.Colors.Palette );
      }
      else
      {
        Core?.Theming.DrawSingleColorComboBox( combo, e, m_SpriteProject.Colors.Palette );
      }
    }



    private void btnToolEdit_CheckedChanged( DecentForms.ControlBase Sender )
    {
      m_Mode = ToolMode.SINGLE_PIXEL;
    }



    private void btnToolFill_CheckedChanged( DecentForms.ControlBase Sender )
    {
      m_Mode = ToolMode.FILL;
    }



    public void ChangeColorSettingsDialog()
    {
      if ( _ColorSettingsDlg != null )
      {
        panelColorSettings.Controls.Remove( _ColorSettingsDlg );
        _ColorSettingsDlg.Dispose();
        _ColorSettingsDlg = null;
      }

      switch ( m_SpriteProject.Mode )
      {
        case SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC:
        case SpriteProject.SpriteProjectMode.MEGA65_64_X_21_HIRES_OR_MC:
          _ColorSettingsDlg = new ColorSettingsMCSprites( Core,
                                                          m_SpriteProject.Colors,
                                                          m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor,
                                                          m_SpriteProject.Sprites[m_CurrentSprite].Tile.Mode == GraphicTileMode.COMMODORE_MULTICOLOR_SPRITES );
          break;
        case SpriteProject.SpriteProjectMode.MEGA65_16_X_21_16_COLORS:
          _ColorSettingsDlg = new ColorSettingsMega6516Colors( Core, m_SpriteProject.Colors, m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor );
          break;
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_64_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_64_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_64_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_64_16_COLORS:
          _ColorSettingsDlg = new ColorSettingsX16Sprites16( Core, m_SpriteProject.Colors, m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor );
          break;
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_64_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_64_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_64_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_64_256_COLORS:
          _ColorSettingsDlg = new ColorSettingsX16Sprites256( Core, m_SpriteProject.Colors, m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor );
          break;
        default:
          Debug.Log( "ChangeColorSettingsDialog unsupported mode " + m_SpriteProject.Mode );
          break;
      }
      panelColorSettings.Controls.Add( _ColorSettingsDlg );
      _ColorSettingsDlg.ColorsModified += _ColorSettingsDlg_ColorsModified;
      _ColorSettingsDlg.ColorsExchanged += _ColorSettingsDlg_ColorsExchanged;
      _ColorSettingsDlg.PaletteModified += _ColorSettingsDlg_PaletteModified;
      _ColorSettingsDlg.PaletteSelected += _ColorSettingsDlg_PaletteSelected;
      _ColorSettingsDlg.MulticolorFlagChanged += _ColorSettingsDlg_MulticolorFlagChanged;
    }



    public void ChangeColorPalette()
    {
      var previousSelectedColor = new ColorEntry();

      if ( _ColorPalette != null )
      {
        previousSelectedColor = _ColorPalette.SelectedColor;
        panelColorPalette.Controls.Remove( _ColorPalette );
        _ColorPalette.Dispose();
        _ColorPalette = null;
      }

      switch ( m_SpriteProject.Mode )
      {
        case SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC:
        case SpriteProject.SpriteProjectMode.MEGA65_64_X_21_HIRES_OR_MC:
          if ( ( m_SpriteProject.Sprites[m_CurrentSprite].Mode == SpriteMode.COMMODORE_24_X_21_HIRES )
          ||   ( m_SpriteProject.Sprites[m_CurrentSprite].Mode == SpriteMode.MEGA65_64_X_21_16_HIRES ) )
          {
            var entries = new List<ColorEntry>()
                    {
                      new ColorEntry( ColorType.BACKGROUND, (byte)m_SpriteProject.Colors.BackgroundColor ),
                      new ColorEntry( ColorType.CUSTOM_COLOR, (byte)m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor )
                    };
            _ColorPalette = new ColorPaletteRaster( Core, m_SpriteProject.Colors, entries, DetermineListIndex( entries, previousSelectedColor ) );
          }
          else
          {
            var entries = new List<ColorEntry>()
                    {
                      new ColorEntry( ColorType.BACKGROUND, (byte)m_SpriteProject.Colors.BackgroundColor ),
                      new ColorEntry( ColorType.MULTICOLOR_1, (byte)m_SpriteProject.Colors.MultiColor1 ),
                      new ColorEntry( ColorType.MULTICOLOR_2, (byte)m_SpriteProject.Colors.MultiColor2 ),
                      new ColorEntry( ColorType.CUSTOM_COLOR, (byte)m_SpriteProject.Sprites[m_CurrentSprite].Tile.CustomColor )
                    };
            _ColorPalette = new ColorPaletteRaster( Core, m_SpriteProject.Colors, entries, DetermineListIndex( entries, previousSelectedColor ) );
          }
          break;
        case SpriteProject.SpriteProjectMode.MEGA65_16_X_21_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_64_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_64_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_64_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_8_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_16_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_32_16_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_64_16_COLORS:
          {
            var entries = new List<ColorEntry>();
            for ( int i = 0; i < 16; ++i )
            {
              entries.Add( new ColorEntry( ColorType.CUSTOM_COLOR, (byte)i ) );
            }
            _ColorPalette = new ColorPaletteRaster( Core, m_SpriteProject.Sprites[m_CurrentSprite].Tile.Colors, entries, DetermineListIndex( entries, previousSelectedColor ), 2 );
          }
          break;
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_8_64_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_16_64_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_32_64_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_8_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_16_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_32_256_COLORS:
        case SpriteProject.SpriteProjectMode.COMMANDER_X16_64_64_256_COLORS:
          {
            var entries = new List<ColorEntry>();
            for ( int i = 0; i < 256; ++i )
            {
              entries.Add( new ColorEntry( ColorType.CUSTOM_COLOR, (byte)i ) );
            }
            _ColorPalette = new ColorPaletteRaster( Core, m_SpriteProject.Colors, entries, DetermineListIndex( entries, previousSelectedColor ), 8 );
          }
          break;
        default:
          Debug.Log( "ChangeColorSettingsDialog unsupported mode " + m_SpriteProject.Mode );
          break;
      }
      _ColorPalette.SelectedColorChanged += _ColorPalette_SelectedColorChanged;
      //_ColorPalette.Size = panelColorPalette.ClientSize;
      panelColorPalette.Size = _ColorPalette.Size;
      panelColorPalette.Controls.Add( _ColorPalette );
      _ColorPalette.Redraw();
    }



    private byte DetermineListIndex( List<ColorEntry> entries, ColorEntry previousSelectedColor )
    {
      var entry = entries.FirstOrDefault( e => ( e.Type == previousSelectedColor.Type ) && ( e.ColorIndex == previousSelectedColor.ColorIndex ) );
      if ( entry == null )
      {
        entry = entries.FirstOrDefault( e => e.Type == previousSelectedColor.Type );
        if ( entry == null )
        {
          entry = entries.FirstOrDefault( e => e.Type == ColorType.CUSTOM_COLOR );
        }
      }
      return (byte)entries.IndexOf( entry );
    }



    private void _ColorPalette_SelectedColorChanged( ColorEntry color )
    {
      _ColorSettingsDlg.SelectedCustomColor = color.ColorIndex;
    }



    private void _ColorSettingsDlg_PaletteSelected( ColorSettings Colors )
    {
      if ( DoNotUpdateFromControls )
      {
        return;
      }
      DocumentInfo.UndoManager.StartUndoGroup();

      var selectedSprites = panelSprites.SelectedIndices;

      foreach ( var i in selectedSprites )
      {
        if ( ( m_SpriteProject.Sprites[i].Tile.Colors.PaletteOffset != Colors.PaletteOffset )
        ||   ( m_SpriteProject.Sprites[i].Tile.Colors.ActivePalette != Colors.ActivePalette ) )
        {
          DocumentInfo.UndoManager.AddGroupedUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ) );
          Modified = true;
          m_SpriteProject.Sprites[i].Tile.Colors.ActivePalette = Colors.ActivePalette;
          m_SpriteProject.Sprites[i].Tile.Colors.PaletteOffset = Colors.PaletteOffset;
          RebuildSpriteImage( i );
          if ( m_CurrentSprite == i )
          {
            pictureEditor.Invalidate();
          }
          panelSprites.InvalidateItemRect( i );
        }
      }
      ChangeColorPalette();
    }



    private void _ColorSettingsDlg_MulticolorFlagChanged()
    {
      if ( DoNotUpdateFromControls )
      {
        return;
      }
      DocumentInfo.UndoManager.StartUndoGroup();

      var selectedSprites = panelSprites.SelectedIndices;

      foreach ( var i in selectedSprites )
      {
        if ( Lookup.SpriteModeSupportsMulticolorFlag( m_SpriteProject.Mode ) )
        {
          if ( Lookup.SpriteHasMulticolorEnabled( m_SpriteProject.Sprites[i].Mode ) != _ColorSettingsDlg.MultiColorEnabled )
          {
            DocumentInfo.UndoManager.AddGroupedUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ) );

            SetMulticolorMode( ref m_SpriteProject.Sprites[i].Mode, _ColorSettingsDlg.MultiColorEnabled );
            m_SpriteProject.Sprites[i].Tile.Mode = _ColorSettingsDlg.MultiColorEnabled ? GraphicTileMode.COMMODORE_MULTICOLOR_SPRITES : GraphicTileMode.COMMODORE_HIRES;

            Modified = true;
            RebuildSpriteImage( i );
            if ( m_CurrentSprite == i )
            {
              pictureEditor.Invalidate();
            }
            panelSprites.InvalidateItemRect( i );
          }
        }
      }
      ChangeColorPalette();
    }



    private void SetMulticolorMode( ref SpriteMode Mode, bool MultiColorEnabled )
    {
      if ( ( MultiColorEnabled )
      &&   ( Mode == SpriteMode.COMMODORE_24_X_21_HIRES ) )
      {
        Mode = SpriteMode.COMMODORE_24_X_21_MULTICOLOR;
      }
      if ( ( MultiColorEnabled )
      &&   ( Mode == SpriteMode.MEGA65_64_X_21_16_HIRES ) )
      {
        Mode = SpriteMode.MEGA65_64_X_21_16_MULTICOLOR;
      }
      if ( ( !MultiColorEnabled )
      &&   ( Mode == SpriteMode.COMMODORE_24_X_21_MULTICOLOR ) )
      {
        Mode = SpriteMode.COMMODORE_24_X_21_HIRES;
      }
      if ( ( !MultiColorEnabled )
      &&   ( Mode == SpriteMode.MEGA65_64_X_21_16_MULTICOLOR ) )
      {
        Mode = SpriteMode.MEGA65_64_X_21_16_HIRES;
      }
    }



    private void _ColorSettingsDlg_PaletteModified( ColorSettings Colors, int CustomColor, List<int> PaletteMapping )
    {
      DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ) );

      m_SpriteProject.Colors = new ColorSettings( Colors );

      // make sure all sprites still have valid palette indices!
      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        var sprite = m_SpriteProject.Sprites[i];

        int     origPalIndex = sprite.Tile.Colors.ActivePalette;
        sprite.Tile.Colors = new ColorSettings( Colors );
        sprite.Tile.Colors.ActivePalette = origPalIndex;

        int   newPalIndex = PaletteMapping[origPalIndex];
        if ( newPalIndex == -1 )
        {
          // a new palette, or a removed one, reset to slot 0
          newPalIndex = 0;
        }

        if ( sprite.Tile.Colors.ActivePalette != newPalIndex )
        {
          DocumentInfo.UndoManager.AddGroupedUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ) );
          sprite.Tile.Colors.ActivePalette = newPalIndex;

          RebuildSpriteImage( i );

          if ( m_CurrentSprite == i )
          {
            _ColorSettingsDlg.ActivePalette = sprite.Tile.Colors.ActivePalette;
            pictureEditor.Invalidate();
          }
          panelSprites.InvalidateItemRect( i );
        }
      }

      OnPaletteChanged();

      SetModified();
    }



    private void _ColorSettingsDlg_ColorsExchanged( ColorType Color1, ColorType Color2 )
    {
      bool    firstEntry = true;
      foreach ( int spriteIndex in panelSprites.SelectedIndices )
      {
        var sprite = m_SpriteProject.Sprites[spriteIndex];

        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstEntry );
        firstEntry = false;

        ReplaceSpriteColors( sprite, Color1, Color2 );

        RebuildSpriteImage( spriteIndex );
        panelSprites.InvalidateItemRect( spriteIndex );

        if ( spriteIndex == m_CurrentSprite )
        {
          pictureEditor.Invalidate();
        }
      }
    }



    private void _ColorSettingsDlg_ColorsModified( ColorType Color, ColorSettings Colors, int CustomColor )
    {
      if ( DoNotUpdateFromControls )
      {
        return;
      }

      switch ( Color )
      {
        case ColorType.BACKGROUND:
          if ( m_SpriteProject.Colors.BackgroundColor != _ColorSettingsDlg.Colors.BackgroundColor )
          {
            DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ) );

            m_SpriteProject.Colors.BackgroundColor = _ColorSettingsDlg.Colors.BackgroundColor;
            Modified = true;
            for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
            {
              RebuildSpriteImage( i );
            }
            pictureEditor.Invalidate();
            panelSprites.Invalidate();
          }
          break;
        case ColorType.MULTICOLOR_1:
          if ( m_SpriteProject.Colors.MultiColor1 != _ColorSettingsDlg.Colors.MultiColor1 )
          {
            DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ) );

            m_SpriteProject.Colors.MultiColor1 = _ColorSettingsDlg.Colors.MultiColor1;
            Modified = true;
            for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
            {
              RebuildSpriteImage( i );
            }
            pictureEditor.Invalidate();
            panelSprites.Invalidate();
          }
          break;
        case ColorType.MULTICOLOR_2:
          if ( m_SpriteProject.Colors.MultiColor2 != _ColorSettingsDlg.Colors.MultiColor2 )
          {
            DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ) );

            m_SpriteProject.Colors.MultiColor2 = _ColorSettingsDlg.Colors.MultiColor2;
            Modified = true;
            for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
            {
              RebuildSpriteImage( i );
            }
            pictureEditor.Invalidate();
            panelSprites.Invalidate();
          }
          break;
        case ColorType.CUSTOM_COLOR:
          if ( Lookup.HaveCustomSpriteColor( m_SpriteProject.Mode ) )
          {
            DocumentInfo.UndoManager.StartUndoGroup();

            var selectedSprites = panelSprites.SelectedIndices;

            foreach ( var i in selectedSprites )
            {
              if ( m_SpriteProject.Sprites[i].Tile.CustomColor != _ColorSettingsDlg.CustomColor )
              {
                DocumentInfo.UndoManager.AddGroupedUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ) );
                m_SpriteProject.Sprites[i].Tile.CustomColor = _ColorSettingsDlg.CustomColor;
                Modified = true;
                RebuildSpriteImage( i );
                if ( i == m_CurrentSprite )
                {
                  pictureEditor.Invalidate();
                }
                panelSprites.InvalidateItemRect( i );
              }
            }
          }
          else
          {
            var selectedSprites = panelSprites.SelectedIndices;
            foreach ( var i in selectedSprites )
            {
              if ( m_SpriteProject.Sprites[i].Tile.CustomColor != _ColorSettingsDlg.CustomColor )
              {
                m_SpriteProject.Sprites[i].Tile.CustomColor = _ColorSettingsDlg.CustomColor;
              }
            }
          }
          break;
        default:
          throw new NotImplementedException();
      }
      ChangeColorPalette();
    }



    private void _ColorSettingsDlg_SelectedColorChanged( ColorType Color )
    {
    }



    private void btnClearSprite_Click( DecentForms.ControlBase Sender )
    {
      List<int>     selectedImages = panelSprites.SelectedIndices;
      if ( selectedImages.Count == 0 )
      {
        return;
      }

      bool  firstSprite = true;
      foreach ( var spriteIndex in selectedImages )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, spriteIndex ), firstSprite );
        firstSprite = false;

        for ( int i = 0; i < m_SpriteProject.Sprites[spriteIndex].Tile.Width; ++i )
        {
          for ( int j = 0; j < m_SpriteProject.Sprites[spriteIndex].Tile.Height; ++j )
          {
            m_SpriteProject.Sprites[spriteIndex].Tile.SetPixel( i, j, new ColorEntry( ColorType.BACKGROUND, 0 ) );
          }
        }
        SpriteChanged( spriteIndex );
      }
      SetModified();
    }



    private void comboExportMethod_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_ExportForm != null )
      {
        m_ExportForm.Dispose();
        m_ExportForm = null;
      }

      editDataExport.Text = "";
      editDataExport.Font = m_DefaultOutputFont;

      var item = (GR.Generic.Tupel<string, Type>)comboExportMethod.SelectedItem;
      if ( ( item == null )
      || ( item.second == null ) )
      {
        return;
      }
      m_ExportForm = (ExportSpriteFormBase)Activator.CreateInstance( item.second, new object[] { Core } );
      m_ExportForm.Parent = panelExport;
      m_ExportForm.CreateControl();
    }


    private void btnExport_Click( DecentForms.ControlBase Sender )
    {
      List<int> exportIndices = GetExportIndices();

      var exportInfo = new ExportSpriteInfo()
      {
        Project         = m_SpriteProject,
        ExportData      = GatherExportData(),
        ExportIndices   = exportIndices
      };

      editDataExport.Text = "";
      editDataExport.Font = m_DefaultOutputFont;
      m_ExportForm.HandleExport( exportInfo, editDataExport, DocumentInfo );
    }



    private void comboImportMethod_SelectedIndexChanged( object sender, EventArgs e )
    {
      if ( m_ImportForm != null )
      {
        m_ImportForm.Dispose();
        m_ImportForm = null;
      }

      var item = (GR.Generic.Tupel<string, Type>)comboImportMethod.SelectedItem;
      if ( ( item == null )
      || ( item.second == null ) )
      {
        return;
      }
      m_ImportForm = (ImportSpriteFormBase)Activator.CreateInstance( item.second, new object[] { Core } );
      m_ImportForm.Parent = panelImport;
      m_ImportForm.Size = panelImport.ClientSize;
      m_ImportForm.CreateControl();
    }



    private void btnImport_Click( DecentForms.ControlBase Sender )
    {
      var undos = new List<Undo.UndoTask>();

      int startIndex = GR.Convert.ToI32( editImportStartIndex.Text );
      for ( int i = startIndex; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        undos.Add( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ) );
      }
      undos.Add( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ) );

      if ( m_ImportForm.HandleImport( m_SpriteProject, this, startIndex ) )
      {
        DocumentInfo.UndoManager.StartUndoGroup();
        foreach ( var undo in undos )
        {
          DocumentInfo.UndoManager.AddUndoTask( undo, false );
        }
        SetModified();
      }
    }



    private void btnChangeMode_Click( DecentForms.ControlBase Sender )
    {
      contextMenuChangeMode.Show( btnChangeMode, new Point( 0, btnChangeMode.Height ) );
    }



    private void spriteModeChangedMenuItem_Click( object sender, EventArgs e )
    {
      var newMode = (SpriteProject.SpriteProjectMode)( (ToolStripMenuItem)sender ).Tag;

      ChangeMode( newMode );
    }



    private void ChangeMode( SpriteProject.SpriteProjectMode Mode )
    {
      if ( DoNotUpdateFromControls )
      {
        return;
      }
      if ( m_SpriteProject.Mode == Mode )
      {
        return;
      }

      DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetValuesChange( this, m_SpriteProject ), true );

      m_SpriteProject.Mode = Mode;
      btnChangeMode.Text = GR.EnumHelper.GetDescription( m_SpriteProject.Mode );

      AdjustSpriteSizes();

      m_SpriteProject.Colors.Palette = PaletteManager.PaletteFromMode( m_SpriteProject.Mode );

      panelSprites.Items.Clear();

      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetSpriteChange( this, m_SpriteProject, i ), false );

        m_SpriteProject.Sprites[i].Mode = Lookup.SpriteModeFromSpriteProjectMode( m_SpriteProject.Mode );
        m_SpriteProject.Sprites[i].Tile.Mode = Lookup.GraphicTileModeFromSpriteProjectMode( m_SpriteProject.Mode );
        m_SpriteProject.Sprites[i].Tile.Data.Resize( (uint)Lookup.NumBytesOfSingleSprite( m_SpriteProject.Mode ) );
        m_SpriteProject.Sprites[i].Tile.Width = m_SpriteWidth;
        m_SpriteProject.Sprites[i].Tile.Height = m_SpriteHeight;
        m_SpriteProject.Sprites[i].Tile.Image.Resize( m_SpriteWidth, m_SpriteHeight );
        m_SpriteProject.Sprites[i].Tile.Colors = new ColorSettings( m_SpriteProject.Colors );

        switch ( m_SpriteProject.Mode )
        {
          case SpriteProject.SpriteProjectMode.COMMODORE_24_X_21_HIRES_OR_MC:
            if ( ( m_SpriteProject.Sprites[i].Mode != SpriteMode.COMMODORE_24_X_21_HIRES )
            && ( m_SpriteProject.Sprites[i].Mode != SpriteMode.COMMODORE_24_X_21_MULTICOLOR ) )
            {
              m_SpriteProject.Sprites[i].Mode = SpriteMode.COMMODORE_24_X_21_HIRES;
            }
            break;
          case SpriteProject.SpriteProjectMode.MEGA65_64_X_21_HIRES_OR_MC:
            m_SpriteProject.Sprites[i].Mode = SpriteMode.MEGA65_64_X_21_16_HIRES;
            break;
          default:
            m_SpriteProject.Sprites[i].Mode = Lookup.SpriteModeFromSpriteProjectMode( m_SpriteProject.Mode );
            break;
        }

        RebuildSpriteImage( i );

        panelSprites.Items.Add( i.ToString(), m_SpriteProject.Sprites[i].Tile.Image );
      }

      ChangeColorSettingsDialog();
      ChangeColorPalette();
      panelSprites.Invalidate();
      SetModified();
      pictureEditor.Invalidate();
    }



    private void btnHighlightDuplicates_Click( DecentForms.ControlBase Sender )
    {
      var duplicateGroups = new Map<ByteBuffer,int>();
      var itemGroup       = new Map<int,int>();

      panelSprites.BeginUpdate();
      bool  hasHighlight = false;
      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        if ( panelSprites.Items[i].Highlighted )
        {
          hasHighlight = true;
          panelSprites.Items[i].Highlighted = false;
        }
      }
      if ( hasHighlight )
      {
        panelSprites.EndUpdate();
        return;
      }

      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        panelSprites.Items[i].Highlighted = false;
      }
      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites - 1; ++i )
      {
        for ( int j = i + 1; j < m_SpriteProject.TotalNumberOfSprites; ++j )
        {
          if ( m_SpriteProject.Sprites[i].Tile.Data == m_SpriteProject.Sprites[j].Tile.Data )
          {
            int duplicateGroup = -1;
            if ( duplicateGroups.TryGetValue( m_SpriteProject.Sprites[i].Tile.Data, out duplicateGroup ) )
            {
              itemGroup.Add( i, duplicateGroup );
              itemGroup.Add( j, duplicateGroup );
            }
            else
            {
              duplicateGroup = duplicateGroups.Count;
              itemGroup.Add( i, duplicateGroup );
              itemGroup.Add( j, duplicateGroup );
              duplicateGroups.Add( m_SpriteProject.Sprites[i].Tile.Data, duplicateGroup );
            }

            panelSprites.Items[i].SetHighlightGroup( duplicateGroup );
            panelSprites.Items[j].SetHighlightGroup( duplicateGroup );
          }
        }
      }
      panelSprites.EndUpdate();
    }



    private void panelSprites_SelectionChanged( object sender, EventArgs e )
    {
      btnCopyToClipboard.Enabled = ( panelSprites.SelectedIndices.Count > 0 );
      UpdateSpriteSelectionInfo();

      int startIndex= 0;
      if ( panelSprites.SelectedIndices.Count > 0 )
      {
        startIndex = panelSprites.SelectedIndices[0];
      }
      labelImportSelInfo.Text = $"Current selection start index: {startIndex}";
    }



    private void UpdateSpriteSelectionInfo()
    {
      int   numSelectedSprites = panelSprites.SelectedIndices.Count;

      labelSelectionInfo.Text = $"Selected {numSelectedSprites} sprites";
    }



    private void layerPreview_SizeChanged( object sender, EventArgs e )
    {
      layerPreview.DisplayPage.Resize( layerPreview.ClientSize.Width / 2, layerPreview.ClientSize.Height / 2 );
      RedrawPreviewLayer();
    }



    public override void OnApplicationEvent( ApplicationEvent Event )
    {
      switch ( Event.EventType )
      {
        case ApplicationEvent.Type.CLIPBOARD_CHANGED:
          btnPasteFromClipboard.Enabled = ( Clipboard.ContainsData( "RetroDevStudio.ImageList" ) || Clipboard.ContainsImage() );
          break;
        case ApplicationEvent.Type.DEFAULT_PALETTE_CHANGED:
          {
            bool  prevModified = Modified;

            if ( !string.IsNullOrEmpty( Event.OriginalValue ) )
            {
              Core.Imaging.ApplyPalette( (PaletteType)Enum.Parse( typeof( PaletteType ), Event.OriginalValue, true ),
                                         Lookup.PaletteTypeFromSpriteMode( m_SpriteProject.Mode ),
                                         m_SpriteProject.Colors );
            }
            else
            {
              Core.Imaging.ApplyPalette( Lookup.PaletteTypeFromSpriteMode( m_SpriteProject.Mode ),
                                         Lookup.PaletteTypeFromSpriteMode( m_SpriteProject.Mode ),
                                         m_SpriteProject.Colors );

            }
            ColorsChanged();

            Modified = prevModified;
          }
          break;
      }
    }



    private void btnMoveSelectionToTarget_Click( DecentForms.ControlBase Sender )
    {
      int targetIndex = GR.Convert.ToI32( editMoveTargetIndex.Text );

      var selection = panelSprites.SelectedIndices;
      if ( selection.Count == 0 )
      {
        return;
      }
      if ( ( targetIndex < 0 )
      ||   ( targetIndex > m_SpriteProject.TotalNumberOfSprites - selection.Count ) )
      {
        Core.Notification.MessageBox( "Can't move selection", "Not enough sprites for selection starting at the given index!" );
        return;
      }

      int[]   spriteMapNewToOld = new int[m_SpriteProject.TotalNumberOfSprites];
      int[]   spriteMapOldToNew = new int[m_SpriteProject.TotalNumberOfSprites];
      for ( int i = 0; i < m_SpriteProject.TotalNumberOfSprites; ++i )
      {
        spriteMapNewToOld[i] = -1;
        spriteMapOldToNew[i] = -1;
      }

      int     insertIndex = targetIndex;
      foreach ( var entry in selection )
      {
        spriteMapNewToOld[insertIndex] = entry;
        spriteMapOldToNew[entry] = insertIndex;
        ++insertIndex;
      }

      // now fill all other entries
      int     insertSpriteIndex = 0;
      int     spritePos = 0;
      while ( spritePos < m_SpriteProject.TotalNumberOfSprites )
      {
        // already inserted, skip
        if ( spriteMapNewToOld[spritePos] != -1 )
        {
          ++spritePos;
          continue;
        }
        while ( selection.Contains( insertSpriteIndex ) )
        {
          ++insertSpriteIndex;
        }
        spriteMapNewToOld[spritePos] = insertSpriteIndex;
        spriteMapOldToNew[insertSpriteIndex] = spritePos;
        ++spritePos;
        ++insertSpriteIndex;
      }

      DocumentInfo.UndoManager.AddUndoTask( new Undo.UndoSpritesetShiftSprites( this, m_SpriteProject, spriteMapNewToOld, spriteMapOldToNew ) );

      ShiftSprites( spriteMapOldToNew, spriteMapNewToOld );
      Modified = true;
    }



    public void ShiftSprites( int[] OldToNew, int[] NewToOld )
    {
      // Validate the maps before mutating anything (P3): both must be valid
      // permutations of 0..TotalNumberOfSprites-1. Otherwise an out-of-bounds
      // access or corrupted layer indices could occur; bail out without changing state.
      int   numSprites = m_SpriteProject.TotalNumberOfSprites;
      if ( ( !IsValidSpriteMap( OldToNew, numSprites ) )
      || ( !IsValidSpriteMap( NewToOld, numSprites ) ) )
      {
        return;
      }

      // ..and sprites
      List<SpriteProject.SpriteData>    origSpriteData = new List<SpriteProject.SpriteData>();
      List<GR.Forms.ImageListbox.ImageListItem>    origListItems = new List<GR.Forms.ImageListbox.ImageListItem>();

      for ( int i = 0; i < numSprites; ++i )
      {
        origSpriteData.Add( m_SpriteProject.Sprites[i] );
        origListItems.Add( panelSprites.Items[i] );
      }

      bool currentSpriteModified = ( OldToNew[m_CurrentSprite] != m_CurrentSprite );

      for ( int i = 0; i < numSprites; ++i )
      {
        m_SpriteProject.Sprites[i] = origSpriteData[NewToOld[i]];
        panelSprites.Items[i] = origListItems[NewToOld[i]];
      }
      foreach ( var layer in m_SpriteProject.SpriteLayers )
      {
        foreach ( var entry in layer.Sprites )
        {
          // only re-map valid indices; leave already corrupted entries untouched
          if ( ( entry.Index >= 0 )
          && ( entry.Index < numSprites ) )
          {
            entry.Index = OldToNew[entry.Index];
          }
        }
      }
      // Re-map combo selection without triggering comboSprite_SelectedIndexChanged,
      // which would otherwise clobber the just-remapped layer sprite index.
      DoNotUpdateFromControls = true;
      if ( comboSprite.SelectedIndex != -1 )
      {
        comboSprite.SelectedIndex = OldToNew[comboSprite.SelectedIndex];
      }
      DoNotUpdateFromControls = false;
      // Re-map panel selection. This fires panelSprites_SelectedIndexChanged,
      // which updates m_CurrentSprite and pictureEditor.Image consistently.
      if ( panelSprites.SelectedIndex != -1 )
      {
        panelSprites.SelectedIndex = OldToNew[panelSprites.SelectedIndex];
      }
      else
      {
        m_CurrentSprite = OldToNew[m_CurrentSprite];
      }
      panelSprites.Invalidate();

      if ( currentSpriteModified )
      {
        SpriteChanged( m_CurrentSprite );
      }
      RedrawPreviewLayer();
      pictureEditor.Invalidate();
    }



    private bool IsValidSpriteMap( int[] Map, int Size )
    {
      // a valid map is a permutation of 0..Size-1: every value in range, each exactly once
      if ( ( Map == null )
      || ( Map.Length != Size ) )
      {
        return false;
      }
      bool[]  seen = new bool[Size];
      foreach ( var value in Map )
      {
        if ( ( value < 0 )
        || ( value >= Size )
        || ( seen[value] ) )
        {
          return false;
        }
        seen[value] = true;
      }
      return true;
    }



    private void panelSprites_ClientSizeChanged( object sender, EventArgs e )
    {
      var size = panelSprites.ClientSize;

      int   newWidth = ( size.Width / 2 ) * 2;
      int   newHeight = ( size.Height / 2 ) * 2;

      // we use active client size, since we want to avoid distorted display (e.g. odd client size can't map *2 factors nicely)
      panelSprites.SetDisplaySize( newWidth / 2, newHeight / 2 );
      panelSprites.SetActiveClientSize( newWidth, newHeight );
    }



    private void editImportStartIndex_TextChanged( object sender, EventArgs e )
    {
      int  startIndex= GR.Convert.ToI32( editImportStartIndex.Text );

      btnImport.Enabled = ( ( startIndex >= 0 )
                         && ( startIndex < m_SpriteProject.Sprites.Count ) );
    }



    private void checkOverlayPreview_CheckedChanged( object sender, EventArgs e )
    {
      _ShowPreviewAsOverlay = checkOverlayPreview.Checked;
      RedrawEditor();
    }



    private void tabEditor_ClientSizeChanged( object sender, EventArgs e )
    {
      // Handle anchoring for tabSpriteDetails when DPI > 100% or on resize
      int newWidth = tabEditor.ClientSize.Width - tabSpriteDetails.Location.X;
      int newHeight = tabEditor.ClientSize.Height - tabSpriteDetails.Location.Y;
      tabSpriteDetails.Size = new Size( newWidth, newHeight );
    }



    public void SpriteChangedExternally( int spriteIndex )
    {
      SpriteChanged( spriteIndex );
      if ( spriteIndex == m_CurrentSprite )
      {
        ChangeColorSettingsDialog();
        ChangeColorPalette();
      }
    }



  }
}
