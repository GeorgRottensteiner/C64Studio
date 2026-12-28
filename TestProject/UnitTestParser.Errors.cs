using Microsoft.VisualStudio.TestTools.UnitTesting;
using RetroDevStudio.Parser;
using System;
using System.Collections.Generic;
using System.Linq;
using static RetroDevStudio.Parser.AssemblerSettings;

namespace TestProject
{
  [TestClass]
  public class ParserExpectedErrors
  {
    [TestMethod]
    public void TestScrXorWithText()
    {
      string source = @"*=$0801
                       !scrxor 17";

      var parser = new RetroDevStudio.Parser.ASMFileParser();
      parser.SetAssemblerType( RetroDevStudio.Types.AssemblerType.C64_STUDIO );

      var config = new RetroDevStudio.Parser.CompileConfig();
      config.OutputFile = "test.prg";
      config.TargetType = RetroDevStudio.Types.CompileTargetType.PRG;
      config.Assembler = RetroDevStudio.Types.AssemblerType.C64_STUDIO;

      var code = RetroDevStudio.Types.ErrorCode.OK;

      Assert.IsFalse( parser.Parse( source, null, config, null, out RetroDevStudio.Types.ASM.FileInfo asmFileInfo ) );

      foreach ( var entry in asmFileInfo.Messages.Values )
      {
        code = entry.Code;
        break;
      }

      Assert.AreEqual( 1, parser.Errors );
      Assert.AreEqual( RetroDevStudio.Types.ErrorCode.E1000_SYNTAX_ERROR, code );
    }


  }
}
