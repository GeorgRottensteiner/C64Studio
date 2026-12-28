using Common.Formats;
using System;

namespace RetroDevStudio
{
  internal class AssemblerKeyWordAttribute : Attribute
  {
    public AssemblerKeyWordAttribute( string keyword )
    {
      Keyword = keyword;
    }

    public string Keyword { get; }

  }
}