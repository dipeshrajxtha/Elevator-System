using System;
using System.Drawing;
using System.Windows.Forms;
using System.Data;
using System.ComponentModel;
using Lift_Assignment.Services;
using Lift_Assignment.Interfaces;
using Lift_Assignment.Events;
using Lift_Assignment.Models;
using Lift_Assignment.States;

namespace Lift_Assignment
{
    public partial class ElevatorForm : Form
    {
        private System.Windows.Forms.Timer doorTimer;
        private System.Windows.Forms.Timer elevatorTimer;

        private IElevatorService _elevatorService;
        private IDatabaseService _databaseService;
        private IStateMachine _stateMachine;

        private Label lblConnectionStatus;
        private Button btnRefreshData;

        // Animation control variables
        private bool doorsOpening = false;
        private bool doorsClosing = false;
        private bool elevatorMoving = false;
        private int currentFloor = 1;
        private int targetFloor = 1;
        private bool waitingForDoorsToClose = false;

        private const string ConnectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LiftSystem01;Integrated Security=true;TrustServerCertificate=true;";

        // Floor positions
        private const int FirstFloorPosition = 326;
        private const int SecondFloorPosition = 70;

        public ElevatorForm()
        {
            InitializeComponent();
            InitializeServices();
            InitializeCustomComponents();
        }

        private void InitializeServices()
        {
            _databaseService = new DatabaseService(ConnectionString);
            _stateMachine = new StateMachineService();
            _elevatorService = new ElevatorService(_stateMachine, _databaseService);

            _elevatorService.StateChanged += OnElevatorStateChanged;
        }

        private async void InitializeCustomComponents()
        {
            // Initialize timers
            doorTimer = new System.Windows.Forms.Timer();
            elevatorTimer = new System.Windows.Forms.Timer();

            InitializeDatabaseControls();
            InitializeDoorTimer();
            InitializeElevatorTimer();

            // Initialize services
            await _elevatorService.InitializeAsync();

            // Set initial lift position
            MovingLift.Location = GetLiftPositionBehindDoors();
            MovingLift.Visible = true;
            button1.Visible = false;
            button2.Visible = false;

            // Hook up events
            DoorOpen.Click += BtnOpenDoors_Click;
            DoorClose.Click += BtnCloseDoors_Click;
            floor2.Click += BtnCallToSecond_Click;
            button3.Click += BtnCallToFirst_Click;
            button4.Click += BtnEmergencyStop_Click;

            // Configure existing DatabaseData grid
            ConfigureExistingDataGridView();

            // Load initial data
            await LoadLiftLogsAsync();
        }

        private async void OnElevatorStateChanged(object? sender, ElevatorEventArgs e)
        {
            this.BeginInvoke(new Action(async () =>
            {
                Console.WriteLine($"State changed: {e.OperationType} - Floor {e.CurrentFloor} -> {e.TargetFloor}");
                UpdateConnectionStatus($"Operation: {e.OperationType}");

                // Connect state changes to animations
                switch (e.OperationType)
                {
                    case "MoveToFloor":
                        targetFloor = e.TargetFloor;
                        if (!AreDoorsClosed())
                        {
                            waitingForDoorsToClose = true;
                            CloseDoors();
                        }
                        else
                        {
                            StartElevatorMovement();
                        }
                        break;
                    case "OpenDoors":
                        OpenDoors();
                        break;
                    case "CloseDoors":
                        CloseDoors();
                        break;
                    case "EmergencyStop":
                        EmergencyStopAnimations();
                        break;
                }

                // Auto-refresh after state change
                await AutoRefreshDataGrid();
            }));
        }

        // ANIMATION METHODS
        private void InitializeDoorTimer()
        {
            doorTimer.Interval = 50;
            doorTimer.Tick += DoorTimer_Tick;
        }

        private void InitializeElevatorTimer()
        {
            elevatorTimer.Interval = 20;
            elevatorTimer.Tick += ElevatorTimer_Tick;
        }

        private Point GetLiftPositionBehindDoors()
        {
            return new Point(leftdoor1ndfloor.Left, FirstFloorPosition);
        }

        private Point GetLiftPositionForFloor(int floor)
        {
            return floor == 1
                ? new Point(leftdoor1ndfloor.Left, FirstFloorPosition)
                : new Point(leftdoor2ndfloor.Left, SecondFloorPosition);
        }

