using System.Collections;
using System.Globalization;
using ProjectFlow.Models;
using ProjectFlow.ViewModels;
using Syncfusion.Maui.Gantt;

namespace ProjectFlow.Views;

public partial class MainPage : ContentPage
{
    private const double PhoneMaxWidth = 700;

    // Tooltip row lookup. The Gantt has no "row under the pointer" API, so the pointer position is converted
    // to a row with these two numbers. If the card appears on the wrong row, change HeaderBand
    // (toolbar + grid header above the first row, in DIPs) until it matches. RowHeightDip must equal RowHeight in XAML.
    private const double HeaderBand = 125;
    private const double RowHeightDip = 44;

    private readonly ProjectViewModel _viewModel;
    private readonly List<GanttColumn> _allColumns = new();
    private bool? _isPhone;
    private double _chartLeft = 710;
    private int _tipVersion;

    public MainPage(ProjectViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // Decide phone vs desktop before the Gantt loads (the page has no size yet), using the device width.
        _allColumns.AddRange(Gantt.Columns);
        var display = DeviceDisplay.MainDisplayInfo;
        if (display.Density > 0) ApplyLayout(display.Width / display.Density);
        SizeChanged += (_, _) => ApplyLayout(Width);

        // Desktop: tooltip on hover.
        var hover = new PointerGestureRecognizer();
        hover.PointerMoved += OnPointerMoved;
        hover.PointerExited += (_, _) => HideTip();
        Gantt.GestureRecognizers.Add(hover);

        // Phone: no hover on touch, so tapping a row shows the card.
        Gantt.GanttEvents ??= new GanttEvents();
        Gantt.GanttEvents.RowSelected += (_, e) => OnRowSelected(e.AddedRows);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        // The control formats dates lazily per row; re-applying gives every row the same format.
        Gantt.DateFormat = "dd-MMM-yy";
    }

    // ---------------------------------------------------------------- tooltip

    private void OnPointerMoved(object? sender, PointerEventArgs e)
    {
        if (_isPhone == true || e.GetPosition(Gantt) is not { } p) return;

        // Chart only: nothing over the task grid.
        if (p.X < _chartLeft) { HideTip(); return; }

        var rows = Gantt.GetCurrentViewRecords()?.OfType<ProjectTask>().ToList();
        var index = (int)Math.Floor((p.Y - HeaderBand) / RowHeightDip);
        if (p.Y < HeaderBand || rows == null || index < 0 || index >= rows.Count) { HideTip(); return; }

        ShowCard(rows[index]);

        // Keep the card inside the control: flip left/up near the right and bottom edges.
        var x = p.X + 16;
        var y = p.Y + 18;
        if (x + 330 > Gantt.Width) x = Math.Max(0, p.X - 330 - 8);
        if (y + 110 > Gantt.Height) y = Math.Max(0, p.Y - 110 - 8);
        Tip.Margin = new Thickness(x, y, 0, 0);
    }

    private async void OnRowSelected(object? added)
    {
        if (_isPhone != true) return;
        var task = (added as IEnumerable)?.Cast<object>().Select(ResolveTask).FirstOrDefault(t => t != null);
        if (task == null) return;

        ShowCard(task);
        Tip.Margin = new Thickness(8, Math.Max(0, Gantt.Height - 140), 0, 0);

        var version = ++_tipVersion;
        await Task.Delay(4000);
        if (version == _tipVersion) HideTip();
    }

    private static ProjectTask? ResolveTask(object o)
    {
        if (o is ProjectTask task) return task;

        // The control may hand over an internal wrapper node; its bound item sits in Record (or Item/Data).
        foreach (var name in new[] { "Record", "Item", "Data" })
            if (o.GetType().GetProperty(name)?.GetValue(o) is ProjectTask inner)
                return inner;
        return null;
    }

    private void ShowCard(ProjectTask task)
    {
        var tip = _viewModel.GetTip(task);
        TipTitle.Text = tip.Title;
        TipStatus.Text = tip.Status;
        TipStatus.TextColor = Color.FromArgb(tip.StatusColor);
        TipDates.Text = tip.Dates;
        TipDetail.Text = tip.Detail;
        TipDetail.IsVisible = tip.Detail.Length > 0;
        Tip.IsVisible = true;
    }

    private void HideTip() => Tip.IsVisible = false;

    // ---------------------------------------------------------------- phone vs desktop layout

    private void ApplyLayout(double width)
    {
        if (width <= 0) return;

        var phone = width < PhoneMaxWidth;
        if (_isPhone == phone) return;
        _isPhone = phone;

        var position = phone ? Math.Max(230, width * 0.62) : 700;
        _chartLeft = phone ? 0 : position + 10;
        if (phone) HideTip();

        // The control reads column widths when a column is added, so the column set is rebuilt.
        Gantt.Columns.Clear();
        foreach (var column in _allColumns)
        {
            if (!phone)
            {
                Gantt.Columns.Add(column);
            }
            else if (column.MappingName == "Name")
            {
                Gantt.Columns.Add(new GanttColumn
                {
                    MappingName = column.MappingName,
                    HeaderText = column.HeaderText,
                    Width = position - 12
                });
            }
        }

        if (Gantt.SplitterSettings is { } splitter)
            splitter.Position = position.ToString("0", CultureInfo.InvariantCulture);
    }
}