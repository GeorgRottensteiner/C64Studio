using GR.Image;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;



namespace DecentForms
{
  public partial class ListControl : ControlBase
  {
    public delegate void ListControlDrawItemImageHandler( DecentForms.ControlBase Sender, ControlRenderer renderer, int x, int y, DecentForms.ListControlItem item );
    public delegate bool ListControlDrawSubItemHandler( DecentForms.ControlBase Sender, ControlRenderer renderer, DecentForms.ListControlItem item, int subItemIndex, GR.Math.Rectangle rcItem );

    private VScrollBar    _ScrollBarV = new VScrollBar();
    private HScrollBar    _ScrollBarH = new HScrollBar();
    private bool          _ScrollAlwaysVisible = false;
    private int           _MouseOverItem = -1;
    private int           _MouseOverColumn = -1;
    private int           _SelectedIndex = -1;
    private Point         _MouseDownPos;
    private ListControlItem _MouseDownItem = null;
    private bool          _MouseButtonReleased = true;
    private bool          _draggingColumn = false;
    private int           _selectedColumn = -1;
    private bool          _pushedColumn = false;    

    private bool          _UpdateLocked = false;
    private bool          _RedrawRequired= false;
    private int           _HeaderHeight = 24;
    private bool          _HasHeader = true;
    private bool          _CheckBoxes = false;
    private bool          _MultiSelect = false;

    private int           _sortColumn = -1;
    private SortOrder     _sortOrder = SortOrder.NONE;
    private System.Collections.IComparer    _itemComparer = null;
    private bool          _insideColumnClickHandler = false;

    private ImageList         _imageList = null;
    private ColumnCollection  _Columns = null;



    public event EventHandler       ItemActivate;
    public event EventHandler       SelectedIndexChanged;
    public event EventHandler       CheckChanged;
    public event EventHandler       Scrolled;
    public event EventHandler       ColumnClicked;
    public event ItemDragEventHandler ItemDrag;
    public new event DecentForms.EventHandlerWithEvent MouseClick;
    public event ListControlDrawItemImageHandler    DrawItemImage;
    public event ListControlDrawSubItemHandler      DrawSubItem;



    public enum HitTestResult
    {
      NOWHERE             = 0,
      ITEM                = 1,
      ITEM_CHECK          = 2,
      HEADER_COLUMN       = 3,
      HEADER_SIZE_LEFT    = 4,      // on size bar to the left of column
      HEADER_SIZE_RIGHT   = 5,      // on size bar to the right of column
      GROUP_ITEM          = 6
    };



