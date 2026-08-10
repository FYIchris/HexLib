using HexLib.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace HexLib.Demo.ViewModels
{
    public class MainVm
    {
        public HexGridVm HexGridVm { get; } = new();
        public HexMapVm HexMapVm { get; } = new();
        //public HexBlobVm HexBlobVm { get; } = new();
    }
}
