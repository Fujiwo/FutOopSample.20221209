namespace MiniCad.Views
{
    partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            InitializeOthers();
        }
        
        void InitializeOthers()
            => model.Update += () => view.Invalidate();
        
        void OnFileExit(object sender, EventArgs e)
            => Application.Exit();

        void OnFigureDot   (object sender, EventArgs e) => view.Mode = DrawingMode.Dot;
        void OnFigureLine  (object sender, EventArgs e) => view.Mode = DrawingMode.Line;
        void OnFigureCircle(object sender, EventArgs e) => view.Mode = DrawingMode.Circle;
    }
}
