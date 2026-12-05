# RuntimeSharp

**A proof of concept exploring runtime C# compilation and dynamic WPF execution.**

RuntimeSharp is an experimental C# / WPF project that explores compiling and executing C# code at runtime using Roslyn.

The goal is to investigate how .NET applications can dynamically generate and execute functionality without requiring the main application to be recompiled.

## Current Capabilities

- Runtime C# compilation using Roslyn
- In-memory assembly compilation
- Dynamic assembly loading
- Reflection-based class discovery and instantiation
- Runtime creation of WPF windows
- Dynamic generation of WPF controls
- Interactive event handling in dynamically compiled interfaces

## Technology Stack

- C#
- .NET 10
- WPF
- Microsoft.CodeAnalysis (Roslyn)
- System.Reflection
- System.Runtime.Loader

## How It Works

The current proof of concept demonstrates the following pipeline:

1. Define C# source code.
2. Parse the source using Roslyn.
3. Compile the source into an in-memory assembly.
4. Load the generated assembly at runtime.
5. Discover the dynamically compiled class using Reflection.
6. Instantiate the class and display the generated WPF window.

## Example

RuntimeSharp can dynamically compile a WPF window containing controls such as:

- StackPanel
- TextBlock
- Button

Even button event handlers can be compiled and executed as part of the dynamically generated interface.

## Project Status

**Proof of Concept (PoC)**

The initial implementation successfully demonstrates runtime C# compilation, assembly loading, and dynamic WPF window creation.

This project is currently experimental. Further development may explore:

- Editable runtime code editor
- Dynamic XAML loading
- Improved assembly dependency resolution
- Dynamic module replacement
- Assembly unloading
- Plugin architecture

## Purpose

This project is an opportunity to explore Roslyn, Reflection, assembly loading, and the flexibility of the .NET runtime.

## License

MIT
