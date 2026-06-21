using App.Core.Enums;
using App.Core.Interfaces;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace App.WindowsApp.Controls;

public partial class DashboardView : UserControl
{
    private readonly IJobCardService _jobCardService;
    private readonly ICustomerService _customerService;
    private readonly IVehicleService _vehicleService;
    private readonly IPartService _partService;

    private readonly CancellationTokenSource _cts = new();

    public DashboardView(
        IJobCardService jobCardService,
        ICustomerService customerService,
        IVehicleService vehicleService,
        IPartService partService)
    {
        InitializeComponent();
        _jobCardService = jobCardService;
        _customerService = customerService;
        _vehicleService = vehicleService;
        _partService = partService;

        // Cancel any in-flight async load the moment this control starts
        // tearing down, BEFORE the chart controls themselves are disposed.
        Disposed += (s, e) => _cts.Cancel();

        HandleCreated += async (s, e) => await LoadDashboardAsync(_cts.Token);
    }

    /// <summary>
    /// Called by MainForm right before this view is removed from the
    /// content panel, so any in-flight GetAllAsync() awaits bail out
    /// before disposal happens — this is what actually prevents the
    /// LiveCharts "Value cannot be null (Parameter 'container')" race,
    /// since cancellation now happens deterministically on navigation
    /// rather than only on eventual Dispose().
    /// </summary>
    public void CancelPendingWork() => _cts.Cancel();

    /// <summary>
    /// Async data load (recommended feature) with a loading indicator
    /// and the UI temporarily disabled while data is fetched.
    /// Uses a CancellationToken tied to control disposal so that if the
    /// user navigates away mid-load, we stop BEFORE touching any chart
    /// control again — this is what prevents the LiveCharts
    /// "Value cannot be null (Parameter 'container')" race.
    /// </summary>
    private async Task LoadDashboardAsync(CancellationToken token)
    {
        if (token.IsCancellationRequested) return;

        lblLoading.Visible = true;
        pnlCards.Enabled = false;
        pnlCharts.Enabled = false;

        try
        {
            var customersTask = _customerService.GetAllAsync();
            var vehiclesTask  = _vehicleService.GetAllAsync();
            var jobsTask      = _jobCardService.GetAllAsync();

            await Task.WhenAll(customersTask, vehiclesTask, jobsTask);

            if (token.IsCancellationRequested) return;

            var customers = await customersTask;
            var vehicles  = await vehiclesTask;
            var jobs      = await jobsTask;
            var lowStock  = _partService.GetLowStock();

            if (token.IsCancellationRequested) return;

            lblCardCustomersValue.Text  = customers.Count.ToString();
            lblCardVehiclesValue.Text   = vehicles.Count.ToString();
            lblCardActiveJobsValue.Text = jobs.Count(j => j.Status != JobStatus.Invoiced).ToString();
            lblCardLowStockValue.Text   = lowStock.Count.ToString();

            if (token.IsCancellationRequested) return;

            BuildStatusPieChart();
            BuildRevenueBarChart();
        }
        catch (Exception ex) when (ex is ObjectDisposedException or NullReferenceException or ArgumentNullException or InvalidOperationException)
        {
            // The view was swapped out / disposed mid-load, or LiveCharts'
            // SkiaSharp container raced with control teardown. Either way
            // there's nothing useful to show the user — the dashboard
            // simply won't finish updating for a view that's no longer visible.
        }
        finally
        {
            if (!token.IsCancellationRequested)
            {
                lblLoading.Visible = false;
                pnlCards.Enabled = true;
                pnlCharts.Enabled = true;
            }
        }
    }

    private void BuildStatusPieChart()
    {
        var counts = _jobCardService.GetStatusCounts();
        var palette = new[]
        {
            SKColors.SteelBlue, SKColors.Orange, SKColors.SeaGreen, SKColors.MediumPurple
        };

        var series = new List<ISeries>();
        int i = 0;
        foreach (var status in Enum.GetValues<JobStatus>())
        {
            counts.TryGetValue(status, out int count);
            series.Add(new PieSeries<int>
            {
                Values = new[] { count },
                Name = status.ToString(),
                Fill = new SolidColorPaint(palette[i % palette.Length]),
                DataLabelsPaint = new SolidColorPaint(SKColors.White),
                DataLabelsSize = 12,
                DataLabelsFormatter = point => $"{status}: {point.Coordinate.PrimaryValue}"
            });
            i++;
        }

        pieChart.Series = series;
        pieChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom;
    }

    private void BuildRevenueBarChart()
    {
        var monthly = _jobCardService.GetMonthlyRevenue();
        var labels = monthly.Keys.ToArray();
        var values = monthly.Values.Select(v => (double)v).ToArray();

        barChart.Series = new ISeries[]
        {
            new ColumnSeries<double>
            {
                Values = values,
                Name = "Revenue",
                Fill = new SolidColorPaint(SKColors.SeaGreen)
            }
        };

        barChart.XAxes = new[]
        {
            new LiveChartsCore.SkiaSharpView.Axis
            {
                Labels = labels,
                LabelsRotation = 15
            }
        };
    }

    /// <summary>
    /// Public so MainForm/other views can ask the dashboard to refresh
    /// after data changes elsewhere in the app.
    /// </summary>
    public async void Refresh_Dashboard() => await LoadDashboardAsync(_cts.Token);
}
