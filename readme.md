# GUID Generator Console App

## Overview

This repository contains a simple C# console application (`Hello/Program.cs`) that generates GUIDs for quick experimentation with both version 4 (random) and version 7 (time-ordered) identifiers. Command-line arguments let you choose the GUID version and the number of values to emit.

## Requirements

- .NET SDK 9.0.x or compatible

## Getting Started

```bash
cd Hello
dotnet restore   # only needed the first time or after dependency changes
dotnet build     # optional; dotnet run builds implicitly
```

## Usage

```bash
dotnet run -- [version] [count]
```

- `version`: `v4` (default) or `v7`. The app is case-insensitive and also accepts `4` or `7`.
- `count`: positive integer determining how many GUIDs to print (default `3`).

### Examples

```bash
# Default: three v4 GUIDs
dotnet run

# Generate five version 7 GUIDs
dotnet run -- v7 5

# Explicitly request 10 version 4 GUIDs
dotnet run -- 4 10
```

The program prints the resolved version/count, warns when invalid arguments are supplied, and then lists the generated GUIDs labeled as `Secret 1`, `Secret 2`, etc.

## Notes

- On some macOS setups the .NET runtime may log `CSSM_ModuleLoad()` warnings before the actual program output; they are harmless for this sample.
- `Guid.CreateVersion7()` requires .NET 9 or later. If you only need random identifiers you can remove that code path and rely on `Guid.NewGuid()`.
