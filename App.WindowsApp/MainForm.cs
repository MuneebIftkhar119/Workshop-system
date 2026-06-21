using App.Core.Interfaces;
using App.Core.Services;
using App.WindowsApp.Controls;

namespace App.WindowsApp;

public partial class MainForm : Form
{
    private readonly ICustomerService _customerService;
    private readonly IVehicleService _vehicleService;
    private readonly ITechnicianService _technicianService;
    private readonly IPartService _partService;
    private readonly IJobCardService _jobCardService;

    private readonly Color _activeColor = Color.FromArgb(13, 110, 253);
    private readonly Color _inactiveColor = Color.FromArgb(33, 37, 41);
    private Button? _activeButton;
    private DashboardView? _persistentDashboard;
    public MainForm(
    ICustomerService customerService,
    IVehicleService vehicleService,
  ITechnicianService technicianService,
    IPartService partService,
    IJobCardService jobCardService)
    {
        InitializeComponent();

        _customerService = customerService;
        _vehicleService = vehicleService;
        _technicianService = technicianService;
        _partService = partService;
        _jobCardService = jobCardService;

        // Permanent dashboard initialize karein
        _persistentDashboard = new DashboardView(_jobCardService, _customerService, _vehicleService, _partService);

        ShowView(_persistentDashboard, btnDashboard, "Dashboard loaded");
    }

    private void NavButton_Click(object? sender, EventArgs e)
    {
        if (sender is not Button clicked) return;

        try
        {
            UserControl view = clicked.Name switch
            {
                // Naya banane ke bajaye permanent wala return karein
                nameof(btnDashboard) => _persistentDashboard!,
                nameof(btnCustomers) => new CustomersView(_customerService, this),
                nameof(btnVehicles) => new VehiclesView(_vehicleService, _customerService, this),
                nameof(btnJobCards) => new JobCardsView(_jobCardService, _vehicleService, _technicianService, this),
                nameof(btnParts) => new PartsView(_partService, this),
                nameof(btnTechnicians) => new TechniciansView(_technicianService, this),
                _ => _persistentDashboard!
            };

            ShowView(view, clicked, $"{clicked.Text.Trim()} loaded");
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Could not open this section:\n{ex.Message}",
                "Navigation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ShowView(UserControl view, Button activeNavButton, string lastAction)
    {
        var outgoing = pnlContent.Controls.Count > 0 ? pnlContent.Controls[0] : null;

        if (outgoing != null)
        {
            // 1. Panel se control ko remove karein bina dispose kiye
            pnlContent.Controls.Remove(outgoing);

            // 2. Agar dashboard ke ilawa koi aam page hai (Customers, Vehicles), to use dispose karein
            if (outgoing != _persistentDashboard)
            {
                outgoing.Dispose();
            }
            else
            {
                // Agar dashboard hai to sirf cancel pending work karein aur dispose na karein
                _persistentDashboard.CancelPendingWork();
            }
        }

        pnlContent.Controls.Clear();
        view.Dock = DockStyle.Fill;
        pnlContent.Controls.Add(view);

        // Highlight active nav button
        if (_activeButton != null) _activeButton.BackColor = _inactiveColor;
        activeNavButton.BackColor = _activeColor;
        _activeButton = activeNavButton;

        SetStatus(lastAction);

        // Agar Dashboard par wapas aaye hain to data refresh karwa lein safely
        if (view == _persistentDashboard)
        {
            _persistentDashboard.Refresh_Dashboard();
        }
    }

    /// <summary>
    /// Called by child UserControls to update the status bar
    /// (record count + last action), satisfying the status bar requirement.
    /// </summary>
    public void SetStatus(string lastAction, int? recordCount = null)
    {
        lblStatusLastAction.Text = lastAction;
        if (recordCount.HasValue)
            lblStatusRecordCount.Text = $"Records: {recordCount.Value}";
    }
}
