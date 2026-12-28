using Common.Formats;
using System;

namespace RetroDevStudio
{
  internal class CartridgeCRTSettingsAttribute : Attribute
  {
    public CartridgeCRTSettingsAttribute( CartridgeCRTID cartID, bool requiresCRTHeader, byte exRom, byte game, int cartSize,
                                          ushort romType, ushort startAddress, ushort sliceSize )
    {
      CartID = cartID;
      RequiresCRTHeader = requiresCRTHeader;
      ExRom = exRom;
      Game = game;
      RomType = romType;
      StartAddress = startAddress;
      SecondaryStartAddress = -1;
      SliceSize = sliceSize;
      UltimaxCartridge = false;
      CartSize = cartSize;
    }

    public CartridgeCRTSettingsAttribute( CartridgeCRTID cartID, bool requiresCRTHeader, byte exRom, byte game, int cartSize, 
                                          ushort romType, ushort startAddress, ushort secondaryStartAddress, ushort sliceSize, bool ultimaxCart )
    {
      CartID = cartID;
      RequiresCRTHeader = requiresCRTHeader;
      ExRom = exRom;
      Game = game;
      RomType = romType;
      StartAddress = startAddress;
      SecondaryStartAddress = secondaryStartAddress;
      SliceSize = sliceSize;
      UltimaxCartridge = ultimaxCart;
      CartSize = cartSize;
    }

    public CartridgeCRTID CartID  { get; }
    public bool RequiresCRTHeader { get; }
    public byte ExRom { get; }
    public byte Game { get; }
    public ushort RomType { get; }
    public ushort StartAddress { get; }
    public int SecondaryStartAddress { get; }
    public ushort SliceSize { get; }
    public int CartSize { get; }
    public bool UltimaxCartridge { get; }


  }
}