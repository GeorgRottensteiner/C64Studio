using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;
#if NET5_0_OR_GREATER
using System.Runtime.Versioning;
#endif


namespace Tiny64
{
#if NET5_0_OR_GREATER
    [SupportedOSPlatform("windows")]
#endif
  public unsafe class Display : IDisplay
	{
		private Control     _TargetControl = null;
		private Bitmap      _Screen;
		private uint[]			_ColorValues = new uint[17];
		private Color[]     _Colors = new Color[17];

		private Rectangle		_bitmapRect = new Rectangle( 0, 0, 504, 312 );
		private uint[]      _pixels = new uint[504 * 312];

    private volatile bool     _DisplayWasUpdated = true;


		// PAL      size = 403 * 312
		// NTSC#1   size = 411 * 262
		// NTSC#2   size = 418 * 263



		public unsafe Display( Control Target )
		{
			_ColorValues[0] = 0xff000000;
			_ColorValues[1] = 0xffffffff;
			_ColorValues[2] = 0xff8B4131;
			_ColorValues[3] = 0xff7BBDC5;
			_ColorValues[4] = 0xff8B41AC;
			_ColorValues[5] = 0xff6AAC41;
			_ColorValues[6] = 0xff3931A4;
			_ColorValues[7] = 0xffD5DE73;
			_ColorValues[8] = 0xff945A20;
			_ColorValues[9] = 0xff5A4100;
			_ColorValues[10] = 0xffBD736A;
			_ColorValues[11] = 0xff525252;
			_ColorValues[12] = 0xff838383;
			_ColorValues[13] = 0xffACEE8B;
			_ColorValues[14] = 0xff7B73DE;
			_ColorValues[15] = 0xffACACAC;
			_ColorValues[16] = 0xff80ff80;
			for ( int i = 0; i < 16; ++i )
			{
				_Colors[i] = GR.Color.Helper.FromARGB( _ColorValues[i] );
			}

			_Screen = new Bitmap( 504, 312, PixelFormat.Format32bppArgb );

			for ( int i = 504 * 312 - 1; i >= 0; i-- )
			{
				_pixels[i] = 0xffffff;
			}
			SetTarget( Target );
		}



		public unsafe void SetPixel( int X, int Y, byte Color )
		{
			// defensive bounds check - palette holds 17 entries, clamp invalid colors to black
			if ( Color >= 17 )
			{
				Color = 0;
			}
			if ( ( X < 0 ) || ( X >= 504 ) || ( Y < 0 ) || ( Y >= 312 ) )
			{
				return;
			}
			_pixels[X + Y * 504] = _ColorValues[Color];
		}



		public void SetTarget( Control Control )
		{
			_TargetControl = Control;
		}



		public unsafe void Flush()
		{
			_TargetControl?.BeginInvoke( new DrawDelegate( DrawAsync ), _Screen );
		}



		private void DrawAsync( Bitmap bmp )
		{
      if ( _TargetControl.Visible )
      {
        if ( _DisplayWasUpdated )
        {
          _DisplayWasUpdated = false;
          _TargetControl.Invoke( new DrawDelegate( Draw ), bmp );
        }
      }
		}



		private delegate void DrawDelegate( Bitmap bmp );

		private unsafe void Draw( Bitmap bmp )
		{
      _DisplayWasUpdated = true;

      BitmapData data = bmp.LockBits( _bitmapRect, ImageLockMode.WriteOnly, bmp.PixelFormat );
      try
      {
        for ( int y = 0; y < 312; ++y )
        {
          uint* row = (uint*)( (byte*)data.Scan0.ToPointer() + y * data.Stride );
          for ( int x = 0; x < 504; ++x )
          {
            row[x] = _pixels[y * 504 + x];
          }
        }
      }
      finally
      {
        bmp.UnlockBits( data );
      }

			Graphics g = _TargetControl.CreateGraphics();
			g.DrawImage( bmp, 0, 0 );

			//g.FillRectangle( _clearBrush, 0, 400, 50, 50 );
			//g.DrawString( _fps.ToString(), _font, _brush, 0, 400 );
		}
	}

}