        private async void DoorTimer_Tick(object? sender, EventArgs e)
        {
            if (doorsOpening)
            {
                if (currentFloor == 1)
                {
                    if (leftdoor1ndfloor.Width > 0)
                    {
                        leftdoor1ndfloor.Width -= 5;
                        Rightdoor1ndfloor.Width -= 5;
                        Rightdoor1ndfloor.Left += 5;
                    }
                    else
                    {
                        doorsOpening = false;
                        doorTimer.Stop();
                        await _elevatorService.LogOperationAsync("Doors Opened");
                        await AutoRefreshDataGrid();
                    }
                }
                else if (currentFloor == 2)
                {
                    if (leftdoor2ndfloor.Width > 0)
                    {
                        leftdoor2ndfloor.Width -= 5;
                        Rightdoor2ndfloor.Width -= 5;
                        Rightdoor2ndfloor.Left += 5;
                    }
                    else
                    {
                        doorsOpening = false;
                        doorTimer.Stop();
                        await _elevatorService.LogOperationAsync("Doors Opened");
                        await AutoRefreshDataGrid();
                    }
                }
            }
            else if (doorsClosing)
            {
                if (currentFloor == 1)
                {
                    if (leftdoor1ndfloor.Width < 60)
                    {
                        leftdoor1ndfloor.Width += 5;
                        Rightdoor1ndfloor.Width += 5;
                        Rightdoor1ndfloor.Left -= 5;
                    }
                    else
                    {
                        doorsClosing = false;
                        doorTimer.Stop();
                        await _elevatorService.LogOperationAsync("Doors Closed");
                        await AutoRefreshDataGrid();

                        if (waitingForDoorsToClose)
                        {
                            waitingForDoorsToClose = false;
                            StartElevatorMovement();
                        }
                    }
                }
                else if (currentFloor == 2)
                {
                    if (leftdoor2ndfloor.Width < 60)
                    {
                        leftdoor2ndfloor.Width += 5;
                        Rightdoor2ndfloor.Width += 5;
                        Rightdoor2ndfloor.Left -= 5;
                    }
                    else
                    {
                        doorsClosing = false;
                        doorTimer.Stop();
                        await _elevatorService.LogOperationAsync("Doors Closed");
                        await AutoRefreshDataGrid();

                        if (waitingForDoorsToClose)
                        {
                            waitingForDoorsToClose = false;
                            StartElevatorMovement();
                        }
                    }
                }
            }
        }

        private async void ElevatorTimer_Tick(object? sender, EventArgs e)
        {
            if (elevatorMoving)
            {
                int speed = 5;
                int currentLiftPosition = MovingLift.Top;

                if (targetFloor == 2 && currentLiftPosition > SecondFloorPosition)
                {
                    MovingLift.Top -= speed;
                }
                else if (targetFloor == 1 && currentLiftPosition < FirstFloorPosition)
                {
                    MovingLift.Top += speed;
                }
                else
                {
                    elevatorMoving = false;
                    elevatorTimer.Stop();
                    currentFloor = targetFloor;
                    MovingLift.Location = GetLiftPositionForFloor(currentFloor);
                    await _elevatorService.LogOperationAsync($"Arrived at Floor {currentFloor}");
                    await AutoRefreshDataGrid();
                    OpenDoors();
                }
            }
        }

        private async void StartElevatorMovement()
        {
            elevatorMoving = true;
            elevatorTimer.Start();
            await _elevatorService.LogOperationAsync($"Moving from Floor {currentFloor} to {targetFloor}");
            await AutoRefreshDataGrid();
        }

        private void OpenDoors()
        {
            if (!elevatorMoving)
            {
                doorsOpening = true;
                doorsClosing = false;
                doorTimer.Start();
            }
        }

        private void CloseDoors()
        {
            if (!elevatorMoving && (doorsOpening || !doorsClosing))
            {
                doorsClosing = true;
                doorsOpening = false;
                doorTimer.Start();
            }
        }

        private bool AreDoorsClosed()
        {
            if (currentFloor == 1)
            {
                return leftdoor1ndfloor.Width >= 60 && Rightdoor1ndfloor.Width >= 57;
            }
            else
            {
                return leftdoor2ndfloor.Width >= 60 && Rightdoor2ndfloor.Width >= 60;
            }
        }

