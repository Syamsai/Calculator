# Calculator (WPF, MVVM)

A Windows desktop calculator with **Trigonometric** and **Programmer** modes. It is built with **WPF** on **.NET Framework 4.7.2**, follows the **MVVM** pattern, uses the **Unity** container for dependency injection and has **xUnit** tests for its services.

## Features

### Trigonometric mode (opens on startup)
- Basic arithmetic: `+ − × ÷`, sign toggle, decimal point, `C` and `AC`.
- Trigonometric functions: `sin`, `cos`, `tan`, `cosec`, `sec` and `cot`. Input is in degrees and converted to radians internally.
- Hyperbolic functions: `sinh`, `cosh`, `tanh`, `cosech`, `sech` and `coth`.

### Programmer mode
- **HEX / DEC / OCT / BIN** number systems. The keypad enables only the digits that are valid for the selected base, and a binary readout is shown alongside.
- Conversions between bases.
- Bitwise operations: `AND`, `OR`, `XOR`, `NOT`, `NAND`, `NOR`.
- Left and right shifts, **1's complement** and **2's complement**, for hex, octal, binary and decimal input.

Use the **Mode** button to switch between the two modes.

## Architecture

```
Calculator/
├── Calculator.sln
├── Calculator/                 # WPF app (views and view models)
│   ├── TrigonometricWindow / ProgrammerWindow (.xaml)
│   ├── TrigonometricViewModel / ProgrammerViewModel
│   ├── ViewModelBase, RelayCommand    # MVVM infrastructure
│   └── State.cs                        # accumulator and current function/number system
├── Calculator.Services.Core/   # interfaces: IArithmeticServices, ITrigonometricServices, IProgrammerServices
├── Calculator.Services/        # implementations of the service interfaces
└── Calculator.Tests/           # xUnit tests for every service
```

View models receive their services from a Unity container (`container.Resolve<TrigonometricViewModel>()`). This keeps the calculation logic separate from the UI and easy to unit test.

## Getting started

Prerequisites: Windows and Visual Studio 2019 or later, with the **.NET desktop development** workload.

1. Open `Calculator/Calculator.sln`.
2. Restore NuGet packages (Unity, xUnit).
3. Set **Calculator** as the startup project and press **F5**.
4. Run the tests from **Test → Test Explorer**. They use `xunit.runner.visualstudio`.

## Roadmap

- Byte-flip and word-flip buttons exist in Programmer mode but are not implemented yet.
