# Text-Based Adventure Game

A short console adventure in C# called "The Sunken Bell". You start on a foggy dock at dawn and choose what to do by typing a number and pressing Enter. Taking the lantern opens up the marsh path, and your choices lead to one of a few endings.

This is a small learning project: one short story with a handful of choices, no inventory system, no saving, and no randomness. A full run takes a minute or two.

## Build and run

This is a .NET Framework 4.8 project, so it builds and runs on Windows.

1. Install [Visual Studio 2022](https://visualstudio.microsoft.com/) with the
   ".NET desktop development" workload.
2. Open `Text_Based_Adventure_Game\Text_Based_Adventure_Game.sln`.
3. Press F5 to build and run.

From a Developer PowerShell for Visual Studio, the equivalent commands are:

```powershell
msbuild Text_Based_Adventure_Game\Text_Based_Adventure_Game.sln /p:Configuration=Release
.\Text_Based_Adventure_Game\bin\Release\Text_Based_Adventure_Game.exe
```

## Project layout

- `Text_Based_Adventure_Game/Program.cs` - the whole game: the story text, the choices, and the endings.