        private void EmergencyStopAnimations()
        {
            doorTimer.Stop();
            elevatorTimer.Stop();
            doorsOpening = false;
            doorsClosing = false;
            elevatorMoving = false;
            waitingForDoorsToClose = false;
        }

        // DATABASE AUTO-REFRESH METHOD
        private async Task AutoRefreshDataGrid()
        {
            try
            {
                // Small delay to ensure database commit is complete
                await Task.Delay(100);

                // Refresh the data grid
                await LoadLiftLogsAsync();

                Console.WriteLine("✅ Data grid auto-refreshed");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Auto-refresh failed: {ex.Message}");
            }
        }

        // DATABASE AND UI METHODS
        private void InitializeDatabaseControls()
        {
            lblConnectionStatus = new Label();
            lblConnectionStatus.Location = new Point(650, 20);
            lblConnectionStatus.Size = new Size(300, 25);
            lblConnectionStatus.Text = "Testing connection...";
            lblConnectionStatus.ForeColor = Color.Blue;
            lblConnectionStatus.Font = new Font("Arial", 9, FontStyle.Bold);

            btnRefreshData = new Button();
            btnRefreshData.Text = "Refresh Data";
            btnRefreshData.Location = new Point(960, 20);
            btnRefreshData.Size = new Size(80, 25);
            btnRefreshData.Click += BtnRefreshData_Click;
            btnRefreshData.BackColor = Color.LightBlue;

            this.Controls.Add(lblConnectionStatus);
            this.Controls.Add(btnRefreshData);
        }

        private async void BtnRefreshData_Click(object? sender, EventArgs e)
        {
            await LoadLiftLogsAsync();
        }

        private async Task LoadLiftLogsAsync()
        {
            try
            {
                var dataTable = await _databaseService.GetLiftLogsAsync();
                UpdateDataGridView(dataTable);
                UpdateConnectionStatus($"✅ Connected - {dataTable.Rows.Count} records");
            }
            catch (Exception ex)
            {
                UpdateConnectionStatus("❌ Load failed");
                Console.WriteLine($"❌ Error loading logs: {ex.Message}");
            }
        }

        private void ConfigureExistingDataGridView()
        {
            if (DatabaseData != null)
            {
                DatabaseData.Location = new Point(810, 50);
                DatabaseData.Size = new Size(400, 500);
                DatabaseData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                DatabaseData.ScrollBars = ScrollBars.Vertical;
                DatabaseData.Visible = true;
                DatabaseData.ReadOnly = true;
                DatabaseData.AllowUserToAddRows = false;
                DatabaseData.AllowUserToDeleteRows = false;
                DatabaseData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                DatabaseData.BackgroundColor = SystemColors.Window;
                DatabaseData.BorderStyle = BorderStyle.Fixed3D;
                DatabaseData.MultiSelect = false;
            }
        }

