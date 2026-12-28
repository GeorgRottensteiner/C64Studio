using System;
using System.Diagnostics;
using System.Linq;
using LibGit2Sharp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using RetroDevStudio.Types;

namespace TestProject
{
  [TestClass]
  public partial class TestAssemblerC64Studio : TestAssemblerBase
  {
    /*
    [TestMethod]
    [DataRow( "tmp/include_macro.asm", "a2fda9519d0004a90f9d00d8a2fea9589d0004a90e9d00d8a2ffa95a9d0004a90d9d00d860" )]
    [DataRow( "tmp/bytewordrta.asm", "1941cce2fce1fc" )]
    [DataRow( "tmp/block.asm", "02ff02" )]
    public void AssembleTMP( string sourceFile, string expectedData )
    {
      var result = TestAssemblerBase.AssembleFromFile( AssemblerType.C64_STUDIO, sourceFile, 
              out GR.Collections.MultiMap<int, RetroDevStudio.Parser.ParserBase.ParseMessage> messages, 
              out RetroDevStudio.Types.ASM.FileInfo info );

      Assert.AreEqual( expectedData.ToUpper(), result.ToString() );
    }*/



  }
}
