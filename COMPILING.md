# Compiling and Testing

This guide shows how to build, test, and run the FlixelGDX Debugger on your own computer. It is a normal
.NET desktop app, so you do not need anything unusual: the .NET SDK and Git are enough.

## Table of contents

1. [Prerequisites](#prerequisites)
2. [Getting the source](#getting-the-source)
3. [Building](#building)
4. [Running the tests](#running-the-tests)
5. [Checking code style](#checking-code-style)
6. [Running the app](#running-the-app)
7. [Trying it with a game](#trying-it-with-a-game)
8. [Building a release package](#building-a-release-package)
9. [Troubleshooting](#troubleshooting)

## Prerequisites

- **The .NET 10 SDK.** Download it from [dotnet.microsoft.com](https://dotnet.microsoft.com/download). The
  repository pins the SDK in `global.json` (10.0.100, rolling forward to a newer feature band), so check
  your install with:

  ```sh
  dotnet --version
  ```

- **Git**, to clone the repository.
- **An IDE (optional).** Rider, Visual Studio, and VS Code with the C# Dev Kit all open `FlixelDebugger.slnx`.
  Rider and ReSharper read the formatting rules from `.editorconfig`, the same ones `dotnet format` uses.
- **`adb` (optional).** Only needed to connect an Android device with the **Connect Android device** button.

You do not need Java or the FlixelGDX framework to build the debugger. You only need a FlixelGDX game when
you want to see the app show real data (see [Trying it with a game](#trying-it-with-a-game)).

## Getting the source

```sh
git clone https://github.com/flixelgdx/flixelgdx-debugger.git
cd flixelgdx-debugger
```

If you are contributing, fork the repository first, clone your fork, and add the upstream remote, as
described in the framework's
[CONTRIBUTING.md](https://github.com/flixelgdx/flixelgdx/blob/master/CONTRIBUTING.md).

## Building

```sh
dotnet build
```

Warnings are errors in this repository, so a clean build means the analyzers and style rules passed too.
Builds use a single worker on purpose (`Directory.Build.rsp`), so they stay friendly to older computers. They
can take a little longer, and that is expected.

## Running the tests

```sh
dotnet test
```

Tests use [xUnit v3](https://xunit.net/) on Microsoft.Testing.Platform, which `global.json` turns on for
`dotnet test`. To run just one test project, pass its folder:

```sh
dotnet test tests/FlixelDebugger.Core.Tests
```

## Checking code style

Before you push, run:

```sh
dotnet format
dotnet format --verify-no-changes
```

The first command fixes most style problems. The second one fails if anything is still off, and is what CI
runs. `dotnet format` does not wrap long lines, so also make sure no `.cs` or `.axaml` line is longer than
100 characters. This is the same check CI runs, and it should print nothing:

```sh
git ls-files -z '*.cs' '*.axaml' | LC_ALL=C.UTF-8 xargs -0 grep -nP '^.{101,}$'
```

See [CONTRIBUTING.md](CONTRIBUTING.md) for the full list of conventions.

## Running the app

```sh
dotnet run --project src/FlixelDebugger.App
```

The app starts its server on launch, on port **6510** (`ws://127.0.0.1:6510/`). You can change the port, and
turn on the MCP server for AI agents, in **Debug > Settings...**.

## Trying it with a game

1. Start the debugger.
2. Run a FlixelGDX game in debug mode. On desktop, that is the JVM option `-Dflixel.mode=debug`.
3. The game connects by itself and its panels appear. If the debugger is not running yet, the game retries
   every 2 seconds.

For an Android device, forward the port over USB first:

```sh
adb reverse tcp:6510 tcp:6510
```

The **Connect Android device** button in the app does this for you.

## Building a release package

Releases are built by the **Release** workflow (`.github/workflows/release.yml`). To build a self-contained,
single-file package yourself, for example for Linux x64:

```sh
dotnet publish src/FlixelDebugger.App/FlixelDebugger.App.csproj \
  -c Release -r linux-x64 --self-contained \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -o out/linux-x64
```

Replace `linux-x64` with another runtime identifier such as `win-x64`, `linux-arm64`, `win-arm64`, or
`osx-arm64`.

## Troubleshooting

- **"The SDK was not found" or a version error.** Run `dotnet --version`. It must be 10.0.100 or a newer
  10.0 SDK. Install the .NET 10 SDK if it is older.
- **The build stops on a warning.** Warnings are errors here. Read the message, fix the cause, and if you must
  silence one, add a short comment saying why.
- **`dotnet format --verify-no-changes` fails.** Run `dotnet format`, then commit the result.
- **The line length check prints lines.** Wrap them by hand and run the check again.
- **The app says the port is in use.** Another program (or a second debugger) is using port 6510. Close it, or
  pick a different port in **Debug > Settings...** and set the same port in your game.
- **The game never connects.** Check that the game runs in debug mode, that both sides use the same port,
  and, on Android, that you ran `adb reverse` for it.
- **The build is slow.** The single build worker is on purpose. Leave `Directory.Build.rsp` alone.
