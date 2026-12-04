# FutOopSample.20221209

**Learn object-oriented programming (OOP) by watching small programs get refactored, one step at a time.**

[日本語版 README はこちら (README.jp.md)](README.jp.md)

This repository holds teaching samples for an OOP seminar. Each sample is a small, working program: a ball animation, a block-breaker game and a mini CAD drawing tool. It is kept as a **series of snapshots**. Every numbered file or project is a complete, runnable program that improves on the one before it, so you can compare any two neighbours and see exactly what one refactoring step changed and why.

---

## Table of contents

1. [Key points of this repository](#key-points-of-this-repository)
2. [What's inside](#whats-inside)
3. [Requirements](#requirements)
4. [Manual](#manual)
   - [Step 1: Get the code](#step-1-get-the-code)
   - [Step 2: Run the JavaScript samples](#step-2-run-the-javascript-samples)
   - [Step 3: Build and run the C# MiniCad projects](#step-3-build-and-run-the-c-minicad-projects)
   - [Step 4: Run the Python samples](#step-4-run-the-python-samples)
   - [Step 5: Use the slide deck](#step-5-use-the-slide-deck)
   - [Step 6: Recommended learning path](#step-6-recommended-learning-path)
   - [Step 7: Hands-on exercise: add a rectangle to MiniCad.05 and MiniCad.06](#step-7-hands-on-exercise-add-a-rectangle-to-minicad05-and-minicad06)
   - [Troubleshooting](#troubleshooting)
5. [Class diagrams (JavaScript samples)](#class-diagrams-javascript-samples)
6. [License](#license)

---

## Key points of this repository

| Point | What it means for you |
|---|---|
| **Step-by-step refactoring** | Code is never shown only in its final form. You start from procedural code (`BlockBreaker.Original.html`) or an empty form (`MiniCad.00`), and each step introduces one OOP idea. |
| **Every step runs** | Each step is a separate, complete program. Open or run any of them and compare it with the previous one. |
| **The same ideas in three languages** | Similar designs are implemented in JavaScript, C# (WinForms) and Python (tkinter), which shows that OOP concepts don't depend on the language. |
| **A deliberate "bad" example** | `MiniCad.06` behaves **exactly** like `MiniCad.05` but drops the Command pattern. Putting them side by side shows what OOP actually buys you. |
| **Ready-made lecture material** | `Documents/MiniCad.Comparison.pptx` is a 4-slide deck comparing MiniCad.05 and MiniCad.06, with speaker notes. |

### OOP concepts and where to find them

| Concept | Where to look |
|---|---|
| Encapsulation (grouping data with the behaviour that uses it) | `BlockBreaker.OOP.1`–`.5`: global variables and functions become the `Canvas`, `Ball`, `Paddle` and `Brick` classes |
| Small value objects | `BlockBreaker.OOP.6`: `Point`, `Size`, `Rectangle` and `Circle` replace loose `x`/`y`/`width` numbers |
| Separation of concerns (Model / View / Controller) | `MiniCad.02`–`MiniCad.05`: `Models/`, `Views/`, `Controllers/` and `ViewModels/` |
| Inheritance and polymorphism | `MiniCad.04`–`.05`: `Figure` → `DotFigure` / `LineFigure` / `CircleFigure`, and `Command` → `AddDotCommand` / … |
| Command pattern and delegation | `MiniCad.05`: mouse input goes (via `MainForm`) to `CommandManager`, which forwards it to the current `Command` |
| Null Object pattern | `MiniCad.04`–`.05`: `NullCommand` means "no command selected", so no null checks are needed |
| Dependency on interfaces | `MiniCad.05`: `View` knows only `ICommand`, so commands can change or be added without touching `View` |

---

## What's inside

```
FutOopSample.20221209/
├── OOP.Samples.JavaScript/   Single-file HTML samples (open in a browser, no build needed)
│   ├── BallSample.html               Bouncing balls (click to add a ball)
│   ├── BlockBreaker.Original.html    Procedural block breaker (the starting point)
│   ├── BlockBreaker.OOP.1–6.html     The same game refactored into classes, step by step
│   ├── MiniCad.0.html                Mini CAD written with functions only (procedural)
│   └── MiniCad.html                  The same mini CAD written with classes (OOP)
├── MiniCad.00 … MiniCad.06/  C# WinForms projects (.NET 9), one per refactoring step
├── Python/                   tkinter ports: BlockBreaker.OOP.6.py, MiniCad.py
├── Documents/                Slide deck (MiniCad.Comparison.pptx) and its template (my.potx)
└── FutOopSample.20221209.sln Visual Studio solution containing all the C# projects
```

### The JavaScript series

| File | What changes |
|---|---|
| `BlockBreaker.Original.html` | Starting point: procedural code based on the [MDN 2D breakout game tutorial](https://developer.mozilla.org/ja/docs/Games/Tutorials/2D_Breakout_game_pure_JavaScript). Everything is global variables and functions. |
| `BlockBreaker.OOP.1.html` | Drawing-surface code is moved into a `Canvas` class. |
| `BlockBreaker.OOP.2.html` | The ball becomes a `Ball` class. |
| `BlockBreaker.OOP.3.html` | `Ball` takes over its own behaviour (`move`, `reset`, `xTurn`, `yTurn`). |
| `BlockBreaker.OOP.4.html` | `Paddle`, `Brick` and `Bricks` classes are added. |
| `BlockBreaker.OOP.5.html` | The remaining game logic moves into a `BlockBreakerGame` class. No global functions are left. |
| `BlockBreaker.OOP.6.html` | Small value classes (`Point`, `Size`, `Rectangle`, `Circle`) make the code read like the problem domain. |
| `BallSample.html` | A compact example of `Vector2`, `Ball`, `BallSet` and `Program` working together. |
| `MiniCad.0.html` → `MiniCad.html` | The same drawing tool written procedurally and then with classes (shapes, figures, commands, view, controller). |

### The C# MiniCad series

| Project | What changes |
|---|---|
| `MiniCad.00` | A bare WinForms `Form1`. |
| `MiniCad.01` | The form is renamed `MainForm` and moved into the `Views/` folder. |
| `MiniCad.02` | Adds a `Model` component, a `View` user control and a **File → Exit** menu: the first split between data and display. |
| `MiniCad.03` | The `View` draws the `Figure`s it gets from the `Model` (through `DataContext`). |
| `MiniCad.04` | Adds `Controllers/` with the **Command pattern** (`ICommand`, `Command`, `NullCommand`, `AddDotCommand`, `CommandManager`). **Figure → Dot** works. The Line and Circle menu items exist but don't do anything yet. |
| `MiniCad.05` | Adds lines and circles (`AddLineCommand`, `AddCircleCommand`), rubber-band previews, `ViewModels/ShapeViewModel` (drawing code kept out of the model) and `Helpers/Geometry`. **The reference OOP design.** |
| `MiniCad.06` | **Comparison version.** It behaves exactly like 05, but has no `CommandManager` or `Command` classes. `View` decides everything itself with `switch (mode)`. |

---

## Requirements

| To run… | You need |
|---|---|
| JavaScript samples | Any modern browser (Edge, Chrome, Firefox, Safari). `MiniCad.0.html` and `MiniCad.html` load Bootstrap from a CDN, so they need an internet connection. |
| C# MiniCad projects | **Windows** with the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0). Visual Studio 2022 (17.12 or later) with the ".NET desktop development" workload is recommended. WinForms does not run on macOS or Linux. |
| Python samples | Python 3 with tkinter (included in the python.org installers for Windows and macOS). |
| Slide deck | Microsoft PowerPoint (or any app that opens `.pptx` files). |
| Git (optional) | Needed only to clone the repository. You can download a ZIP instead. |

---

## Manual

### Step 1: Get the code

**Option A: Git**

```bash
git clone https://github.com/Fujiwo/FutOopSample.20221209.git
cd FutOopSample.20221209
```

**Option B: ZIP**

1. Open <https://github.com/Fujiwo/FutOopSample.20221209> in your browser.
2. Click **Code** → **Download ZIP**.
3. Extract the ZIP file to any folder.

### Step 2: Run the JavaScript samples

There is nothing to install or build.

1. Open the `OOP.Samples.JavaScript` folder.
2. Double-click an `.html` file, or drag it into a browser window.
3. Use the sample:

   | Sample | How to use it |
   |---|---|
   | `BallSample.html` | Click the canvas to add bouncing balls. |
   | `BlockBreaker.*.html` | Move the paddle with the **← / →** arrow keys or the mouse. Clear all the bricks to win. |
   | `MiniCad.0.html`, `MiniCad.html` | Pick a shape from the **Figure** menu (Free Line, Line, Rectangle or Circle), then **drag** on the canvas to draw it. Use the **Color** and **Line Width** menus to change the style. |

4. To study the code, open the same file in a text editor (Visual Studio Code is recommended). All the code is in one inline `<script>` element.
5. To see what one step changed, compare two neighbouring files. For example, in VS Code select both `BlockBreaker.OOP.4.html` and `BlockBreaker.OOP.5.html`, then right-click → **Compare Selected**.

### Step 3: Build and run the C# MiniCad projects

**With Visual Studio (recommended)**

1. Double-click `FutOopSample.20221209.sln` to open it in Visual Studio 2022.
2. In **Solution Explorer**, right-click the project you want (for example `MiniCad.05`) → **Set as Startup Project**.
3. Press **F5** (or **Debug → Start Debugging**).
4. Use the app (all three figures work in MiniCad.05 and MiniCad.06; MiniCad.04 supports only Dot):

   | Action | How |
   |---|---|
   | Draw a dot | **Figure → Dot**, then click on the canvas. |
   | Draw a line | **Figure → Line**, click the start point, move the mouse (a preview follows the cursor), then click the end point. |
   | Draw a circle | **Figure → Circle**, click the centre, move the mouse to set the radius, then click. |
   | Quit | **File → Exit**. |

   Choosing a menu item again cancels a half-finished line or circle.

**With the command line**

Open a terminal (PowerShell or Command Prompt) in the repository folder:

```powershell
dotnet build FutOopSample.20221209.sln     # build every project
dotnet run --project MiniCad.05            # run one project
dotnet run --project MiniCad.06
```

> **WSL users:** the Linux `dotnet` cannot build `-windows` targets. Call the Windows SDK instead, for example
> `"/mnt/c/Program Files/dotnet/dotnet.exe" build MiniCad.06/MiniCad.06.csproj`.

**Class diagrams for the C# projects**

- `MiniCad.0x/ClassDiagram.cd`: open it in Visual Studio. This needs the "Class Designer" component, which you can add with the Visual Studio Installer.
- `MiniCad.0x/plantuml/`: PlantUML diagrams generated by the VS Code *csharp2plantuml* extension. `include.puml.png` is a pre-rendered image.

### Step 4: Run the Python samples

```bash
python Python/BlockBreaker.OOP.6.py   # block breaker (← / → keys or the mouse)
python Python/MiniCad.py              # mini CAD (Figure → Line, then drag to draw)
```

On macOS or Linux, use `python3` instead of `python`. If you get `ModuleNotFoundError: No module named 'tkinter'` on Debian or Ubuntu, run `sudo apt install python3-tk`.

### Step 5: Use the slide deck

`Documents/MiniCad.Comparison.pptx` is a 4-slide deck built on the `Documents/my.potx` template:

| # | Slide | Message |
|---|---|---|
| 1 | MiniCad.06: View does everything | Class diagram: one `View` holds all the state and all the decisions. |
| 2 | MiniCad.06: all processing is in View | A 3 × 3 table (click / move / paint × dot / line / circle) inside one class. Adding a rectangle means editing 4 places. |
| 3 | MiniCad.05: delegation and polymorphism | Class diagram: `View` → `ICommand` ← `CommandManager` → `Command` ← concrete commands. |
| 4 | Changes and additions don't affect View | Changing `AddLineCommand` or adding `AddRectangleCommand` leaves `View` and `CommandManager` untouched. |

The talking points, including which source lines to show, are in each slide's **speaker notes**. To read them, use **View → Notes** in PowerPoint.

### Step 6: Recommended learning path

1. **Feel the problem.** Read `BlockBreaker.Original.html`. Note how many global variables every function depends on.
2. **Encapsulation.** Walk through `BlockBreaker.OOP.1` → `.5`. At each step ask: *which data and which functions moved into which class, and why?*
3. **Value objects.** Compare `BlockBreaker.OOP.5` with `.6`.
4. **Procedural vs OOP at a larger scale.** Compare `MiniCad.0.html` with `MiniCad.html`.
5. **Architecture.** Run `MiniCad.00` → `MiniCad.05` in order and look at how the folders (`Models`, `Views`, `Controllers`, `ViewModels`) appear.
6. **Why bother?** Compare `MiniCad.05` with `MiniCad.06` using the slide deck, then do the exercise in Step 7.
7. **Same ideas, other languages.** Read the Python ports.

### Step 7: Hands-on exercise: add a rectangle to MiniCad.05 and MiniCad.06

Add a **Figure → Rectangle** command (click one corner, then the opposite corner) to both projects, and count what you had to touch.

| | MiniCad.05 (OOP) | MiniCad.06 (no Command pattern) |
|---|---|---|
| Model | Add `Rectangle` shape and `RectangleFigure` | Same |
| Drawing | Add a `case` to `ShapeViewModel.Draw` | Same |
| Input handling | **Add one new class, `AddRectangleCommand`.** No existing class changes. | **Edit `View` in 4 places:** the `DrawingMode` enum and the `switch` statements in click, mouse-move and paint. |
| Menu | One menu item and one line in `MainForm` | One menu item and one line in `MainForm` |

The point to take away: in MiniCad.05, `View` and `CommandManager` don't change at all, because they depend only on `ICommand` (the Open/Closed Principle). In MiniCad.06, every new or changed command means editing `View`. If you forget one of the four places, the code still compiles, but the program doesn't work correctly.

### Troubleshooting

| Problem | Solution |
|---|---|
| `NETSDK1045: The current .NET SDK does not support targeting .NET 9.0` | Install the .NET 9 SDK, or update Visual Studio to 17.12 or later. |
| The C# projects don't build on macOS, Linux or WSL | WinForms needs Windows. On WSL, use `dotnet.exe` from Windows (see Step 3). |
| `MiniCad.html` has no menu bar styling and the menus don't open | Bootstrap is loaded from a CDN. Check your internet connection. |
| The block breaker ignores the keyboard | Click inside the page first so that it has keyboard focus. |
| The Python samples fail with `No module named 'tkinter'` | Install tkinter (`sudo apt install python3-tk`), or use the python.org installer. |

---

## Class diagrams (JavaScript samples)

These Mermaid diagrams give an overview of the class designs. GitHub renders them automatically. They summarize the design, so a few member names may differ from the source. When in doubt, the source code is the reference.

### BallSample.html

```mermaid
classDiagram
    class Vector2 {
        +x: number
        +y: number
        +Vector2(x: number, y: number)
    }

    class Ball {
        +position: Vector2
        +velocity: Vector2
        +radius: number
        +color: string
        +Ball(position: Vector2, velocity: Vector2, radius: number, color: string)
        +draw(context: CanvasRenderingContext2D): void
        +move(size: Vector2): void
    }

    class BallSet {
        +balls: Ball[]
        +BallSet()
        +add(ball: Ball): void
        +draw(context: CanvasRenderingContext2D): void
        +move(size: Vector2): void
    }

    class Program {
        -canvas: HTMLCanvasElement
        -context: CanvasRenderingContext2D
        -ballSet: BallSet
        +Program()
        +draw(): void
        +onClickCanvas(position: Vector2): void
        +createBall(): Ball
        +static createBallWithPosition(position: Vector2): Ball
        +toRelativePosition(position: Vector2): Vector2
    }

    BallSet --> Ball
    Program --> BallSet
    Program --> Vector2
    Ball --> Vector2
```

### BlockBreaker.OOP.1.html

#### Class Diagram

```mermaid
classDiagram
    class Canvas {
        -canvasElement: HTMLElement
        -context: CanvasRenderingContext2D
        +Canvas(canvasId: string)
        +width: number
        +height: number
        +offsetLeft: number
        +clear(): void
    }
```

### BlockBreaker.OOP.5.html

#### Class Diagram

```mermaid
classDiagram
    class Canvas {
        - canvasElement
        - context
        + get width()
        + get height()
        + get offsetLeft()
        + clear()
        + drawCircle(x, y, radius, fillStyle)
        + drawRectangle(x, y, width, height, fillStyle)
        + drawText(text, x, y, font, fillStyle)
    }

    class Ball {
        + static radius
        - x0
        - y0
        - dx0
        - dy0
        - x
        - y
        - dx
        - dy
        + constructor(x, y, dx, dy)
        + reset()
        + xTurn()
        + yTurn()
        + move()
        + moveTo(x, y)
        + draw(canvas)
    }

    class Paddle {
        + static height
        + static width
        - x0
        - x
        + constructor(maxWidth)
        + draw(canvas)
        + moveTo(x)
        + moveRight()
        + moveLeft()
        + reset()
    }

    class Brick {
        + static width
        + static height
        - x
        - y
        - status
        + constructor(x, y)
        + moveTo(x, y)
        + draw(canvas)
    }

    class Bricks {
        + static rowCount
        + static columnCount
        + static offsetTop
        + static offsetLeft
        + static padding
        - bricks
        + constructor()
        + draw(canvas)
        + collisionDetection(ball, score)
    }

    class BlockBreakerGame {
        - canvas
        - ball
        - paddle
        - bricks
        - score
        - lives
        - rightPressed
        - leftPressed
        + constructor()
        + drawScore(canvas, score)
        + drawLives(canvas, lives)
        + keyDownHandler(e)
        + keyUpHandler(e)
        + mouseMoveHandler(e)
        + draw(canvas)
        + moveBall()
        + movePaddle()
    }

    BlockBreakerGame --> Canvas
    BlockBreakerGame --> Ball
    BlockBreakerGame --> Paddle
    BlockBreakerGame --> Bricks
    Bricks "1" --> "*" Brick
```

### BlockBreaker.OOP.6.html

#### Class Diagram

```mermaid
classDiagram
    class Size {
        +width: number
        +height: number
        +Size(width: number, height: number)
        +clone(): Size
    }

    class Point {
        +x: number
        +y: number
        +Point(x: number, y: number)
        +clone(): Point
        +plusEqual(size: Size): void
    }

    class Rectangle {
        +leftTop: Point
        +size: Size
        +Rectangle(leftTop: Point, size: Size)
    }

    class Circle {
        +center: Point
        +radius: number
        +Circle(center: Point, radius: number)
    }

    class Canvas {
        -canvasElement: HTMLElement
        -context: CanvasRenderingContext2D
        +Canvas(canvasId: string)
        +size: Size
        +offsetLeft: number
        +clear(): void
        +drawCircle(circle: Circle, fillStyle: string): void
        +drawRectangle(rectangle: Rectangle, fillStyle: string): void
        +drawText(text: string, point: Point, font: string, fillStyle: string): void
    }

    class Ball {
        +position0: Point
        +velocity0: Size
        +position: Point
        +velocity: Size
        +Ball(position: Point, velocity: Size)
        +reset(): void
        +xTurn(): void
        +yTurn(): void
        +move(): void
        +moveTo(position: Point): void
        +draw(canvas: Canvas): void
    }

    class Paddle {
        +x0: number
        +x: number
        +Paddle(maxWidth: number)
        +draw(canvas: Canvas): void
        +moveTo(x: number): void
        +moveRight(): void
        +moveLeft(): void
        +reset(): void
    }

    class Brick {
        +position: Point
        +status: number
        +Brick(position: Point)
        +moveTo(position: Point): void
        +draw(canvas: Canvas): void
    }

    class Bricks {
        +bricks: Brick[][]
        +Bricks()
        +draw(canvas: Canvas): void
        +collisionDetection(ball: Ball, score: number): number
    }

    class BlockBreakerGame {
        +canvas: Canvas
        +ball: Ball
        +paddle: Paddle
        +bricks: Bricks
        +score: number
        +lives: number
        +rightPressed: boolean
        +leftPressed: boolean
        +BlockBreakerGame()
        +drawScore(canvas: Canvas, score: number): void
        +drawLives(canvas: Canvas, lives: number): void
        +keyDownHandler(e: KeyboardEvent): void
        +keyUpHandler(e: KeyboardEvent): void
        +mouseMoveHandler(e: MouseEvent): void
        +draw(canvas: Canvas): void
        +moveBall(): void
        +movePaddle(): void
    }

    Canvas --> Size
    Canvas --> Point
    Canvas --> Circle
    Canvas --> Rectangle
    Ball --> Point
    Ball --> Size
    Paddle --> Point
    Paddle --> Size
    Brick --> Point
    Brick --> Size
    Bricks "1" --> "*" Brick
    Bricks --> Point
    Bricks --> Size
    BlockBreakerGame --> Canvas
    BlockBreakerGame --> Ball
    BlockBreakerGame --> Paddle
    BlockBreakerGame --> Bricks
    BlockBreakerGame --> Point
    BlockBreakerGame --> Size
```

### MiniCad.html

#### Class Diagram

```mermaid
classDiagram
    class Shape {
        <<abstract>>
        +draw(context: CanvasRenderingContext2D): void
    }

    class Canvas {
        -canvasElement: HTMLElement
        -context: CanvasRenderingContext2D
        +Canvas(canvasId: string)
        +clear(): void
        +drawShape(shape: Shape): void
    }

    class FigureSetting {
        +strokeStyle: string
        +lineWidth: number
        +clone: FigureSetting
    }

    class Figure {
        <<abstract>>
        +draw(canvas: Canvas): void
    }

    class MouseEventAdapter {
        +onMouseDown(event: MouseEvent): void
        +onMouseMove(event: MouseEvent): void
        +onMouseUp(event: MouseEvent): void
    }

    class CadData {
        +figures: Figure[]
        +CadData()
        +addFigure(figure: Figure): void
        +removeFigure(figure: Figure): void
    }

    class Command {
        <<abstract>>
        +execute(): void
        +undo(): void
    }

    class FigureCommand {
        <<abstract>>
        +figure: Figure
        +FigureCommand(figure: Figure)
        +execute(): void
        +undo(): void
    }

    class CommandManager {
        +commands: Command[]
        +CommandManager()
        +executeCommand(command: Command): void
        +undo(): void
    }

    class Controller {
        +canvas: Canvas
        +cadData: CadData
        +commandManager: CommandManager
        +Controller(canvas: Canvas, cadData: CadData, commandManager: CommandManager)
        +onMouseDown(event: MouseEvent): void
        +onMouseMove(event: MouseEvent): void
        +onMouseUp(event: MouseEvent): void
    }

    class CadView {
        +canvas: Canvas
        +CadView(canvas: Canvas)
        +draw(cadData: CadData): void
    }

    class MainMenu {
        +MainMenu()
        +initialize(): void
    }

    class Program {
        +main(): void
    }

    Canvas --> Shape
    FigureCommand <|-- Command
    CommandManager o--> Command
    Controller --> CadData
    Controller --> CommandManager
    CadView o--> Canvas
    CadView --> CadData
    CadData "1" o--> "*" Figure
    CadData o--> FigureSetting
    Figure --> Canvas
    Figure o--> Shape
    Figure o--> FigureSetting
    Program o--> MainMenu
    Program o--> Controller
    Program o--> CadView
    Program o--> CadData
    Program o--> CommandManager
```

```mermaid
classDiagram
    class Shape {
        <<abstract>>
        +draw(context: CanvasRenderingContext2D): void
    }

    class Line {
        +start: Point
        +end: Point
        +Line(start: Point, end: Point)
        +draw(context: CanvasRenderingContext2D): void
    }

    class Rectangle {
        +leftTop: Point
        +size: Size
        +Rectangle(leftTop: Point, size: Size)
        +draw(context: CanvasRenderingContext2D): void
    }

    class Circle {
        +center: Point
        +radius: number
        +Circle(center: Point, radius: number)
        +draw(context: CanvasRenderingContext2D): void
    }

    class Polyline {
        +points: Point[]
        +Polyline(points: Point[])
        +draw(context: CanvasRenderingContext2D): void
    }

    class Figure {
        <<abstract>>
        +draw(canvas: Canvas): void
    }

    class LineFigure {
        +line: Line
        +LineFigure(line: Line)
        +draw(canvas: Canvas): void
    }

    class RectangleFigure {
        +rectangle: Rectangle
        +RectangleFigure(rectangle: Rectangle)
        +draw(canvas: Canvas): void
    }

    class CircleFigure {
        +circle: Circle
        +CircleFigure(circle: Circle)
        +draw(canvas: Canvas): void
    }

    class PolylineFigure {
        +polyline: Polyline
        +PolylineFigure(polyline: Polyline)
        +draw(canvas: Canvas): void
    }

    class Command {
        <<abstract>>
        +execute(): void
        +undo(): void
    }

    class FigureCommand {
        <<abstract>>
        +figure: Figure
        +FigureCommand(figure: Figure)
        +execute(): void
        +undo(): void
    }

    class FreeLineCommand {
        +figure: PolylineFigure
        +FreeLineCommand(figure: PolylineFigure)
        +execute(): void
        +undo(): void
    }

    class LineCommand {
        +figure: LineFigure
        +LineCommand(figure: LineFigure)
        +execute(): void
        +undo(): void
    }

    class RectangleCommand {
        +figure: RectangleFigure
        +RectangleCommand(figure: RectangleFigure)
        +execute(): void
        +undo(): void
    }

    class CircleCommand {
        +figure: CircleFigure
        +CircleCommand(figure: CircleFigure)
        +execute(): void
        +undo(): void
    }

    Shape <|-- Line
    Shape <|-- Rectangle
    Shape <|-- Circle
    Shape <|-- Polyline
    Figure <|-- LineFigure
    Figure <|-- RectangleFigure
    Figure <|-- CircleFigure
    Figure <|-- PolylineFigure
    FigureCommand <|-- FreeLineCommand
    FigureCommand <|-- LineCommand
    FigureCommand <|-- RectangleCommand
    FigureCommand <|-- CircleCommand
    Command <|-- FigureCommand
    Figure o--> Shape
    FigureCommand --> Figure
```

---

## License

[MIT License](LICENSE.txt)
