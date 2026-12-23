# Taskbar Cat

A tiny cat that lives on your Windows taskbar. Poke it, pet it, feed it, or leave it alone and it will find something to do.

![The cat meows, turns around, sneezes and jumps when its tail is touched](docs/touch.gif)

It is drawn entirely in code, with no image files. The cat is about 40 pixels tall when sitting, and it never takes focus away from the window you are working in.

The menu and the cat's few words are in Turkish. It says *miyav*.

## What you can do

| Do this | The cat |
| --- | --- |
| Click it | Looks at you and meows |
| Keep clicking | Swats you, then turns its back and sulks |
| Move the mouse over it | Purrs, and rolls over if you keep going |
| Click its belly | Swats you, of course |
| Click its nose | Sneezes |
| Click its tail | Jumps, puffs up and runs away |
| Drag it | Dangles by the scruff, then lands on its feet |
| Wiggle the cursor near it | Stalks the cursor, then pounces |
| Throw the ball of yarn | Chases it and bats it around until it gets bored |

Right-click the cat for the menu:

| Menu item | Meaning |
| --- | --- |
| Pisi pisi (yanıma gel) | Call the cat to the cursor |
| Mama ver | Drop a fish for it, even while it sleeps |
| Lazer tut | Turn the cursor into a laser dot for 30 seconds, or until you click |
| Yumak | Show or hide the yarn |
| Windows ile başlasın | Start with Windows |
| Çıkış | Quit |

| Yarn | Food |
| --- | --- |
| ![The cat chasing a ball of yarn](docs/yarn.gif) | ![The cat running to a fish and eating it](docs/food.gif) |

Left alone, it grooms, yawns, strolls, curls up to sleep and, once in a while, sprints across the screen for no reason. If you come back after more than five minutes away, it stretches and greets you.

## Running it

You need Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
dotnet run --project Kedi.csproj
```

To build a single `Kedi.exe` in `dist/` (it needs the .NET 10 Desktop Runtime):

```powershell
dotnet publish Kedi.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o dist
```

To run the tests, which play with the cat in fast-forward without opening a window:

```powershell
dotnet run --project test
```

## How it works

- **Poses are numbers.** Every pose is a set of joint positions, and the cat always eases from its current pose to the next one, so any action can interrupt any other.
- **Turning has real depth.** Body parts have a position in depth. They are projected at the current angle and drawn from back to front, so the cat turns through a front view instead of flipping like paper. The shading is still 2D.
- **Clicks pass through.** The cat is drawn on a transparent window, and its empty pixels let clicks reach whatever is behind it.

| File | Contents |
| --- | --- |
| `Cat.cs` | Poses, moods and behaviour |
| `Painter.cs` | Drawing |
| `App.cs` | Windows, mouse input and the menu |
| `LayerWindow.cs`, `Native.cs` | Transparent window and Windows API calls |

Code comments are in Turkish.

## Privacy

The cat makes no network connections. To know when you have been away, it asks Windows how long ago the last input was. It does not see which keys you press.

## Known limits

- It lives on the primary monitor only, and hides while a fullscreen app is in front.
- There is no sound.
- CPU use has not been optimised. On one laptop it measured between 10% and 40% of a single core.