    public ListControl()
    {
      _Columns          = new ColumnCollection( this );
      SelectedIndices   = new ListControlItemIndexCollection( this );
      SelectedItems     = new ListControlSelectedItemCollection( this );
      CheckedItems      = new ListControlCheckedItemCollection( this );
      Items             = new ListControlItemCollection( this );

      BorderStyle       = BorderStyle.SUNKEN;

      _ItemHeight        = (int)( ItemHeight * DPIHandler.DPIY / 96.0f + 0.5f );

      Controls.Add( _ScrollBarV );
      Controls.Add( _ScrollBarH );
      _ScrollBarV.Scroll += _ScrollBar_Scroll;
      _ScrollBarH.Scroll += _ScrollBarH_Scroll;
      AdjustScrollBars();
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public ImageList ImageList
    {
      get
      {
        return _imageList;
      }
      set
      {
        _imageList = value;
        Invalidate();
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
    public System.Collections.IComparer ListViewItemSorter
    {
      get
      {
        return _itemComparer;
      }
      set
      {
        _itemComparer = value;
        SortItems();
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public int SortColumn
    {
      get
      {
        return _sortColumn;
      }
      set
      {
        Sort( value, _sortOrder );
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public SortOrder SortOrder
    {
      get
      {
        return _sortOrder;
      }
      set
      {
        Sort( _sortColumn, _sortOrder );
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public bool AllowSort { get; set; } = true;



    public void Sort( int columnIndex = -1, SortOrder order = SortOrder.ASCENDING )
    {
      if ( !AllowSort )
      {
        return;
      }

      if ( columnIndex == -1 )
      {
        columnIndex = _sortColumn;
      }
      if ( ( columnIndex < 0 )
      ||   ( columnIndex >= Columns.Count ) )
      {
        columnIndex = 0;
      }
      _sortColumn     = columnIndex;
      _sortOrder      = order;

      SortItems();
    }



    internal void SortItems()
    {
      if ( ( _sortColumn < 0 )
      ||   ( _sortColumn >= Columns.Count )
      ||   ( !AllowSort ) )
      {
        return;
      }
      if ( _insideColumnClickHandler )
      {
        return;
      }
      Items.SortByColumn( _sortColumn, _sortOrder, _itemComparer );
      Invalidate();
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public bool CheckBoxes 
    {
      get
      {
        return _CheckBoxes;
      }
      set
      {
        if ( _CheckBoxes != value )
        {
          _CheckBoxes = value;
          Invalidate();
        }
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public bool MultiSelected
    {
      get
      {
        return _MultiSelect;
      }
      set
      {
        if ( _MultiSelect != value )
        {
          _MultiSelect = value;
          if ( ( !_MultiSelect )
          &&   ( SelectedItems.Count > 0 ) )
          {
            SelectedItems.Clear();
          }
          Invalidate();
        }
      }
    }



    public bool HitTest( Point position, out HitTestResult hitResult, out int item, out int subItem )
    {
      item      = -1;
      subItem   = -1;
      hitResult = HitTestResult.NOWHERE;

      int   x = 0;

      if ( ( _HasHeader )
      &&   ( position.Y < _HeaderHeight ) )
      {
        int   headerDragWidth = 5;

        x = 0;        
        for ( int i = 0; i < _Columns.Count; ++i )
        {
          var column = _Columns[i];

          if ( ( position.X + _DisplayOffsetX >= x )
          &&   ( position.X + _DisplayOffsetX < x + _Columns[i].Width ) )
          {
            subItem = i;
            if ( ( i > 0 )
            &&   ( position.X + _DisplayOffsetX < x + headerDragWidth )
            &&   ( _Columns[i - 1].Sizable ) )
            {
              hitResult = HitTestResult.HEADER_SIZE_LEFT;
            }
            else if ( ( position.X + _DisplayOffsetX >= x + _Columns[i].Width - headerDragWidth )
            &&        ( _Columns[i].Sizable ) )  
            {
              hitResult = HitTestResult.HEADER_SIZE_RIGHT;
            }
            else
            {
              hitResult = HitTestResult.HEADER_COLUMN;
            }
            break;
          }
          x += column.Width;
        }
        // dragging header size at the right end
        if ( ( hitResult == HitTestResult.NOWHERE )
        &&   ( _Columns.Count > 0 )
        &&   ( position.X + _DisplayOffsetX >= x )
        &&   ( position.X + _DisplayOffsetX <= x + headerDragWidth )
        &&   ( _Columns.Last().Sizable ) ) 
        {
          hitResult = HitTestResult.HEADER_SIZE_RIGHT;
          subItem = _Columns.Count - 1;
        }
        return hitResult != HitTestResult.NOWHERE;
      }

      item = position.Y / ItemHeight + FirstVisibleItemIndex;
      if ( HasHeader )
      {
        item = ( position.Y - HeaderHeight ) / ItemHeight + FirstVisibleItemIndex;
      }
      if ( item >= Items.Count )
      {
        item = -1;
      }
      if ( ( item != -1 )
      &&   ( Items[item].GroupHeader ) )
      {
        hitResult = HitTestResult.GROUP_ITEM;
        return true;
      }


      x = 0;
      for ( int i = 0; i < _Columns.Count; ++i )
      {
        if ( ( position.X + _DisplayOffsetX >= x )
        &&   ( position.X + _DisplayOffsetX < x + _Columns[i].Width ) )
        {
          subItem = i;

          if ( ( i == 0 )
          &&   ( CheckBoxes ) )
          {
            hitResult = HitTestResult.ITEM_CHECK;
          }
          else
          {
            hitResult = HitTestResult.ITEM;
          }
          break;
        }
        x += _Columns[i].Width;
      }
      return ( subItem != -1 );
    }



    public ColumnCollection Columns
    {
      get
      {
        return _Columns;
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public int HeaderHeight
    {
      get
      {
        if ( HasHeader )
        {
          return _HeaderHeight;
        }
        return 0;
      }
      set
      {
        _HeaderHeight = value;
        Invalidate();
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public bool HasHeader
    {
      get
      {
        return _HasHeader;
      }
      set
      {
        if ( _HasHeader != value )
        {
          _HasHeader = value;
          Invalidate();
        }
      }
    }



    public GR.Math.Rectangle GetHeaderRect( int ColumnIndex )
    {
      if ( ColumnIndex >= Columns.Count )
      {
        return GR.Math.Rectangle.Empty;
      }
      GR.Math.Rectangle rect;

      if ( HasHeader )
      {
        rect = new GR.Math.Rectangle( 0, 0, Columns[ColumnIndex].Width, HeaderHeight );
      }
      else
      {
        rect = new GR.Math.Rectangle( 0, 0, ClientRectangle.Width, 0 );
      }
      for ( int i = 0; i < ColumnIndex; ++i )
      {
        rect.Offset( Columns[i].Width, 0 );
      }
      // -1 means use the rest of the list
      if ( Columns[ColumnIndex].Width == -1 )
      {
        rect.Width = ClientRectangle.Width - rect.Left;
      }
      return rect;
    }



    internal GR.Math.Rectangle GetItemCheckRect( int ItemIndex )
    {
      if ( ( !CheckBoxes )
      ||   ( ItemIndex < FirstVisibleItemIndex )
      ||   ( ItemIndex >= Items.Count ) )
      {
        return GR.Math.Rectangle.Empty;
      }
      return new GR.Math.Rectangle( 2 - _ScrollBarH.Value, ( ItemIndex - FirstVisibleItemIndex ) * ItemHeight + 2 + _HeaderHeight, ItemHeight - 4, ItemHeight - 4 );
    }



    public bool GetItemRect( int iItem, int iColumn, out GR.Math.Rectangle rectItem )
    {
      rectItem = GR.Math.Rectangle.Empty;
      if ( ( iItem >= Items.Count )
      ||   ( iItem < FirstVisibleItemIndex ) )
      {
        return false;
      }
      if ( ( iColumn >= Columns.Count )
      &&   ( iColumn != -1 ) )
      {
        return false;
      }

      int     iX = 0;

      if ( iColumn != -1 )
      {
        int  iTempColumn = 0;

        while ( iTempColumn < iColumn )
        {
          iX += Columns[iTempColumn].Width;
          ++iTempColumn;
        }
        rectItem = new GR.Math.Rectangle( iX, (int)( iItem - FirstVisibleItemIndex ) * ItemHeight, Columns[iTempColumn].Width, ItemHeight );
      }
      else
      {
        rectItem.X = 0;
        rectItem.Y = (int)( iItem - FirstVisibleItemIndex ) * ItemHeight;
      }

      if ( rectItem.Bottom < 0 )
      {
        rectItem = GR.Math.Rectangle.Empty;
        return false;
      }
      int maxHeight = ( _ScrollBarH.Visible ) ? ClientRectangle.Height - _ScrollBarH.Height : ClientRectangle.Height;
      if ( rectItem.Top >= maxHeight )
      {
        rectItem = GR.Math.Rectangle.Empty;
        return false;
      }
      if ( rectItem.Top < 0 )
      {
        rectItem = new GR.Math.Rectangle( rectItem.Left, 0, rectItem.Width, rectItem.Height + rectItem.Top );
      }
      rectItem.Offset( 0, HeaderHeight );

      return true;
    }



    public GR.Math.Rectangle GetItemRect( int iItem )
    {
      var rectItem = GR.Math.Rectangle.Empty;
      if ( ( iItem >= Items.Count )
      ||   ( iItem < FirstVisibleItemIndex ) )
      {
        return rectItem;
      }
      rectItem.X      = 0;
      rectItem.Y      = (int)( iItem - FirstVisibleItemIndex ) * ItemHeight;
      rectItem.Width  = _Columns.Sum( c => c.Width );
      rectItem.Height = ItemHeight;

      if ( rectItem.Bottom < 0 )
      {
        return GR.Math.Rectangle.Empty;
      }
      if ( rectItem.Top >= ClientRectangle.Height )
      {
        return GR.Math.Rectangle.Empty;
      }
      if ( rectItem.Top < 0 )
      {
        rectItem = new GR.Math.Rectangle( rectItem.Left, 0, rectItem.Width, rectItem.Height + rectItem.Top );
      }
      rectItem.Offset( 0, HeaderHeight );

      return rectItem;
    }



    private void _ScrollBar_Scroll( ControlBase Sender )
    {
      Scrolled?.Invoke( this );
      Invalidate();
    }



    private void _ScrollBarH_Scroll( ControlBase Sender )
    {
      _DisplayOffsetX = _ScrollBarH.Value;
      Invalidate();
    }



    protected override bool IsInputKey( Keys keyData )
    {
      return true;
    }



    private int _ItemHeight = 15;



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public int ItemHeight
    {
      get
      {
        return _ItemHeight;
      }
      set
      {
        _ItemHeight = (int)( value * DPIHandler.DPIY / 96.0f + 0.5f );
        Invalidate();
      }
    }



    public ListControlItemCollection          Items { get; private set; }
    public ListControlItemIndexCollection     SelectedIndices { get; private set; }
    public ListControlSelectedItemCollection  SelectedItems { get; private set; }
    public ListControlCheckedItemCollection   CheckedItems { get; private set; }
    // used for sorting
    public List<int>                          ItemIndices { get; private set; } = new List<int>();

    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public SelectionMode                      SelectionMode { get; set; }




    [DesignerSerializationVisibility( DesignerSerializationVisibility.Visible )]
    public bool ScrollAlwaysVisible 
    {
      get
      {
        return _ScrollAlwaysVisible;
      }
      set 
      {
        _ScrollAlwaysVisible = value;
        AdjustScrollBars();
        Invalidate(); 
      } 
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
    public int FirstVisibleItemIndex
    {
      get
      {
        return _ScrollBarV.Value;
      }
      set
      {
        if ( value < 0 )
        {
          value = 0;
        }
        if ( value >= Items.Count )
        {
          value = Items.Count - 1;
          if ( value < 0 )
          {
            value = 0;
          }
        }
        if ( _ScrollBarV.Value != value )
        {
          _ScrollBarV.Value = value;
          Invalidate();
        }
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
    public ListControlItem TopItem
    {
      get
      {
        int itemIndex = FirstVisibleItemIndex;
        if ( ( itemIndex == -1 )
        ||   ( itemIndex >= Items.Count ) )
        {
          return null;
        }
        return Items[itemIndex];
      }
      set
      {
        if ( value == null )
        {
          throw new NullReferenceException( "TopItem must be a valid item" );
        }
        int index = Items.IndexOf( value );
        if ( index == -1 )
        {
          throw new ArgumentException( "TopItem must be a valid item of this list" );
        }
        FirstVisibleItemIndex = value.Index;
      }
    }



    private void AdjustScrollBars()
    {
      bool    needVerticalScrollbar   = VerticalScrollbarRequired();
      bool    needHorizontalScrollbar = HorizontalScrollbarRequired();

      int     potentialVScrollWidth = needVerticalScrollbar ? _ScrollBarV.Width : 0;
      int     fullWidth = FullWidth();

      if ( fullWidth > ( ClientSize.Width - potentialVScrollWidth ) )
      {
        _ScrollBarH.Visible = true;
        _ScrollBarH.Bounds = new System.Drawing.Rectangle( 0, ClientSize.Height - _ScrollBarH.Height, ClientSize.Width - potentialVScrollWidth, _ScrollBarH.Height );

        _ScrollBarH.Maximum = fullWidth - ( ClientSize.Width - potentialVScrollWidth );

        float factor = ( ClientSize.Width - potentialVScrollWidth ) / (float)fullWidth;
        _ScrollBarH.SetSliderSize( (int)( ( _ScrollBarH.Width - 2 * 17 ) * factor ) );
        _ScrollBarH.LargeChange = ClientSize.Width;
      }
      else
      {
        _ScrollBarH.Visible = false;
        _DisplayOffsetX     = 0;
      }

      if ( needVerticalScrollbar )
      {
        _ScrollBarV.Visible  = true;

        int vscrollHeight = ClientSize.Height;
        int usableHeight = ClientSize.Height - _HeaderHeight;
        if ( needHorizontalScrollbar )
        {
          usableHeight -= _ScrollBarH.Height;
          vscrollHeight -= _ScrollBarH.Height;
        }
        _ScrollBarV.Bounds = new System.Drawing.Rectangle( ClientSize.Width - _ScrollBarV.Width, 0, _ScrollBarV.Width, vscrollHeight );

        int   visibleItemCount = 1;
        if ( ItemHeight == 0 )
        {
          visibleItemCount = 1;
        }
        else if ( needHorizontalScrollbar )
        {
          visibleItemCount = ( ClientSize.Height - _HeaderHeight - _ScrollBarH.Height ) / ItemHeight;
        }
        else
        {
          visibleItemCount = ( ClientSize.Height - _HeaderHeight ) / ItemHeight;
        }
        int     newMax = Items.Count - visibleItemCount;
        if ( Items.Count == 0 )
        {
          _ScrollBarV.Maximum = 0;
          _ScrollBarV.SetSliderSize( _ScrollBarV.Height - 2 * 17 );
        }
        else
        {

          if ( _ScrollBarV.Value > newMax )
          {
            _ScrollBarV.Value = newMax;
          }
          _ScrollBarV.Maximum = newMax;

          float factor = usableHeight / ( (float)Items.Count * ItemHeight );
          _ScrollBarV.SetSliderSize( (int)( ( _ScrollBarV.Height - 2 * 17 ) * factor ) );
        }
      }
      else
      {
        if ( !_ScrollAlwaysVisible )
        {
          _ScrollBarV.Visible = false;
        }
        _ScrollBarV.Value = 0;
        _ScrollBarV.Maximum = 0;
      }

      _ActualWorkWidth = 0;
      _ActualWorkHeight = 0;
      if ( needVerticalScrollbar )
      {
        _ActualWorkWidth = ClientSize.Width - _ScrollBarV.Width;
      }
      if ( needHorizontalScrollbar )
      {
        _ActualWorkHeight = ClientSize.Height - _ScrollBarH.Height;
      }
    }



    private bool HorizontalScrollbarRequired()
    {
      int fullWidth = FullWidth();  
      if ( VerticalScrollbarRequired() )
      {
        return fullWidth > ( ClientSize.Width - _ScrollBarV.Width );
      }
      return fullWidth > ClientSize.Width;
    }



    protected override void OnSizeChanged( System.EventArgs e )
    {
      base.OnSizeChanged( e );

      AdjustScrollBars();
    }



    private bool VerticalScrollbarRequired()
    {
      if ( Items == null )
      {
        return false;
      }
      return ( Items.Count > VisibleItemCount ) 
          || ( _ScrollAlwaysVisible );
    }



    public int VisibleItemCount
    {
      get
      {
        if ( ItemHeight == 0 )
        {
          return 1;
        }
        if ( _ScrollBarH.Visible )
        {
          return ( ClientSize.Height - _HeaderHeight - _ScrollBarH.Height ) / ItemHeight;
        }
        return ( ClientSize.Height - _HeaderHeight ) / ItemHeight;
      }
    }



    public int UsableItemWidth
    {
      get
      {
        int fullWidth = FullWidth();
        if ( !_ScrollBarV.Visible )
        {
          return Math.Max( fullWidth, ClientSize.Width );
        }
        return Math.Max( fullWidth, ClientSize.Width - _ScrollBarV.Width );
      }
    }



    public int MouseOverItem
    {
      get
      {
        return _MouseOverItem;
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
    public ListControlItem SelectedItem
    {
      get
      {
        if ( _SelectedIndex == -1 )
        {
          return null;
        }
        return Items[_SelectedIndex];
      }
      set
      {
        if ( value == null )
        {
          SelectedIndex = -1;
          return;
        }
        int index = Items.IndexOf( value );
        if ( index == -1 )
        {
          throw new IndexOutOfRangeException( $"SelectedItem, {value} is not in item list" );
        }
        SelectedIndex = index;
      }
    }



    public new void Invalidate()
    {
      if ( _UpdateLocked )
      {
        _RedrawRequired = true;
      }
      else
      {
        base.Invalidate();
      }
    }



    public new void Invalidate( Rectangle rect )
    {
      if ( _UpdateLocked )
      {
        _RedrawRequired = true;
      }
      else
      {
        base.Invalidate( rect );
      }
    }



    [DesignerSerializationVisibility( DesignerSerializationVisibility.Hidden )]
    public int SelectedIndex 
    {
      get
      {
        return _SelectedIndex;
      }
      set
      {
        if ( ( value < -1 )
        ||   ( value >= Items.Count ) )
        {
          throw new IndexOutOfRangeException( $"SelectedIndex {value} is invalid, only {Items.Count} items exist" );
        }
        // TODO - clear multi selection! 
        if ( _SelectedIndex != value )
        {
          SelectedItems.Clear();
          SelectedIndices.Clear();

          _SelectedIndex = value;
          if ( _SelectedIndex != -1 )
          {
            Items[_SelectedIndex]._Selected = true;
            SelectedItems.Add( Items[_SelectedIndex] );
            SelectedIndices.Add( _SelectedIndex );
          }

          SelectedIndexChanged?.Invoke( this );
          if ( _SelectedIndex == -1 )
          {
            return;
          }
          if ( _SelectedIndex < FirstVisibleItemIndex )
          {
            _ScrollBarV.Value = _SelectedIndex;
            Invalidate();
          }
          else if ( _SelectedIndex >= FirstVisibleItemIndex + VisibleItemCount )
          {
            _ScrollBarV.Value = Math.Max( 0, _SelectedIndex - VisibleItemCount + 1 );
            Invalidate();
          }
          else if ( _SelectedIndex != -1 )
          {
            Invalidate( GetItemRect( _SelectedIndex ) );
          }
        }
      }
    }



    public int MouseOverColumn
    {
      get 
      { 
        return _MouseOverColumn; 
      }
    }



    public int PushedColumn
    {
      get
      {
        if ( _pushedColumn )
        {
          return _selectedColumn;
        }
        return -1;
      }
    }



    public int SelectedColumn
    {
      get
      {
        return _selectedColumn;
      }
    }



    private int FullWidth()
    {
      return _Columns.Sum( c => c.Width );
    }



    protected override void OnControlEvent( ControlEvent Event )
    {
      switch ( Event.Type )
      {
        case ControlEvent.EventType.SET_CURSOR:
          {
            if ( HitTest( new Point( Event.MouseX, Event.MouseY ), out var hitTestResult, out var item, out var subItem ) )
            {
              if ( ( hitTestResult == HitTestResult.HEADER_SIZE_LEFT )
              ||   ( hitTestResult == HitTestResult.HEADER_SIZE_RIGHT ) )
              {
                SetCursor( CursorType.CURSOR_V_SPLIT );
                Event.Handled = true;
                return;
              }
            }
          }
          break;
        case ControlEvent.EventType.FOCUS_LOST:
          Invalidate();
          break;
        case ControlEvent.EventType.FOCUSED:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_ENTER:
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_WHEEL:
          if ( ( _ScrollBarH.Visible )
          &&   ( _ScrollBarH.Bounds.Contains( Event.MouseX, Event.MouseY ) ) )
          {
            _ScrollBarH.RaiseControlEvent( Event );
          }
          else if ( _ScrollBarV.Visible )
          {
            _ScrollBarV.RaiseControlEvent( Event );
          }
          break;
        case ControlEvent.EventType.MOUSE_UPDATE:
          if ( ( Event.MouseButtons & 1 ) == 0 )
          {
            _MouseButtonReleased = true;
          }
          else if ( ( _MouseDownItem != null )
          &&        ( Items.IndexOf( _MouseDownItem ) != -1 )
          &&        ( ( Math.Abs( _MouseDownPos.X - Event.MouseX ) >= 5 )
          ||          ( Math.Abs( _MouseDownPos.Y - Event.MouseY ) >= 5 ) ) )
          {
            OnItemDrag( Event.MouseButtons, _MouseDownItem );
          }
          if ( !_pushedColumn )
          {
            if ( _draggingColumn )
            {
              if ( _selectedColumn != -1 )
              {
                int   newWidth = Event.MouseX - GetHeaderRect( _selectedColumn ).Left + _DisplayOffsetX;
                if ( newWidth < 5 )
                {
                  newWidth = 5;
                }
                Columns[_selectedColumn].Width = newWidth;
                AdjustScrollBars();
                Invalidate();
                break;
              }
            }

            int newMouseOverColumn = -1;
            if ( HitTest( new Point( Event.MouseX, Event.MouseY ), out var hitTestResult, out var item, out var subItem ) )
            {
              if ( hitTestResult == HitTestResult.HEADER_COLUMN )
              {
                newMouseOverColumn = subItem;
              }
              else
              {
                newMouseOverColumn = -1;
              }
              if ( !_draggingColumn )
              {
                int   itemBelow = ItemIndexFromPosition( Event.MouseX, Event.MouseY );
                if ( itemBelow != _MouseOverItem )
                {
                  if ( _MouseOverItem != -1 )
                  {
                    Invalidate( GetItemRect( _MouseOverItem ) );
                  }
                  _MouseOverItem = itemBelow;
                  if ( _MouseOverItem != -1 )
                  {
                    Invalidate( GetItemRect( _MouseOverItem ) );
                  }
                }
              }
            }
            else
            {
              if ( _MouseOverItem != -1 )
              {
                Invalidate( GetItemRect( _MouseOverItem ) );
              }
              _MouseOverItem = -1;
            }
            if ( _MouseOverColumn != newMouseOverColumn )
            {
              if ( _MouseOverColumn != -1 )
              {
                Invalidate( GetHeaderRect( _MouseOverColumn ) );
              }
              _MouseOverColumn = newMouseOverColumn;
              if ( _MouseOverColumn != -1 )
              {
                Invalidate( GetHeaderRect( _MouseOverColumn ) );
              }
            }
          }
          break;
        case ControlEvent.EventType.MOUSE_LEAVE:
          if ( _MouseOverItem != -1 )
          {
            Invalidate( GetItemRect( _MouseOverItem ) );
            _MouseOverItem = -1;
          }
          if ( _MouseOverColumn != -1 )
          {
            Invalidate( GetHeaderRect( _MouseOverColumn ) );
            _MouseOverColumn = -1;
          }
          Invalidate();
          break;
        case ControlEvent.EventType.MOUSE_DOUBLE_CLICK:
          if ( ( Event.MouseButtons & 1 ) != 0 )
          {
            if ( HitTest( new Point( Event.MouseX, Event.MouseY ), out var hitTestResult, out var item, out var subItem ) )
            {
              switch ( hitTestResult )
              {
                case HitTestResult.ITEM:
                  if ( item != -1 )
                  {
                    SelectedIndex = item;
                    ItemActivate?.Invoke( this );
                  }
                  break;
                case HitTestResult.HEADER_SIZE_LEFT:
                  if ( subItem > 0 )
                  {
                    AutoSizeColumn( subItem - 1 );
                  }
                  break;
                case HitTestResult.HEADER_SIZE_RIGHT:
                  AutoSizeColumn( subItem );
                  break;
              }
            }
          }
          break;
        case ControlEvent.EventType.MOUSE_DOWN:
          {
            Focus();
            _MouseDownPos = new Point( Event.MouseX, Event.MouseY );
            _MouseDownItem = null;
            if ( HitTest( new Point( Event.MouseX, Event.MouseY ), out var hitTestResult, out var item, out var subItem ) )
            {
              if ( ( Event.MouseButtons & 1 ) == 1 )
              {
                if ( hitTestResult == HitTestResult.ITEM_CHECK )
                {
                  Items[item].Checked = !Items[item].Checked;
                  CheckChanged?.Invoke( this );
                  Invalidate( GetItemRect( item ) );
                }
                else if ( ( hitTestResult == HitTestResult.HEADER_SIZE_LEFT )
                ||        ( hitTestResult == HitTestResult.HEADER_SIZE_RIGHT ) )
                {
                  Capture = true;
                  _draggingColumn = true;
                  _selectedColumn = subItem;
                  if ( hitTestResult == HitTestResult.HEADER_SIZE_LEFT )
                  {
                    --_selectedColumn;
                  }
                  return;
                }
                else if ( hitTestResult == HitTestResult.HEADER_COLUMN )
                {
                  if ( AllowSort )
                  {
                    _selectedColumn = subItem;
                    _pushedColumn = true;
                    Invalidate();
                  }
                  return;
                } 
                if ( hitTestResult == HitTestResult.ITEM )
                {
                  if ( _MouseOverItem != SelectedIndex )
                  {
                    if ( ( Event.ControlPressed )
                    &&   ( !Event.ShiftPressed ) )
                    {
                      if ( ( _MouseOverItem != -1 )
                      &&   ( _MouseOverItem < Items.Count )
                      &&   ( !Items[MouseOverItem].GroupHeader ) )
                      {
                        Items[MouseOverItem].Selected = !Items[MouseOverItem].Selected;
                      }
                    }
                    else if ( Event.ShiftPressed )
                    {
                      if ( ( item != -1 )
                      &&   ( SelectedIndex != -1 ) )
                      {
                        int min = item;
                        int max = SelectedIndex;
                        if ( min > max )
                        {
                          min = SelectedIndex;
                          max = item;
                        }
                        if ( !Event.ControlPressed )
                        {
                          SelectedItems.Clear();
                        }
                        for ( int i = min; i <= max; ++i )
                        {
                          if ( !Items[i].GroupHeader )
                          {
                            Items[i].Selected = true;
                          }
                        }
                      }
                    }
                    else
                    {
                      if ( ( _MouseOverItem == -1 )
                      ||   ( !Items[_MouseOverItem].GroupHeader ) )
                      {
                        SelectedIndex = _MouseOverItem;
                      }
                    }
                  }
                  else if ( Event.ControlPressed )
                  {
                    if ( ( _MouseOverItem != -1 )
                    &&   ( _MouseOverItem < Items.Count )
                    &&   ( !Items[MouseOverItem].GroupHeader ) )
                    {
                      Items[MouseOverItem].Selected = !Items[MouseOverItem].Selected;
                    }
                  }
                  if ( ( item != -1 )
                  &&   ( !Items[item].GroupHeader ) )
                  {
                    _MouseDownItem = Items[item];
                  }
                  Capture = true;
                }
              }

              if ( ( Event.MouseButtons & 2 ) == 2 )
              {
                if ( ( item != -1 )
                &&   ( !Items[item].Selected )
                &&   ( !Items[item].GroupHeader ) )
                {
                  SelectedIndex = item;
                }
              }
            }
          }
          break;
        case ControlEvent.EventType.MOUSE_UP:
          {
            Capture = false;
            _MouseButtonReleased = true;
            _MouseDownItem = null;
            if ( HitTest( new Point( Event.MouseX, Event.MouseY ), out var hitTestResult, out var item, out var subItem ) )
            {
              MouseClick?.Invoke( this, Event );
              if ( ( Event.MouseButtons & 1 ) == 0 )
              {
                if ( _pushedColumn )
                {
                  _pushedColumn = false;
                  if ( ( hitTestResult == HitTestResult.HEADER_COLUMN )
                  &&   ( _selectedColumn == _MouseOverColumn ) )
                  {
                    OnColumnClicked( _selectedColumn );
                  }
                  _selectedColumn = -1;
                  Invalidate();
                  return;
                }
                Invalidate();
              }
            }
            if ( _pushedColumn )
            {
              _pushedColumn = false;
              Invalidate();
            }
            if ( _draggingColumn )
            {
              _draggingColumn = false;
              _selectedColumn = -1;
              AdjustScrollBars();
              Invalidate();
              return;
            }
          }
          break;
        case ControlEvent.EventType.KEY_DOWN:
          if ( Event.Key == Keys.Down )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            && ( Items.Count > 0 ) )
            {
              newIndex = 0;
            }
            else if ( _SelectedIndex + 1 < Items.Count )
            {
              newIndex = _SelectedIndex + 1;
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.Up )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            && ( Items.Count > 0 ) )
            {
              newIndex = Items.Count - 1;
            }
            else if ( _SelectedIndex > 0 )
            {
              newIndex = _SelectedIndex - 1;
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.PageUp )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            && ( Items.Count > 0 ) )
            {
              newIndex = Items.Count - 1;
            }
            else
            {
              newIndex = Math.Max( 0, _SelectedIndex - VisibleItemCount + 1 );
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.PageDown )
          {
            int   newIndex = _SelectedIndex;
            if ( ( _SelectedIndex == -1 )
            && ( Items.Count > 0 ) )
            {
              newIndex = 0;
            }
            else
            {
              newIndex = Math.Min( Items.Count - 1, _SelectedIndex + VisibleItemCount - 1 );
            }
            if ( newIndex != _SelectedIndex )
            {
              SelectedIndex = newIndex;
            }
          }
          else if ( Event.Key == Keys.Home )
          {
            if ( Items.Count > 0 )
            {
              if ( _SelectedIndex != 0 )
              {
                SelectedIndex = 0;
              }
            }
          }
          else if ( Event.Key == Keys.End )
          {
            if ( Items.Count > 0 )
            {
              if ( _SelectedIndex + 1 != Items.Count )
              {
                SelectedIndex = Items.Count - 1;
              }
            }
          }
          else if ( Event.Key == Keys.Enter )
          {
            if ( SelectedIndex != -1 )
            {
              ItemActivate?.Invoke( this );
            }
          }
          break;
        case ControlEvent.EventType.KEY_UP:
          if ( Focused )
          {
            if ( Event.Key == Keys.Space )
            {
            }
          }
          break;
      }
      base.OnControlEvent( Event );
    }



    private void OnItemDrag( uint mouseButtons, ListControlItem item )
    {
      if ( !_MouseButtonReleased )
      {
        return;
      }
      _MouseButtonReleased = false;

      MouseButtons buttons = MouseButtons.None;
      if ( ( mouseButtons & 1 ) != 0 )
      {
        buttons |= MouseButtons.Left;
      }
      if ( ( mouseButtons & 2 ) != 0 )
      {
        buttons |= MouseButtons.Right;
      }
      if ( ( mouseButtons & 4 ) != 0 )
      {
        buttons |= MouseButtons.Middle;
      }
      ItemDrag?.Invoke( this, new ItemDragEventArgs( buttons, item ) );
    }



    private void AutoSizeColumn( int columnIndex )
    {
      if ( ( columnIndex < 0 )
      &&   ( columnIndex >= _Columns.Count ) )
      {
        return;
      }
      var column = _Columns[columnIndex];

      int   maxWidth = MeasureText( column.Name, Font ).Width;
      foreach ( var item in Items )
      {
        maxWidth = Math.Max( MeasureText( item.SubItems[columnIndex].Text, Font ).Width, maxWidth );
      }
      if ( column.Width != maxWidth )
      {
        column.Width = maxWidth;
        Invalidate();
      }
    }



    private void OnColumnClicked( int selectedColumn )
    {
      if ( selectedColumn == _sortColumn )
      {
        if ( _sortOrder == SortOrder.ASCENDING )
        {
          _sortOrder = SortOrder.DESCENDING;
        }
        else
        {
          _sortOrder = SortOrder.ASCENDING;
        }
      }
      else
      {
        _sortColumn = selectedColumn;
        _sortOrder = SortOrder.ASCENDING;
      }

      _insideColumnClickHandler = true;

      ColumnClicked?.Invoke( this );

      _insideColumnClickHandler = false;
      SortItems();
    }



    public int ItemIndexFromPosition( int X, int Y )
    {
      if ( ( X < 0 )
      ||   ( X >= UsableItemWidth )
      ||   ( Y < 0 )
      ||   ( Y >= ClientSize.Height ) )
      {
        return -1;
      }
      if ( Y < HeaderHeight )
      {
        return -1;
      }
      int   itemIndex = FirstVisibleItemIndex + ( Y - HeaderHeight ) / ItemHeight;
      if ( itemIndex >= Items.Count )
      {
        return -1;
      }
      return itemIndex;
    }



    protected override void OnPaint( ControlRenderer Renderer )
    {
      Renderer.RenderListControl();
    }



    private int IndexOfItem( ListControlItem Item )
    {
      int     index = 0;
      foreach ( var item in Items )
      {
        if ( item == Item )
        {
          return index;
        }
        ++index;
      }
      return -1;
    }



    internal void SelectItem( ListControlItem Item )
    {
      if ( !SelectedItems.Contains( Item ) )
      {
        SelectedItems.Add( Item );
      }
      if ( !SelectedIndices.Contains( Item.Index ) )
      {
        SelectedIndices.Add( Item.Index );
      }
      if ( _SelectedIndex == -1 )
      {
        _SelectedIndex = Item.Index;
      }
      Invalidate( GetItemRect( Item.Index ) );
    }



    internal void UnselectItem( ListControlItem Item )
    {
      if ( SelectedItems.Contains( Item ) )
      {
        SelectedItems.Remove( Item );
      }
      if ( SelectedIndices.Contains( Item.Index ) )
      {
        SelectedIndices.Remove( Item.Index );
      }
      if ( _SelectedIndex == Item.Index )
      {
        _SelectedIndex = -1;
      }
      Invalidate( GetItemRect( Item.Index ) );
    }



    internal void ItemModified( int itemIndex )
    {
      Invalidate( GetItemRect( itemIndex ) );
    }



    internal void FixItemIndices()
    {
      int   itemIndex = 0;
      foreach ( var item in Items )
      {
        item._Index = itemIndex;
        ++itemIndex;
      }
    }



    internal void ItemsModified()
    {
      FixItemIndices();
      foreach ( var item in Items )
      {
        if ( item.Selected )
        {
          if ( _SelectedIndex != item.Index )
          {
            _SelectedIndex = item.Index;
            break;
          }
        }
      }
      AdjustScrollBars();
      Invalidate();
    }



    public void BeginUpdate()
    {
      _UpdateLocked = true;
      _RedrawRequired = false;
    }



    public void EndUpdate()
    {
      if ( _UpdateLocked )
      {
        _UpdateLocked = false;
        if ( _RedrawRequired )
        {
          Invalidate();
        }
      }
    }



    internal void ColumnsModified()
    {
      AdjustScrollBars();
      Invalidate();
    }



    public void EnsureVisible( int index )
    {
      if ( ( index < 0 )
      ||   ( index >= Items.Count ) )
      {
        return;
      }
      if ( index < FirstVisibleItemIndex )
      {
        _ScrollBarV.Value = index;
        Invalidate();
      }
      else if ( index >= FirstVisibleItemIndex + VisibleItemCount )
      {
        _ScrollBarV.Value = Math.Max( 0, index - VisibleItemCount + 1 );
        Invalidate();
      }
    }



    public bool RaiseDrawSubItem( ControlRenderer renderer, int itemIndex, int subItemIndex, GR.Math.Rectangle rcItem )
    {
      if ( DrawSubItem == null )
      {
        return false;
      }
      foreach ( ListControlDrawSubItemHandler handler in DrawSubItem.GetInvocationList() )
      {
        if ( !handler( this, renderer, Items[itemIndex], subItemIndex, rcItem ) )
        {
          return false;
        }
      }

      DrawSubItem.Invoke( this, renderer, Items[itemIndex], subItemIndex, rcItem );
      return true;
    }



    public bool RaiseDrawItemImage( ControlRenderer renderer, int itemIndex, GR.Math.Rectangle rcItem )
    {
      if ( DrawItemImage == null )
      {
        return false;
      }
      DrawItemImage.Invoke( this, renderer, rcItem.Left, rcItem.Top, Items[itemIndex] );
      return true;
    }



  }



}