        private void UpdateDataGridView(DataTable dataTable)
        {
            try
            {
                if (DatabaseData == null) return;

                if (DatabaseData.InvokeRequired)
                {
                    DatabaseData.Invoke(new Action(() => {
                        DatabaseData.DataSource = null;
                        DatabaseData.DataSource = dataTable;
                        FormatDataGridViewAsTable();
                        DatabaseData.Refresh();
                    }));
                }
                else
                {
                    DatabaseData.DataSource = null;
                    DatabaseData.DataSource = dataTable;
                    FormatDataGridViewAsTable();
                    DatabaseData.Refresh();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating DataGridView: {ex.Message}");
            }
        }

        private void FormatDataGridViewAsTable()
        {
            if (DatabaseData == null || DatabaseData.Columns.Count == 0) return;

            try
            {
                DatabaseData.BorderStyle = BorderStyle.Fixed3D;
                DatabaseData.CellBorderStyle = DataGridViewCellBorderStyle.Single;
                DatabaseData.GridColor = Color.LightGray;

                DatabaseData.ColumnHeadersDefaultCellStyle.BackColor = Color.SteelBlue;
                DatabaseData.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                DatabaseData.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
                DatabaseData.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DatabaseData.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised;

                DatabaseData.DefaultCellStyle.Font = new Font("Arial", 9);
                DatabaseData.DefaultCellStyle.BackColor = Color.White;
                DatabaseData.DefaultCellStyle.ForeColor = Color.Black;
                DatabaseData.AlternatingRowsDefaultCellStyle.BackColor = Color.LightCyan;

                DatabaseData.DefaultCellStyle.SelectionBackColor = Color.LightSteelBlue;
                DatabaseData.DefaultCellStyle.SelectionForeColor = Color.Black;
                DatabaseData.EnableHeadersVisualStyles = false;
                DatabaseData.RowHeadersVisible = false;
                DatabaseData.AllowUserToResizeRows = true;
                DatabaseData.AllowUserToOrderColumns = false;
                DatabaseData.ReadOnly = true;
                DatabaseData.MultiSelect = false;
                DatabaseData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                // Set column headers
                if (DatabaseData.Columns.Contains("Id"))
                    DatabaseData.Columns["Id"].HeaderText = "ID";
                if (DatabaseData.Columns.Contains("CurrentFloor"))
                    DatabaseData.Columns["CurrentFloor"].HeaderText = "Current Floor";
                if (DatabaseData.Columns.Contains("TargetFloor"))
                    DatabaseData.Columns["TargetFloor"].HeaderText = "Target Floor";
                if (DatabaseData.Columns.Contains("Moving"))
                    DatabaseData.Columns["Moving"].HeaderText = "Is Moving";
                if (DatabaseData.Columns.Contains("OperationType"))
                    DatabaseData.Columns["OperationType"].HeaderText = "Operation Type";
                if (DatabaseData.Columns.Contains("Timestamp"))
                    DatabaseData.Columns["Timestamp"].HeaderText = "Time Stamp";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error formatting DataGridView: {ex.Message}");
            }
        }

        private void UpdateConnectionStatus(string status)
        {
            if (lblConnectionStatus.InvokeRequired)
            {
                lblConnectionStatus.Invoke(new Action(() =>
                {
                    lblConnectionStatus.Text = status;
                    lblConnectionStatus.ForeColor = status.Contains("✅") ? Color.Green : Color.Red;
                }));
            }
            else
            {
                lblConnectionStatus.Text = status;
                lblConnectionStatus.ForeColor = status.Contains("✅") ? Color.Green : Color.Red;
            }
        }

        // EVENT HANDLERS
        private async void BtnOpenDoors_Click(object? sender, EventArgs e)
        {
            if (await _elevatorService.CanPerformOperationAsync())
            {
                _elevatorService.OpenDoors();
                await _elevatorService.LogOperationAsync("Manual Door Open");
                await AutoRefreshDataGrid();
            }
        }

        private async void BtnCloseDoors_Click(object? sender, EventArgs e)
        {
            if (await _elevatorService.CanPerformOperationAsync())
            {
                _elevatorService.CloseDoors();
                await _elevatorService.LogOperationAsync("Manual Door Close");
                await AutoRefreshDataGrid();
            }
        }

        private async void BtnEmergencyStop_Click(object? sender, EventArgs e)
        {
            _elevatorService.EmergencyStop();
            await _elevatorService.LogOperationAsync("EMERGENCY STOP");
            await AutoRefreshDataGrid();
            MessageBox.Show("Elevator emergency stop activated!", "Emergency",
                          MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void BtnCallToFirst_Click(object? sender, EventArgs e)
        {
            if (await _elevatorService.CanPerformOperationAsync())
            {
                _elevatorService.MoveToFloor(1);
                await _elevatorService.LogOperationAsync("Called to 1st Floor");
                await AutoRefreshDataGrid();
            }
        }

        private async void BtnCallToSecond_Click(object? sender, EventArgs e)
        {
            if (await _elevatorService.CanPerformOperationAsync())
            {
                _elevatorService.MoveToFloor(2);
                await _elevatorService.LogOperationAsync("Called to 2nd Floor");
                await AutoRefreshDataGrid();
            }
        }

        // Empty event handlers for designer
        private void button1_Click_1(object sender, EventArgs e) { }
        private void button3_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e) { }
        private void button4_Click_1(object sender, EventArgs e) { }
        private void DoorClose_Click(object sender, EventArgs e) { }
        private void button3_Click_1(object sender, EventArgs e) { }
        private void MovingLift_Click(object sender, EventArgs e) { }
        private void DatabaseData_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            doorTimer?.Stop();
            elevatorTimer?.Stop();
            base.OnFormClosing(e);
        }

        private void ElevatorForm_Load(object sender, EventArgs e)
        {
            MovingLift.Location = GetLiftPositionBehindDoors();
            MovingLift.Visible = true;
            button1.Visible = false;
            button2.Visible = false;
        }
    }
}