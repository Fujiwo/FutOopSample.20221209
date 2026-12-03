using System.ComponentModel;
namespace MiniCad.Views
{
    using Models;
    using ViewModels;
    using Helpers;

    // 今どの図形を入力中か
    enum DrawingMode { None, Dot, Line, Circle }

    // MiniCad.05 の CommandManager / Command を使わず、
    // マウスイベント処理・何点目か・どのモードか の判断をすべて View で行う版
    partial class View : UserControl
    {
        DrawingMode mode    = DrawingMode.None;
        bool        isFirst = true;   // 次の入力が 1 点目か (Line / Circle で使用)
        Point       firstPoint;       // Line の始点 / Circle の中心
        Point       cursorPoint;      // プレビュー用のカーソル位置

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DrawingMode Mode
        {
            get => mode;
            set {
                // メニュー選択のたびに入力状態をリセットする (MiniCad.05 で Command を new し直すのと同じ動作)
                mode        = value;
                isFirst     = true;
                firstPoint  = Point.Empty;
                cursorPoint = Point.Empty;
            }
        }

        public View() => InitializeComponent();

        void OnViewMouseClick(object sender, MouseEventArgs e)
        {
            if (DataContext is not Model model)
                return;

            switch (mode) {
                case DrawingMode.Dot:
                    model.Add(new DotFigure { Position = e.Location });
                    break;

                case DrawingMode.Line:
                    if (isFirst)
                        firstPoint = e.Location;
                    else
                        model.Add(new LineFigure { Start = firstPoint, End = e.Location });
                    isFirst = !isFirst;
                    break;

                case DrawingMode.Circle:
                    if (isFirst)
                        firstPoint = e.Location;
                    else
                        model.Add(new CircleFigure { Center = firstPoint, Radius = firstPoint.Distance(e.Location) });
                    isFirst = !isFirst;
                    break;
            }
        }

        void OnViewMouseMove(object sender, MouseEventArgs e)
        {
            switch (mode) {
                case DrawingMode.Dot:
                    cursorPoint = e.Location;
                    Invalidate();
                    break;

                case DrawingMode.Line:
                    if (!isFirst) {
                        cursorPoint = e.Location;
                        Invalidate();
                    }
                    break;

                case DrawingMode.Circle:
                    if (!isFirst) {
                        cursorPoint = e.Location;
                        Invalidate();
                    }
                    break;
            }
        }

        void OnPaint(object sender, PaintEventArgs e)
        {
            var model = DataContext as IEnumerable<Figure>;
            if (model is null)
                return;

            model.SelectMany(figure => figure.Shapes)
                 .ForEach(shape => shape.Draw(e.Graphics));

            // 入力中のプレビュー (ラバーバンド) の描画
            switch (mode) {
                case DrawingMode.Dot:
                    new Dot { Position = cursorPoint }.Draw(e.Graphics);
                    break;

                case DrawingMode.Line:
                    if (!isFirst)
                        new Line { Start = firstPoint, End = cursorPoint }.Draw(e.Graphics);
                    break;

                case DrawingMode.Circle:
                    if (!isFirst)
                        new Circle { Center = firstPoint, Radius = firstPoint.Distance(cursorPoint) }.Draw(e.Graphics);
                    break;
            }
        }
    }
}
