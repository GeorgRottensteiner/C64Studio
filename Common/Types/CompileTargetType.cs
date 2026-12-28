using Common.Formats;
using System.ComponentModel;

namespace RetroDevStudio.Types
{
  public enum CompileTargetType
  {
    [Description( "None" )]
    NONE,
    [Description( "Plain" )]
    [DefaultFileExtension( ".bin" )]
    [MediaType( MediaType.TAPE )]
    [AssemblerKeyWord( "PLAIN" )]
    PLAIN,
    [Description( "PRG (CBM)" )]
    [DefaultFileExtension( ".prg" )]
    [MediaType( MediaType.TAPE )]
    [AssemblerKeyWord( "CBM" )]
    PRG,
    [Description( "T64 Tape Image" )]
    [DefaultFileExtension( ".t64" )]
    [MediaType( MediaType.TAPE )]
    [AssemblerKeyWord( "T64" )]
    T64,
    [Description( "8k Cartridge Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, false, 0, 0, 8192, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "CART8BIN" )]
    CARTRIDGE_8K_BIN,
    [Description( "8k Cartridge CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, true, 0, 0, 8192, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "CART8CRT" )]
    CARTRIDGE_8K_CRT,
    [Description( "16k Cartridge Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, false, 0, 0, 16384, 0, 0x8000, 0x4000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "CART16BIN" )]
    CARTRIDGE_16K_BIN,
    [Description( "16k Cartridge CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, true, 0, 0, 16384, 0, 0x8000, 0x4000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "CART16CRT" )]
    CARTRIDGE_16K_CRT,
    [Description( "D64 Disk Image" )]
    [AdditionalArgumentCount( 2, 0 )]
    [DefaultFileExtension( ".d64" )]
    [MediaType( MediaType.DISK )]
    [AssemblerKeyWord( "D64" )]
    D64,
    [Description( "Magic Desk Cartridge 64k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, false, 0, 1, 65536, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESKBIN" )]
    CARTRIDGE_MAGICDESK_BIN_64K,
    [Description( "Magic Desk Cartridge 64k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, true, 0, 1, 65536, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESKCRT" )]
    CARTRIDGE_MAGICDESK_CRT_64K,
    [Description( "TAP Tape Image" )]
    [DefaultFileExtension( ".tap" )]
    [MediaType( MediaType.TAPE )]
    [AssemblerKeyWord( "TAP" )]
    TAP,
    [Description( "Easyflash Cartridge Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.EASYFLASH, false, 1, 0, 2 * 524288, 2, 0x8000, 0xa000, 0x2000, false )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "EASYFLASHBIN" )]
    CARTRIDGE_EASYFLASH_BIN,
    [Description( "Easyflash Cartridge CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.EASYFLASH, true, 1, 0, 2 * 524288, 2, 0x8000, 0xa000, 0x2000, false )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "EASYFLASHCRT" )]
    CARTRIDGE_EASYFLASH_CRT,
    [Description( "RGCD Cartridge Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.RGCD, false, 0, 1, 65536, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "RGCDBIN" )]
    CARTRIDGE_RGCD_BIN,
    [Description( "RGCD Cartridge CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.RGCD, true, 0, 1, 65536, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "RGCDCRT" )]
    CARTRIDGE_RGCD_CRT,
    [Description( "GMOD2 Cartridge Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.GMOD2, false, 0, 1, 524288, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "GMOD2BIN" )]
    CARTRIDGE_GMOD2_BIN,
    [Description( "GMOD2 Cartridge CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.GMOD2, true, 0, 1, 524288, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "GMOD2CRT" )]
    CARTRIDGE_GMOD2_CRT,

    [Description( "D81 Disk Image" )]
    [AdditionalArgumentCount( 2, 0 )]
    [DefaultFileExtension( ".d81" )]
    [MediaType( MediaType.DISK )]
    [AssemblerKeyWord( "D81" )]
    D81,
    [Description( "Ultimax Cartridge 4k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, false, 1, 0, 4096, 0, 0xF000, 0x1000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "ULTIMAX4BIN" )]
    CARTRIDGE_ULTIMAX_4K_BIN,
    [Description( "Ultimax Cartridge 4k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, true, 1, 0, 4096, 0, 0xF000, 0x1000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "ULTIMAX4CRT" )]
    CARTRIDGE_ULTIMAX_4K_CRT,
    [Description( "Ultimax Cartridge 8k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, false, 1, 0, 8192, 0, 0xE000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "ULTIMAX8BIN" )]
    CARTRIDGE_ULTIMAX_8K_BIN,
    [Description( "Ultimax Cartridge 8k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, true, 1, 0, 8192, 0, 0xE000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "ULTIMAX8CRT" )]
    CARTRIDGE_ULTIMAX_8K_CRT,
    [Description( "Ultimax Cartridge 16k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, false, 1, 0, 16384, 0, 0x8000, 0xe000, 0x2000, true )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "ULTIMAX16BIN" )]
    CARTRIDGE_ULTIMAX_16K_BIN,
    [Description( "Ultimax Cartridge 16k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.CRT, true, 1, 0, 16384, 0, 0x8000, 0xe000, 0x2000, true )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "ULTIMAX16CRT" )]
    CARTRIDGE_ULTIMAX_16K_CRT,
    [Description( "Magic Desk Cartridge 32k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, false, 0, 1, 32768, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK32BIN" )]
    CARTRIDGE_MAGICDESK_BIN_32K,
    [Description( "Magic Desk Cartridge 32k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, true, 0, 1, 32768, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK32CRT" )]
    CARTRIDGE_MAGICDESK_CRT_32K,
    [Description( "Magic Desk Cartridge 128k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, false, 0, 1, 65536 * 2, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK128BIN" )]
    CARTRIDGE_MAGICDESK_BIN_128K,
    [Description( "Magic Desk Cartridge 128k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, true, 0, 1, 65536 * 2, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK128CRT" )]
    CARTRIDGE_MAGICDESK_CRT_128K,
    [Description( "Magic Desk Cartridge 256k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, false, 0, 1, 65536 * 4, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK256BIN" )]
    CARTRIDGE_MAGICDESK_BIN_256K,
    [Description( "Magic Desk Cartridge 256k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, true, 0, 1, 65536 * 4, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK256CRT" )]
    CARTRIDGE_MAGICDESK_CRT_256K,
    [Description( "Magic Desk Cartridge 512k Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, false, 0, 1, 65536 * 8, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK512BIN" )]
    CARTRIDGE_MAGICDESK_BIN_512K,
    [Description( "Magic Desk Cartridge 512k CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, true, 0, 1, 65536 * 8, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK512CRT" )]
    CARTRIDGE_MAGICDESK_CRT_512K,
    [Description( "Magic Desk Cartridge 1M Binary" )]
    [DefaultFileExtension( ".bin" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, false, 0, 1, 65536 * 16, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK1MBIN" )]
    CARTRIDGE_MAGICDESK_BIN_1M,
    [Description( "Magic Desk Cartridge 1M CRT" )]
    [DefaultFileExtension( ".crt" )]
    [CartridgeCRTSettings( CartridgeCRTID.MAGIC_DESK, true, 0, 1, 65536 * 16, 0, 0x8000, 0x2000 )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "MAGICDESK1MCRT" )]
    CARTRIDGE_MAGICDESK_CRT_1M,

    [Description( "CPC DSK Disk Image" )]
    [DefaultFileExtension( ".dsk" )]
    [MediaType( MediaType.DISK )]
    [AssemblerKeyWord( "DSK" )]
    DSK,
    [Description( "NES Cartridge (iNES)" )]
    [AdditionalArgumentCount( 0, 4 )]
    [DefaultFileExtension( ".nes" )]
    [MediaType( MediaType.CARTRIDGE )]
    [AssemblerKeyWord( "CARTNES" )]
    CARTRIDGE_NES,
    [Description( "P (ZX81)" )]
    [DefaultFileExtension( ".p" )]
    [MediaType( MediaType.TAPE )]
    P_ZX81
  }



}