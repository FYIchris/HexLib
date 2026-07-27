using HexLib.Demo.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;

namespace HexLib.Demo
{
    public class IncreaseCommand(HexVm vm) : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public void Execute(object? parameter)
        {
            if (parameter is string param)
            {
                switch (param)
                {
                    case "HexSizeX": vm.HexSizeX = Increment(vm.HexSizeX, true); break;
                    case "HexSizeY": vm.HexSizeY = Increment(vm.HexSizeY, true); break;
                    case "LayoutSizeX": vm.LayoutSizeX = Increment(vm.LayoutSizeX); break;
                    case "LayoutSizeY": vm.LayoutSizeY = Increment(vm.LayoutSizeY); break;
                    case "OriginX": vm.OriginX = Increment(vm.OriginX); break;
                    case "OriginY": vm.OriginY = Increment(vm.OriginY); break;
                }
            }
        }

        private string Increment(string property, bool skipZero = false)
        {
            var val = Convert.ToInt32(property);
            if (val == -1 && skipZero) val++;
            return (++val).ToString();
        }

        public bool CanExecute(object? parameter) => true;
    }

    public class DecreaseCommand(HexVm vm) : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public void Execute(object? parameter)
        {
            if (parameter is string param)
            {
                switch (param)
                {
                    case "HexSizeX": vm.HexSizeX = Decrement(vm.HexSizeX, true); break;
                    case "HexSizeY": vm.HexSizeY = Decrement(vm.HexSizeY, true); break;
                    case "LayoutSizeX": vm.LayoutSizeX = Decrement(vm.LayoutSizeX); break;
                    case "LayoutSizeY": vm.LayoutSizeY = Decrement(vm.LayoutSizeY); break;
                    case "OriginX": vm.OriginX = Decrement(vm.OriginX); break;
                    case "OriginY": vm.OriginY = Decrement(vm.OriginY); break;
                }
            }
        }

        private string Decrement(string property, bool skipZero = false)
        {
            var val = Convert.ToInt32(property);
            if (val == 1 && skipZero) val--;
            return (--val).ToString();
        }

        public bool CanExecute(object? parameter) => true;
    }
}
