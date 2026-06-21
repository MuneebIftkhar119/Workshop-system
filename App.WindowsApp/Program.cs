using System.Configuration;
using App.Core.Services;
using App.WindowsApp;

ApplicationConfiguration.Initialize();

// Connection string is read from App.config (required by spec — not hardcoded).
string connectionString = ConfigurationManager.ConnectionStrings["WorkshopDB"]?.ConnectionString
    ?? throw new InvalidOperationException("WorkshopDB connection string not found in App.config.");

var customerService   = new DbCustomerService(connectionString);
var vehicleService     = new DbVehicleService(connectionString);
var technicianService  = new DbTechnicianService(connectionString);
var partService        = new DbPartService(connectionString);
var jobCardService      = new DbJobCardService(connectionString);

Application.Run(new MainForm(customerService, vehicleService, technicianService, partService, jobCardService));
