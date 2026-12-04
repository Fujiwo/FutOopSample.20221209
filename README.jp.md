# FutOopSample.20221209

**小さなプログラムを一歩ずつリファクタリングしながら、オブジェクト指向プログラミング (OOP) を学ぶ**

[English README (README.md)](README.md)

このリポジトリは、オブジェクト指向セミナーで使う教材のサンプル集です。題材は、ボールのアニメーション、ブロック崩しゲーム、簡単な CAD (お絵かきツール) の 3 つで、どれも小さく動くプログラムです。各サンプルは**段階ごとのスナップショット**として保存されています。番号付きのファイルやプロジェクトはそれぞれ単独で動き、1 つ前の段階を改良したものになっています。隣り合う 2 つを比べれば、そのリファクタリングで何をなぜ変えたのかがわかります。

---

## 目次

1. [このリポジトリのポイント](#このリポジトリのポイント)
2. [収録内容](#収録内容)
3. [必要な環境](#必要な環境)
4. [マニュアル](#マニュアル)
   - [手順 1: コードを入手する](#手順-1-コードを入手する)
   - [手順 2: JavaScript サンプルを動かす](#手順-2-javascript-サンプルを動かす)
   - [手順 3: C# の MiniCad をビルドして実行する](#手順-3-c-の-minicad-をビルドして実行する)
   - [手順 4: Python サンプルを動かす](#手順-4-python-サンプルを動かす)
   - [手順 5: スライドを使う](#手順-5-スライドを使う)
   - [手順 6: おすすめの学習順序](#手順-6-おすすめの学習順序)
   - [手順 7: 演習 ― MiniCad.05 と MiniCad.06 に四角形を追加する](#手順-7-演習--minicad05-と-minicad06-に四角形を追加する)
   - [トラブルシューティング](#トラブルシューティング)
5. [クラス図 (JavaScript サンプル)](#クラス図-javascript-サンプル)
6. [ライセンス](#ライセンス)

---

## このリポジトリのポイント

| ポイント | 内容 |
|---|---|
| **段階的なリファクタリング** | 完成形のコードだけを見せることはしません。手続き型のコード (`BlockBreaker.Original.html`) や空のフォーム (`MiniCad.00`) から始め、1 段階ごとにオブジェクト指向の考え方を 1 つずつ取り入れていきます。 |
| **どの段階も動く** | 各段階が独立した完全なプログラムです。どれでも開いて実行でき、1 つ前の段階と比べられます。 |
| **同じ考え方を 3 つの言語で** | JavaScript、C# (WinForms)、Python (tkinter) で同じような設計を実装しています。オブジェクト指向の考え方が言語に依存しないことがわかります。 |
| **わざと用意した「悪い例」** | `MiniCad.06` は `MiniCad.05` と**まったく同じ動き**をしますが、Command パターンを使っていません。2 つを並べると、オブジェクト指向で何が良くなるのかがはっきりします。 |
| **そのまま使える講義資料** | `Documents/MiniCad.Comparison.pptx` は、MiniCad.05 と MiniCad.06 を比べる 4 枚のスライドです。ノートに解説を入れてあります。 |

### オブジェクト指向の考え方と、それが出てくる場所

| 考え方 | 見る場所 |
|---|---|
| カプセル化 (データと、それを使う処理をまとめる) | `BlockBreaker.OOP.1`〜`.5`: グローバル変数と関数が `Canvas`・`Ball`・`Paddle`・`Brick` クラスにまとめられていく |
| 小さな値オブジェクト | `BlockBreaker.OOP.6`: ばらばらの `x`/`y`/`width` などの数値が `Point`・`Size`・`Rectangle`・`Circle` に置き換わる |
| 関心の分離 (Model / View / Controller) | `MiniCad.02`〜`MiniCad.05`: `Models/`・`Views/`・`Controllers/`・`ViewModels/` |
| 継承とポリモーフィズム | `MiniCad.04`〜`.05`: `Figure` → `DotFigure` / `LineFigure` / `CircleFigure`、`Command` → `AddDotCommand` / … |
| Command パターンと委譲 | `MiniCad.05`: マウス入力は (`MainForm` を経由して) `CommandManager` に渡り、そこから現在のコマンドに渡される |
| Null Object パターン | `MiniCad.04`〜`.05`: `NullCommand` が「コマンド未選択」を表すので、null チェックが要らない |
| インターフェイスへの依存 | `MiniCad.05`: `View` は `ICommand` しか知らないので、コマンドを変更・追加しても `View` に手を入れずに済む |

---

## 収録内容

```
FutOopSample.20221209/
├── OOP.Samples.JavaScript/   1 ファイルで完結する HTML のサンプル (ブラウザーで開くだけ。ビルド不要)
│   ├── BallSample.html               跳ね回るボール (クリックでボールを追加)
│   ├── BlockBreaker.Original.html    手続き型のブロック崩し (出発点)
│   ├── BlockBreaker.OOP.1〜6.html    同じゲームを段階的にクラスへリファクタリングしたもの
│   ├── MiniCad.0.html                関数だけで書いた簡易 CAD (手続き型)
│   └── MiniCad.html                  同じ簡易 CAD をクラスで書いたもの (オブジェクト指向)
├── MiniCad.00 … MiniCad.06/  C# WinForms プロジェクト (.NET 9)。リファクタリングの 1 段階が 1 プロジェクト
├── Python/                   tkinter への移植版: BlockBreaker.OOP.6.py, MiniCad.py
├── Documents/                スライド (MiniCad.Comparison.pptx) とそのテンプレート (my.potx)
└── FutOopSample.20221209.sln すべての C# プロジェクトを含む Visual Studio ソリューション
```

### JavaScript のシリーズ

| ファイル | 変わる点 |
|---|---|
| `BlockBreaker.Original.html` | 出発点。[MDN の 2D ブロック崩しチュートリアル](https://developer.mozilla.org/ja/docs/Games/Tutorials/2D_Breakout_game_pure_JavaScript) をもとにした手続き型のコードで、すべてがグローバル変数と関数でできている。 |
| `BlockBreaker.OOP.1.html` | 描画面の処理を `Canvas` クラスにまとめる。 |
| `BlockBreaker.OOP.2.html` | ボールを `Ball` クラスにする。 |
| `BlockBreaker.OOP.3.html` | ボールの動き (`move`・`reset`・`xTurn`・`yTurn`) を `Ball` 自身が受け持つ。 |
| `BlockBreaker.OOP.4.html` | `Paddle`・`Brick`・`Bricks` クラスを追加する。 |
| `BlockBreaker.OOP.5.html` | 残りのゲームの処理を `BlockBreakerGame` クラスに移す。グローバルな関数はなくなる。 |
| `BlockBreaker.OOP.6.html` | 小さな値クラス (`Point`・`Size`・`Rectangle`・`Circle`) によって、コードが問題領域の言葉で読めるようになる。 |
| `BallSample.html` | `Vector2`・`Ball`・`BallSet`・`Program` が協調して動く、コンパクトな例。 |
| `MiniCad.0.html` → `MiniCad.html` | 同じお絵かきツールを、手続き型と、クラスを使った形 (図形・Figure・コマンド・View・Controller) で書き比べたもの。 |

### C# の MiniCad シリーズ

| プロジェクト | 変わる点 |
|---|---|
| `MiniCad.00` | WinForms の `Form1` だけ。 |
| `MiniCad.01` | フォームを `MainForm` という名前にして `Views/` フォルダーに移す。 |
| `MiniCad.02` | `Model` コンポーネント、`View` ユーザーコントロール、**File → Exit** メニューを追加する。データと表示を分ける最初の一歩。 |
| `MiniCad.03` | `View` が `Model` から (`DataContext` を通じて) 受け取った `Figure` を描画する。 |
| `MiniCad.04` | `Controllers/` に **Command パターン** (`ICommand`・`Command`・`NullCommand`・`AddDotCommand`・`CommandManager`) を追加する。**Figure → Dot** が動く。Line と Circle のメニュー項目はあるが、まだ何もしない。 |
| `MiniCad.05` | 線と円 (`AddLineCommand`・`AddCircleCommand`)、入力中のプレビュー (ラバーバンド)、`ViewModels/ShapeViewModel` (描画処理をモデルから分離)、`Helpers/Geometry` を追加する。**オブジェクト指向設計の完成形。** |
| `MiniCad.06` | **比較用の版。** 05 とまったく同じ動きだが、`CommandManager` も `Command` クラスもない。`View` が `switch (mode)` ですべてを自分で判断する。 |

---

## 必要な環境

| 動かすもの | 必要なもの |
|---|---|
| JavaScript サンプル | 最近のブラウザー (Edge・Chrome・Firefox・Safari)。`MiniCad.0.html` と `MiniCad.html` は Bootstrap を CDN から読み込むので、インターネット接続が必要。 |
| C# の MiniCad | **Windows** と [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)。Visual Studio 2022 (17.12 以降、「.NET デスクトップ開発」ワークロード) を推奨。WinForms は macOS と Linux では動かない。 |
| Python サンプル | tkinter を含む Python 3 (Windows と macOS 向けの python.org のインストーラーには含まれている)。 |
| スライド | Microsoft PowerPoint (または `.pptx` を開けるアプリ)。 |
| Git (任意) | リポジトリを clone する場合のみ。ZIP でダウンロードしてもよい。 |

---

## マニュアル

### 手順 1: コードを入手する

**方法 A: Git を使う**

```bash
git clone https://github.com/Fujiwo/FutOopSample.20221209.git
cd FutOopSample.20221209
```

**方法 B: ZIP でダウンロードする**

1. ブラウザーで <https://github.com/Fujiwo/FutOopSample.20221209> を開きます。
2. **Code** → **Download ZIP** をクリックします。
3. ダウンロードした ZIP ファイルを好きなフォルダーに展開します。

### 手順 2: JavaScript サンプルを動かす

インストールもビルドも不要です。

1. `OOP.Samples.JavaScript` フォルダーを開きます。
2. `.html` ファイルをダブルクリックするか、ブラウザーのウィンドウにドラッグします。
3. サンプルを操作します。

   | サンプル | 操作方法 |
   |---|---|
   | `BallSample.html` | キャンバスをクリックすると、跳ね回るボールが追加されます。 |
   | `BlockBreaker.*.html` | **← / →** キーかマウスでパドルを動かします。ブロックをすべて消すとクリアです。 |
   | `MiniCad.0.html`、`MiniCad.html` | **Figure** メニューで図形 (Free Line・Line・Rectangle・Circle) を選び、キャンバス上で**ドラッグ**して描きます。**Color** と **Line Width** メニューで色と線の太さを変えられます。 |

4. コードを読むときは、同じファイルをテキストエディター (Visual Studio Code を推奨) で開きます。コードはすべて 1 つの `<script>` 要素の中にあります。
5. 1 段階で何が変わったかを見るには、隣り合う 2 つのファイルを比較します。たとえば VS Code で `BlockBreaker.OOP.4.html` と `BlockBreaker.OOP.5.html` を両方選択し、右クリック → **選択項目の比較** を選びます。

### 手順 3: C# の MiniCad をビルドして実行する

**Visual Studio を使う (推奨)**

1. `FutOopSample.20221209.sln` をダブルクリックして、Visual Studio 2022 で開きます。
2. **ソリューション エクスプローラー** で実行したいプロジェクト (例: `MiniCad.05`) を右クリック → **スタートアップ プロジェクトに設定** を選びます。
3. **F5** キーを押します (または **デバッグ → デバッグの開始**)。
4. アプリを操作します (3 種類の図形がすべて使えるのは MiniCad.05 と MiniCad.06 です。MiniCad.04 は Dot のみ)。

   | 操作 | 方法 |
   |---|---|
   | 点を描く | **Figure → Dot** を選び、キャンバスをクリックします。 |
   | 線を描く | **Figure → Line** を選び、始点をクリックします。マウスを動かすとプレビューが付いてくるので、終点でもう一度クリックします。 |
   | 円を描く | **Figure → Circle** を選び、中心をクリックします。マウスを動かして半径を決め、もう一度クリックします。 |
   | 終了する | **File → Exit** を選びます。 |

   線や円の入力途中でメニューを選び直すと、途中までの入力は取り消されます。

**コマンドラインを使う**

リポジトリのフォルダーでターミナル (PowerShell かコマンド プロンプト) を開きます。

```powershell
dotnet build FutOopSample.20221209.sln     # すべてのプロジェクトをビルド
dotnet run --project MiniCad.05            # 1 つのプロジェクトを実行
dotnet run --project MiniCad.06
```

> **WSL を使う場合:** Linux 版の `dotnet` では `-windows` 向けのプロジェクトをビルドできません。Windows 側の SDK を呼び出してください。
> 例: `"/mnt/c/Program Files/dotnet/dotnet.exe" build MiniCad.06/MiniCad.06.csproj`

**C# プロジェクトのクラス図**

- `MiniCad.0x/ClassDiagram.cd`: Visual Studio で開きます。「クラス デザイナー」コンポーネントが必要で、Visual Studio Installer から追加できます。
- `MiniCad.0x/plantuml/`: VS Code の拡張機能 *csharp2plantuml* で生成した PlantUML のクラス図です。`include.puml.png` は画像にしたものです。

### 手順 4: Python サンプルを動かす

```bash
python Python/BlockBreaker.OOP.6.py   # ブロック崩し (← / → キーかマウス)
python Python/MiniCad.py              # 簡易 CAD (Figure → Line を選び、ドラッグで描く)
```

macOS と Linux では `python` の代わりに `python3` を使います。Debian や Ubuntu で `ModuleNotFoundError: No module named 'tkinter'` が出た場合は、`sudo apt install python3-tk` を実行します。

### 手順 5: スライドを使う

`Documents/MiniCad.Comparison.pptx` は、`Documents/my.potx` をテンプレートにした 4 枚のスライドです。

| # | スライド | 伝えること |
|---|---|---|
| 1 | MiniCad.06 ― View がすべてを抱える | クラス図: 1 つの `View` がすべての状態と判断を抱えている。 |
| 2 | MiniCad.06 ― 処理が View に集中 | 3 × 3 の表 (クリック・移動・描画 × 点・線・円) が 1 つのクラスの中にある。四角形を追加すると 4 か所の変更が必要。 |
| 3 | MiniCad.05 ― 委譲とポリモーフィズム | クラス図: `View` → `ICommand` ← `CommandManager` → `Command` ← 具体的なコマンド。 |
| 4 | 変更・追加しても View は影響なし | `AddLineCommand` を変更しても、`AddRectangleCommand` を追加しても、`View` と `CommandManager` は変わらない。 |

口頭で説明する内容 (どのソースコードを見せるかを含む) は、各スライドの**ノート**に書いてあります。PowerPoint の **表示 → ノート** で確認できます。

### 手順 6: おすすめの学習順序

1. **問題を実感する。** `BlockBreaker.Original.html` を読み、それぞれの関数がいくつのグローバル変数に依存しているかを確かめます。
2. **カプセル化。** `BlockBreaker.OOP.1` → `.5` を順に見ます。各段階で「どのデータとどの関数が、どのクラスに、なぜ移ったか」を考えます。
3. **値オブジェクト。** `BlockBreaker.OOP.5` と `.6` を比べます。
4. **より大きなプログラムでの手続き型とオブジェクト指向の違い。** `MiniCad.0.html` と `MiniCad.html` を比べます。
5. **アーキテクチャ。** `MiniCad.00` → `MiniCad.05` を順に実行し、フォルダー (`Models`・`Views`・`Controllers`・`ViewModels`) がどう増えていくかを見ます。
6. **なぜそうするのか。** スライドを使って `MiniCad.05` と `MiniCad.06` を比べ、手順 7 の演習をします。
7. **同じ考え方を別の言語で。** Python への移植版を読みます。

### 手順 7: 演習 ― MiniCad.05 と MiniCad.06 に四角形を追加する

両方のプロジェクトに **Figure → Rectangle** コマンド (1 つ目の角をクリックし、次に対角の角をクリックする) を追加し、どこを変更する必要があったかを数えます。

| | MiniCad.05 (オブジェクト指向) | MiniCad.06 (Command パターンなし) |
|---|---|---|
| モデル | `Rectangle` 図形と `RectangleFigure` を追加 | 同じ |
| 描画 | `ShapeViewModel.Draw` に `case` を追加 | 同じ |
| 入力の処理 | **新しいクラス `AddRectangleCommand` を 1 つ追加するだけ。** 既存のクラスは変更しない。 | **`View` の 4 か所を変更:** `DrawingMode` 列挙型と、クリック・マウス移動・描画の `switch` 文。 |
| メニュー | メニュー項目 1 つと `MainForm` に 1 行 | メニュー項目 1 つと `MainForm` に 1 行 |

ポイント: MiniCad.05 では、`View` と `CommandManager` はまったく変わりません。どちらも `ICommand` にしか依存していないからです (開放閉鎖原則)。MiniCad.06 では、コマンドを追加・変更するたびに `View` の修正が必要です。4 か所のうち 1 か所でも書き忘れると、コンパイルは通るのにプログラムが正しく動かなくなります。

### トラブルシューティング

| 症状 | 対処 |
|---|---|
| `NETSDK1045: 現在の .NET SDK は .NET 9.0 をターゲットとすることをサポートしていません` | .NET 9 SDK をインストールするか、Visual Studio を 17.12 以降に更新します。 |
| macOS・Linux・WSL で C# のプロジェクトがビルドできない | WinForms には Windows が必要です。WSL では Windows 側の `dotnet.exe` を使います (手順 3 を参照)。 |
| `MiniCad.html` のメニューバーにスタイルが付かず、メニューが開かない | Bootstrap を CDN から読み込んでいます。インターネット接続を確認してください。 |
| ブロック崩しがキーボードに反応しない | ページ内を一度クリックして、キーボードのフォーカスを当ててください。 |
| Python サンプルが `No module named 'tkinter'` で止まる | tkinter をインストールする (`sudo apt install python3-tk`) か、python.org のインストーラーを使います。 |

---

## クラス図 (JavaScript サンプル)

各サンプルのクラス設計の概要を Mermaid で示します。GitHub では自動的に図として表示されます。設計の要約なので、メンバー名などがソースコードと一部異なる場合があります。迷ったときはソースコードが正です。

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

#### クラス図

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

#### クラス図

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

#### クラス図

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

#### クラス図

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

## ライセンス

[MIT License](LICENSE.txt)
