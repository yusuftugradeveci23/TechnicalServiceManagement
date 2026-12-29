using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.BarCode;
using DevExpress.XtraTab;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using TechnicalServiceManagement.DataAccess;
using TechnicalServiceManagement.Entities.Concrete;
using TechnicalServiceManagement.Entities.Enums;
using TechnicalServiceManagement.Services;
using BorderSide = DevExpress.XtraPrinting.BorderSide;

namespace TechnicalServiceManagement.UI
{
    public partial class MainForm : XtraForm
    {
        private readonly ICustomerService _customerService;
        private readonly IServiceRecordService _serviceRecordService;

        private GridControl gridControlCustomers;
        private GridView gridViewCustomers;

        private LabelControl lblValTotalCustomers;
        private LabelControl lblValPending;
        private LabelControl lblValInspection;
        private LabelControl lblValCompleted;
        private LabelControl lblValTotalRevenue;

        private ChartControl chartStatusDistribution;
        private ChartControl chartRevenueComparison;

        private bool _isDarkTheme = true;

        public MainForm()
        {
            InitializeComponent();
            this.Text = "Kurumsal Teknik Servis ve Operasyon Yönetimi";
            this.StartPosition = FormStartPosition.CenterScreen;

            _customerService = new CustomerService();
            _serviceRecordService = new ServiceRecordService();

            InitializeDashboardHeader();
            InitializeServiceRecordsTab();
            InitializeCustomersTab();
            InitializeAnalyticsTab();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            EnsureDatabaseSchema();
            SeedInitialData();
            LoadServiceRecords();
            LoadCustomers();
            UpdateDashboardStats();
        }

        private void ToggleTheme()
        {
            _isDarkTheme = !_isDarkTheme;
            if (_isDarkTheme)
            {
                UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Black);
            }
            else
            {
                UserLookAndFeel.Default.SetSkinStyle(SkinStyle.Office2019Colorful);
            }
        }

        private Bitmap GenerateQrBitmap(string qrText, int size = 160)
        {
            using var barCode = new BarCodeControl
            {
                Size = new Size(size, size),
                Text = qrText,
                ShowText = false,
                AutoModule = true,
                Padding = new Padding(4),
                BackColor = Color.White,
                ForeColor = Color.Black,
                Symbology = new QRCodeGenerator
                {
                    CompactionMode = QRCodeCompactionMode.Byte,
                    ErrorCorrectionLevel = QRCodeErrorCorrectionLevel.M
                }
            };

            barCode.CreateControl();
            var bmp = new Bitmap(size, size);
            barCode.DrawToBitmap(bmp, new Rectangle(0, 0, size, size));
            return bmp;
        }

        private void EnsureDatabaseSchema()
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated();
            try
            {
                context.Database.ExecuteSqlRaw(@"
                    IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ServiceStatusLogs' AND xtype='U')
                    CREATE TABLE ServiceStatusLogs (
                        Id INT IDENTITY(1,1) PRIMARY KEY,
                        ServiceRecordId INT NOT NULL,
                        OldStatus INT NOT NULL,
                        NewStatus INT NOT NULL,
                        Note NVARCHAR(MAX),
                        CreatedDate DATETIME2 NOT NULL,
                        IsActive BIT NOT NULL,
                        CONSTRAINT FK_ServiceStatusLogs_ServiceRecords FOREIGN KEY (ServiceRecordId) REFERENCES ServiceRecords(Id) ON DELETE CASCADE
                    );");
            }
            catch
            {
                // Tablo zaten mevcutsa devam et
            }
        }

        private string GetStatusText(ServiceStatus status) => status switch
        {
            ServiceStatus.Pending => "Beklemede",
            ServiceStatus.UnderInspection => "İncelemede",
            ServiceStatus.AwaitingApproval => "Onay Bekliyor",
            ServiceStatus.InRepair => "Onarımda",
            ServiceStatus.WaitingForPart => "Parça Bekliyor",
            ServiceStatus.Completed => "Tamamlandı",
            ServiceStatus.Delivered => "Teslim Edildi",
            _ => status.ToString()
        };

        private void InitializeDashboardHeader()
        {
            var bannerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52
            };
            bannerPanel.Paint += (s, e) =>
            {
                using var brush = new LinearGradientBrush(
                    bannerPanel.ClientRectangle,
                    Color.FromArgb(30, 58, 138),
                    Color.FromArgb(109, 40, 217),
                    LinearGradientMode.Horizontal);
                e.Graphics.FillRectangle(brush, bannerPanel.ClientRectangle);
            };

            var lblBannerTitle = new Label
            {
                Text = "⚡ KURUMSAL TEKNİK SERVİS VE OPERASYON YÖNETİMİ",
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0)
            };

            var rightHeaderPanel = new Panel
            {
                Dock = DockStyle.Right,
                Width = 140,
                BackColor = Color.Transparent
            };

            var btnTheme = new SimpleButton
            {
                Text = "Tema Değiştir",
                Size = new Size(112, 28),
                Location = new Point(12, 12)
            };
            btnTheme.LookAndFeel.UseDefaultLookAndFeel = false;
            btnTheme.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnTheme.Appearance.BackColor = Color.FromArgb(51, 65, 85);
            btnTheme.Appearance.ForeColor = Color.White;
            btnTheme.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            btnTheme.Click += (s, e) => ToggleTheme();

            rightHeaderPanel.Controls.Add(btnTheme);

            bannerPanel.Controls.Add(lblBannerTitle);
            bannerPanel.Controls.Add(rightHeaderPanel);

            var dashboardPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 96,
                BorderStyle = BorderStyles.NoBorder,
                Padding = new Padding(10, 8, 10, 6)
            };
            dashboardPanel.Appearance.BackColor = Color.FromArgb(24, 28, 38);
            dashboardPanel.Appearance.Options.UseBackColor = true;

            var tableLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = Color.Transparent
            };

            for (int i = 0; i < 5; i++)
            {
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20f));
            }
            tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            tableLayout.Controls.Add(CreateStatCard("TOPLAM MÜŞTERİ", "0", Color.FromArgb(56, 189, 248), out lblValTotalCustomers), 0, 0);
            tableLayout.Controls.Add(CreateStatCard("BEKLEYEN CİHAZ", "0", Color.FromArgb(251, 146, 60), out lblValPending), 1, 0);
            tableLayout.Controls.Add(CreateStatCard("İNCELEMEDE", "0", Color.FromArgb(96, 165, 250), out lblValInspection), 2, 0);
            tableLayout.Controls.Add(CreateStatCard("TAMAMLANAN", "0", Color.FromArgb(52, 211, 153), out lblValCompleted), 3, 0);
            tableLayout.Controls.Add(CreateStatCard("TOPLAM CİRO (TAHMİNİ / KESİN)", "₺0,00", Color.FromArgb(192, 132, 252), out lblValTotalRevenue), 4, 0);

            dashboardPanel.Controls.Add(tableLayout);

            this.Controls.Add(dashboardPanel);
            this.Controls.Add(bannerPanel);
            dashboardPanel.SendToBack();
            bannerPanel.SendToBack();
        }

        private PanelControl CreateStatCard(string title, string initialValue, Color neonColor, out LabelControl valueLabel)
        {
            var card = new PanelControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(5),
                BorderStyle = BorderStyles.NoBorder
            };
            card.Appearance.BackColor = Color.FromArgb(32, 38, 52);
            card.Appearance.Options.UseBackColor = true;

            var leftBar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = neonColor
            };

            var lblTitle = new LabelControl
            {
                Text = title,
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.None,
                Height = 24,
                Padding = new Padding(12, 8, 0, 0)
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 8f, FontStyle.Bold);
            lblTitle.Appearance.ForeColor = Color.FromArgb(180, 190, 210);

            valueLabel = new LabelControl
            {
                Text = initialValue,
                Dock = DockStyle.Fill,
                AutoSizeMode = LabelAutoSizeMode.None,
                Padding = new Padding(12, 2, 0, 0)
            };
            valueLabel.Appearance.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
            valueLabel.Appearance.ForeColor = neonColor;

            card.Controls.Add(valueLabel);
            card.Controls.Add(lblTitle);
            card.Controls.Add(leftBar);

            return card;
        }

        private void UpdateDashboardStats()
        {
            using var context = new AppDbContext();
            var activeCustomers = context.Customers.Count(c => c.IsActive);
            var records = context.ServiceRecords.Where(r => r.IsActive).ToList();

            int pendingCount = records.Count(r => r.Status == ServiceStatus.Pending);
            int inspectionCount = records.Count(r => r.Status == ServiceStatus.UnderInspection);
            int completedCount = records.Count(r => r.Status == ServiceStatus.Completed || r.Status == ServiceStatus.Delivered);

            decimal totalRevenue = records.Sum(r => r.FinalCost > 0 ? r.FinalCost : r.EstimatedCost);

            lblValTotalCustomers.Text = activeCustomers.ToString();
            lblValPending.Text = pendingCount.ToString();
            lblValInspection.Text = inspectionCount.ToString();
            lblValCompleted.Text = completedCount.ToString();
            lblValTotalRevenue.Text = totalRevenue.ToString("C2");

            RefreshAnalyticsCharts(records);
        }

        private void InitializeAnalyticsTab()
        {
            var analyticsPage = new XtraTabPage
            {
                Text = "📊 Analiz & Grafikler"
            };

            var splitLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(10),
                BackColor = Color.Transparent
            };
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52f));
            splitLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48f));
            splitLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            chartStatusDistribution = new ChartControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6)
            };
            chartStatusDistribution.Titles.Add(new ChartTitle
            {
                Text = "Servis Durumlarına Göre Cihaz Dağılımı",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextColor = Color.FromArgb(56, 189, 248)
            });
            chartStatusDistribution.Legend.Visibility = DefaultBoolean.True;
            chartStatusDistribution.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
            chartStatusDistribution.Legend.AlignmentVertical = LegendAlignmentVertical.Bottom;
            chartStatusDistribution.Legend.Direction = LegendDirection.LeftToRight;

            chartRevenueComparison = new ChartControl
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(6)
            };
            chartRevenueComparison.Titles.Add(new ChartTitle
            {
                Text = "Finansal Özet: Tahmini vs. Kesinleşen Tutar (TL)",
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                TextColor = Color.FromArgb(192, 132, 252)
            });
            chartRevenueComparison.Legend.Visibility = DefaultBoolean.False;

            splitLayout.Controls.Add(chartStatusDistribution, 0, 0);
            splitLayout.Controls.Add(chartRevenueComparison, 1, 0);

            analyticsPage.Controls.Add(splitLayout);
            xtraTabControl1.TabPages.Add(analyticsPage);
        }

        private void RefreshAnalyticsCharts(List<ServiceRecord> records)
        {
            if (chartStatusDistribution == null || chartRevenueComparison == null) return;

            chartStatusDistribution.Series.Clear();
            var statusSeries = new Series("Durum Dağılımı", ViewType.Doughnut);

            var statusGroups = records
                .GroupBy(r => r.Status)
                .Select(g => new
                {
                    Label = GetStatusText(g.Key),
                    Count = g.Count(),
                    Color = g.Key switch
                    {
                        ServiceStatus.Pending => Color.FromArgb(251, 146, 60),
                        ServiceStatus.UnderInspection => Color.FromArgb(56, 189, 248),
                        ServiceStatus.AwaitingApproval => Color.FromArgb(250, 204, 21),
                        ServiceStatus.InRepair => Color.FromArgb(192, 132, 252),
                        ServiceStatus.WaitingForPart => Color.FromArgb(244, 114, 182),
                        ServiceStatus.Completed => Color.FromArgb(52, 211, 153),
                        ServiceStatus.Delivered => Color.FromArgb(16, 185, 129),
                        _ => Color.CornflowerBlue
                    }
                })
                .ToList();

            foreach (var item in statusGroups)
            {
                var pt = new SeriesPoint(item.Label, item.Count) { Color = item.Color };
                statusSeries.Points.Add(pt);
            }

            statusSeries.LabelsVisibility = DefaultBoolean.True;
            statusSeries.Label.TextPattern = "{A}: {V} Adet ({VP:P0})";
            if (statusSeries.View is DoughnutSeriesView doughnutView)
            {
                doughnutView.HoleRadiusPercent = 55;
            }
            chartStatusDistribution.Series.Add(statusSeries);

            chartRevenueComparison.Series.Clear();
            var revenueSeries = new Series("Tutarlar", ViewType.Bar);

            decimal totalEstimated = records.Sum(r => r.EstimatedCost);
            decimal totalFinal = records.Sum(r => r.FinalCost);
            decimal pendingCollection = records.Where(r => r.FinalCost == 0).Sum(r => r.EstimatedCost);

            revenueSeries.Points.Add(new SeriesPoint("AI Tahmini Toplam", totalEstimated) { Color = Color.FromArgb(56, 189, 248) });
            revenueSeries.Points.Add(new SeriesPoint("Kesinleşen Tahsilat", totalFinal) { Color = Color.FromArgb(52, 211, 153) });
            revenueSeries.Points.Add(new SeriesPoint("Devam Eden İş Tutarı", pendingCollection) { Color = Color.FromArgb(251, 146, 60) });

            revenueSeries.LabelsVisibility = DefaultBoolean.True;
            revenueSeries.Label.TextPattern = "{V:c2}";

            if (revenueSeries.View is SideBySideBarSeriesView barView)
            {
                barView.BarWidth = 0.45;
                barView.ColorEach = true;
            }

            chartRevenueComparison.Series.Add(revenueSeries);
        }

        private void ApplyQuickStatusFilter(ServiceStatus? statusFilter)
        {
            if (statusFilter == null)
            {
                gridView1.ActiveFilterString = string.Empty;
            }
            else
            {
                gridView1.ActiveFilterString = $"[Status] = {(int)statusFilter.Value}";
            }
        }

        private void InitializeServiceRecordsTab()
        {
            var topPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 52,
                BorderStyle = BorderStyles.NoBorder
            };

            simpleButton1.Parent = topPanel;
            simpleButton1.Text = "+ Yeni Servis Kaydı";
            simpleButton1.SetBounds(10, 10, 155, 32);
            simpleButton1.LookAndFeel.UseDefaultLookAndFeel = false;
            simpleButton1.LookAndFeel.Style = LookAndFeelStyle.Flat;
            simpleButton1.Appearance.BackColor = Color.FromArgb(37, 99, 235);
            simpleButton1.Appearance.ForeColor = Color.White;
            simpleButton1.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            simpleButton1.Click += simpleButton1_Click;

            var btnSelectStatus = new SimpleButton
            {
                Parent = topPanel,
                Text = "Durum Seç ▼",
                Width = 125,
                Height = 32,
                Left = 175,
                Top = 10
            };
            btnSelectStatus.LookAndFeel.UseDefaultLookAndFeel = false;
            btnSelectStatus.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnSelectStatus.Appearance.BackColor = Color.FromArgb(217, 119, 6);
            btnSelectStatus.Appearance.ForeColor = Color.White;
            btnSelectStatus.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnSelectStatus.Click += BtnSelectStatus_Click;

            var btnViewDetails = new SimpleButton
            {
                Parent = topPanel,
                Text = "Detay & Geçmiş",
                Width = 125,
                Height = 32,
                Left = 310,
                Top = 10
            };
            btnViewDetails.LookAndFeel.UseDefaultLookAndFeel = false;
            btnViewDetails.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnViewDetails.Appearance.BackColor = Color.FromArgb(124, 58, 237);
            btnViewDetails.Appearance.ForeColor = Color.White;
            btnViewDetails.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnViewDetails.Click += (s, e) => ShowSelectedRecordDetails();

            var btnReceipt = new SimpleButton
            {
                Parent = topPanel,
                Text = "Teslim Fişi / PDF",
                Width = 130,
                Height = 32,
                Left = 445,
                Top = 10
            };
            btnReceipt.LookAndFeel.UseDefaultLookAndFeel = false;
            btnReceipt.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnReceipt.Appearance.BackColor = Color.FromArgb(14, 116, 144);
            btnReceipt.Appearance.ForeColor = Color.White;
            btnReceipt.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnReceipt.Click += BtnReceipt_Click;

            var btnEditRecord = new SimpleButton
            {
                Parent = topPanel,
                Text = "Düzenle",
                Width = 95,
                Height = 32,
                Left = 585,
                Top = 10
            };
            btnEditRecord.LookAndFeel.UseDefaultLookAndFeel = false;
            btnEditRecord.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnEditRecord.Appearance.BackColor = Color.FromArgb(79, 70, 229);
            btnEditRecord.Appearance.ForeColor = Color.White;
            btnEditRecord.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnEditRecord.Click += (s, e) => EditSelectedRecord();

            var btnDeleteRecord = new SimpleButton
            {
                Parent = topPanel,
                Text = "Kaydı Sil",
                Width = 95,
                Height = 32,
                Left = 690,
                Top = 10
            };
            btnDeleteRecord.LookAndFeel.UseDefaultLookAndFeel = false;
            btnDeleteRecord.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnDeleteRecord.Appearance.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteRecord.Appearance.ForeColor = Color.White;
            btnDeleteRecord.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnDeleteRecord.Click += BtnDeleteRecord_Click;

            var btnExportExcel = new SimpleButton
            {
                Parent = topPanel,
                Text = "Excel'e Aktar",
                Width = 115,
                Height = 32,
                Left = 795,
                Top = 10
            };
            btnExportExcel.LookAndFeel.UseDefaultLookAndFeel = false;
            btnExportExcel.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnExportExcel.Appearance.BackColor = Color.FromArgb(5, 150, 105);
            btnExportExcel.Appearance.ForeColor = Color.White;
            btnExportExcel.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnExportExcel.Click += BtnExportExcel_Click;

            var btnQrLabel = new SimpleButton
            {
                Parent = topPanel,
                Text = "QR Etiket",
                Width = 100,
                Height = 32,
                Left = 920,
                Top = 10
            };
            btnQrLabel.LookAndFeel.UseDefaultLookAndFeel = false;
            btnQrLabel.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnQrLabel.Appearance.BackColor = Color.FromArgb(15, 118, 110);
            btnQrLabel.Appearance.ForeColor = Color.White;
            btnQrLabel.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnQrLabel.Click += (s, e) => ShowQrLabelDialog();

            // Durum Bazlı Hızlı Filtre Çipleri
            var filterPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(8, 4, 8, 4),
                WrapContents = false,
                AutoScroll = true
            };

            void AddFilterChip(string text, ServiceStatus? status)
            {
                var chip = new SimpleButton
                {
                    Text = text,
                    Height = 26,
                    AutoSize = true,
                    Margin = new Padding(0, 0, 6, 0)
                };
                chip.Appearance.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
                chip.Click += (s, e) => ApplyQuickStatusFilter(status);
                filterPanel.Controls.Add(chip);
            }

            AddFilterChip("Tümü", null);
            AddFilterChip("Beklemede", ServiceStatus.Pending);
            AddFilterChip("İncelemede", ServiceStatus.UnderInspection);
            AddFilterChip("Onay Bekliyor", ServiceStatus.AwaitingApproval);
            AddFilterChip("Onarımda", ServiceStatus.InRepair);
            AddFilterChip("Parça Bekliyor", ServiceStatus.WaitingForPart);
            AddFilterChip("Tamamlandı", ServiceStatus.Completed);
            AddFilterChip("Teslim Edildi", ServiceStatus.Delivered);

            gridView1.OptionsBehavior.Editable = false;
            gridView1.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridView1.OptionsView.EnableAppearanceEvenRow = true;
            gridView1.OptionsView.ShowFooter = true;
            gridView1.OptionsHint.ShowCellHints = true;
            gridView1.RowHeight = 36;

            gridView1.CustomColumnDisplayText += GridView1_CustomColumnDisplayText;
            gridView1.RowCellStyle += GridView1_RowCellStyle;
            gridView1.DoubleClick += (s, e) => ShowSelectedRecordDetails();

            xtraTabPage1.Controls.Add(filterPanel);
            xtraTabPage1.Controls.Add(topPanel);
            topPanel.BringToFront();
            filterPanel.BringToFront();
            gridControlServiceRecords.Dock = DockStyle.Fill;
            gridControlServiceRecords.BringToFront();
        }

        private void EditSelectedRecord()
        {
            var selectedRecord = gridView1.GetFocusedRow() as ServiceRecord;
            if (selectedRecord == null)
            {
                XtraMessageBox.Show("Lütfen düzenlemek istediğiniz bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var editForm = new XtraForm
            {
                Text = $"Servis Kaydını Düzenle — #{selectedRecord.Id}",
                ClientSize = new Size(520, 410),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblDevice = new LabelControl { Text = "Cihaz Adı:", Location = new Point(20, 20) };
            var txtDevice = new TextEdit { Text = selectedRecord.DeviceName, Location = new Point(20, 40), Size = new Size(480, 26) };

            var lblSerial = new LabelControl { Text = "Seri No:", Location = new Point(20, 76) };
            var txtSerial = new TextEdit { Text = selectedRecord.SerialNumber, Location = new Point(20, 96), Size = new Size(480, 26) };

            var lblFault = new LabelControl { Text = "Arıza Açıklaması:", Location = new Point(20, 132) };
            var memoFault = new MemoEdit { Text = selectedRecord.FaultDescription, Location = new Point(20, 152), Size = new Size(480, 90) };

            var lblEst = new LabelControl { Text = "Tahmini Tutar (₺):", Location = new Point(20, 255) };
            var spnEst = new SpinEdit { Value = selectedRecord.EstimatedCost, Location = new Point(20, 275), Size = new Size(225, 26) };
            spnEst.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            spnEst.Properties.DisplayFormat.FormatString = "n2";
            spnEst.Properties.MaxValue = 1000000;

            var lblFinal = new LabelControl { Text = "Kesin Tutar (₺):", Location = new Point(275, 255) };
            var spnFinal = new SpinEdit { Value = selectedRecord.FinalCost, Location = new Point(275, 275), Size = new Size(225, 26) };
            spnFinal.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            spnFinal.Properties.DisplayFormat.FormatString = "n2";
            spnFinal.Properties.MaxValue = 1000000;

            var btnSave = new SimpleButton
            {
                Text = "Değişiklikleri Kaydet",
                Location = new Point(240, 340),
                Size = new Size(150, 36)
            };
            btnSave.LookAndFeel.UseDefaultLookAndFeel = false;
            btnSave.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnSave.Appearance.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Appearance.ForeColor = Color.White;
            btnSave.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnCancel = new SimpleButton
            {
                Text = "İptal",
                Location = new Point(400, 340),
                Size = new Size(100, 36),
                DialogResult = DialogResult.Cancel
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtDevice.Text))
                {
                    XtraMessageBox.Show("Cihaz adı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var context = new AppDbContext();
                var entity = context.ServiceRecords.Find(selectedRecord.Id);
                if (entity != null)
                {
                    entity.DeviceName = txtDevice.Text.Trim();
                    entity.SerialNumber = txtSerial.Text.Trim();
                    entity.FaultDescription = memoFault.Text.Trim();
                    entity.EstimatedCost = spnEst.Value;
                    entity.FinalCost = spnFinal.Value;
                    context.SaveChanges();
                }

                editForm.DialogResult = DialogResult.OK;
                editForm.Close();
            };

            editForm.Controls.AddRange(new Control[]
            {
                lblDevice, txtDevice, lblSerial, txtSerial, lblFault, memoFault,
                lblEst, spnEst, lblFinal, spnFinal, btnSave, btnCancel
            });

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadServiceRecords();
                UpdateDashboardStats();
            }
        }

        private void ShowQrLabelDialog()
        {
            var selectedRecord = gridView1.GetFocusedRow() as ServiceRecord;
            if (selectedRecord == null)
            {
                XtraMessageBox.Show("Lütfen QR etiketi oluşturmak istediğiniz bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var context = new AppDbContext();
            var fullRecord = context.ServiceRecords
                .Include(r => r.Customer)
                .FirstOrDefault(r => r.Id == selectedRecord.Id);

            if (fullRecord == null) return;

            string musteriAd = fullRecord.Customer != null
                ? $"{fullRecord.Customer.FirstName} {fullRecord.Customer.LastName}"
                : "Belirtilmemiş";
            decimal tutar = fullRecord.FinalCost > 0 ? fullRecord.FinalCost : fullRecord.EstimatedCost;

            string qrContent =
                $"FIS NO: SRV-{fullRecord.Id:D5}\n" +
                $"MUSTERI: {musteriAd}\n" +
                $"CIHAZ: {fullRecord.DeviceName}\n" +
                $"SERI NO: {fullRecord.SerialNumber}\n" +
                $"DURUM: {GetStatusText(fullRecord.Status)}\n" +
                $"TUTAR: {tutar:C2}\n" +
                $"TARIH: {fullRecord.CreatedDate:dd.MM.yyyy}";

            using var qrForm = new XtraForm
            {
                Text = $"QR Servis Etiketi — SRV-{fullRecord.Id:D5}",
                ClientSize = new Size(340, 410),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblTitle = new LabelControl
            {
                Text = $"SRV-{fullRecord.Id:D5}  |  {fullRecord.DeviceName}",
                Location = new Point(20, 16),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(300, 24)
            };
            lblTitle.Appearance.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
            lblTitle.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

            var picQr = new PictureBox
            {
                Image = GenerateQrBitmap(qrContent, 240),
                Size = new Size(240, 240),
                Location = new Point(50, 50),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblInfo = new LabelControl
            {
                Text = $"Müşteri: {musteriAd}\nDurum: {GetStatusText(fullRecord.Status)}   |   Tutar: {tutar:C2}\n(Telefon kameranızla taratabilirsiniz)",
                Location = new Point(20, 302),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(300, 56)
            };
            lblInfo.Appearance.TextOptions.HAlignment = HorzAlignment.Center;

            var btnClose = new SimpleButton
            {
                Text = "Kapat",
                Location = new Point(110, 366),
                Size = new Size(120, 32),
                DialogResult = DialogResult.OK
            };

            qrForm.Controls.AddRange(new Control[] { lblTitle, picQr, lblInfo, btnClose });
            qrForm.AcceptButton = btnClose;
            qrForm.ShowDialog(this);
        }

        private void BtnReceipt_Click(object sender, EventArgs e)
        {
            var selectedRecord = gridView1.GetFocusedRow() as ServiceRecord;
            if (selectedRecord == null)
            {
                XtraMessageBox.Show("Lütfen teslim fişi oluşturmak istediğiniz bir servis kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var context = new AppDbContext();
            var fullRecord = context.ServiceRecords
                .Include(r => r.Customer)
                .FirstOrDefault(r => r.Id == selectedRecord.Id);

            if (fullRecord == null) return;

            string musteriAd = fullRecord.Customer != null
                ? $"{fullRecord.Customer.FirstName} {fullRecord.Customer.LastName}"
                : "Belirtilmemiş";
            string musteriTel = fullRecord.Customer?.PhoneNumber ?? "-";
            string musteriAdres = string.IsNullOrWhiteSpace(fullRecord.Customer?.Address) ? "-" : fullRecord.Customer.Address;
            decimal odenecekTutar = fullRecord.FinalCost > 0 ? fullRecord.FinalCost : fullRecord.EstimatedCost;

            var ps = new PrintingSystem();
            var link = new Link(ps);

            link.CreateDetailArea += (s, args) =>
            {
                BrickGraphics g = args.Graph;
                g.BackColor = Color.White;
                g.ForeColor = Color.Black;

                float pageWidth = 650f;
                float y = 10f;

                g.Font = new Font("Segoe UI", 15f, FontStyle.Bold);
                g.BackColor = Color.FromArgb(30, 58, 138);
                g.ForeColor = Color.White;
                g.DrawString("  TEKNİK SERVİS TESLİM & BAKIM FİŞİ", Color.White, new RectangleF(0, y, pageWidth, 42), BorderSide.None);
                y += 50f;

                g.BackColor = Color.FromArgb(241, 245, 249);
                g.ForeColor = Color.Black;
                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                g.DrawString($"  Fiş No: SRV-{fullRecord.Id:D5}     |     Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}     |     Durum: {GetStatusText(fullRecord.Status)}",
                    Color.Black, new RectangleF(0, y, pageWidth, 28), BorderSide.All);
                y += 38f;

                g.BackColor = Color.White;
                g.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                g.DrawString("MÜŞTERİ BİLGİLERİ", Color.FromArgb(30, 58, 138), new RectangleF(0, y, pageWidth, 24), BorderSide.Bottom);
                y += 28f;

                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                g.DrawString($"Ad Soyad: {musteriAd}      |      Telefon: {musteriTel}", Color.Black, new RectangleF(0, y, pageWidth, 22), BorderSide.None);
                y += 22f;
                g.DrawString($"Adres: {musteriAdres}", Color.Black, new RectangleF(0, y, pageWidth, 22), BorderSide.None);
                y += 32f;

                g.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
                g.DrawString("CİHAZ VE ARIZA DETAYLARI", Color.FromArgb(30, 58, 138), new RectangleF(0, y, pageWidth, 24), BorderSide.Bottom);
                y += 28f;

                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                g.DrawString($"Cihaz Marka / Model: {fullRecord.DeviceName}      |      Seri No: {fullRecord.SerialNumber}", Color.Black, new RectangleF(0, y, pageWidth, 22), BorderSide.None);
                y += 26f;

                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                g.DrawString("Bildirilen Arıza:", Color.Black, new RectangleF(0, y, pageWidth, 20), BorderSide.None);
                y += 20f;
                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                g.DrawString(fullRecord.FaultDescription, Color.Black, new RectangleF(0, y, pageWidth, 52), BorderSide.All);
                y += 60f;

                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                g.DrawString("Teknik Servis & AI Ön Teşhis Özeti:", Color.Black, new RectangleF(0, y, pageWidth, 20), BorderSide.None);
                y += 20f;
                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
                g.DrawString(fullRecord.AiDiagnosisSummary, Color.Black, new RectangleF(0, y, pageWidth, 68), BorderSide.All);
                y += 78f;

                float colWidth = pageWidth / 3f;
                g.BackColor = Color.FromArgb(240, 253, 244);
                g.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                g.DrawString($"  Tahmini: {fullRecord.EstimatedCost:C2}", Color.FromArgb(21, 128, 61), new RectangleF(0, y, colWidth, 34), BorderSide.All);
                g.DrawString($"  Kesinleşen: {fullRecord.FinalCost:C2}", Color.FromArgb(21, 128, 61), new RectangleF(colWidth, y, colWidth, 34), BorderSide.All);
                g.DrawString($"  Ödenecek: {odenecekTutar:C2}", Color.FromArgb(21, 128, 61), new RectangleF(colWidth * 2, y, colWidth, 34), BorderSide.All);
                y += 52f;

                g.BackColor = Color.White;
                g.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                g.DrawString("Teslim Eden Yetkili İmza / Kaşe", Color.Black, new RectangleF(20, y, 250, 22), BorderSide.None);
                g.DrawString("Teslim Alan Müşteri İmza", Color.Black, new RectangleF(320, y, 200, 22), BorderSide.None);
                y += 45f;
                g.DrawString("....................................................", Color.Gray, new RectangleF(20, y, 250, 20), BorderSide.None);
                g.DrawString("........................................", Color.Gray, new RectangleF(320, y, 200, 20), BorderSide.None);

                // Sağ alt köşeye QR Takip Kodu çizimi (using olmadan, bellek önizlemede aktif kalsın)
                string qrData = $"SRV-{fullRecord.Id:D5} | {musteriAd} | {fullRecord.DeviceName} | {GetStatusText(fullRecord.Status)} | {odenecekTutar:C2}";
                Bitmap qrImage = GenerateQrBitmap(qrData, 110);
                g.DrawImage(qrImage, new RectangleF(pageWidth - 115f, y - 48f, 105f, 105f), BorderSide.All, Color.Transparent);
                g.Font = new Font("Segoe UI", 8f, FontStyle.Italic);
                g.DrawString("QR Takip Kodu", Color.Gray, new RectangleF(pageWidth - 115f, y + 60f, 105f, 18f), BorderSide.None);
            };

            link.CreateDocument();
            link.ShowRibbonPreviewDialog(this.LookAndFeel);
        }

        private void ShowSelectedRecordDetails()
        {
            var selectedRecord = gridView1.GetFocusedRow() as ServiceRecord;
            if (selectedRecord == null)
            {
                XtraMessageBox.Show("Lütfen detayını görüntülemek istediğiniz bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var context = new AppDbContext();
            var fullRecord = context.ServiceRecords
                .Include(r => r.Customer)
                .FirstOrDefault(r => r.Id == selectedRecord.Id);

            if (fullRecord == null) return;

            var statusLogs = context.ServiceStatusLogs
                .Where(l => l.ServiceRecordId == fullRecord.Id)
                .OrderByDescending(l => l.CreatedDate)
                .AsEnumerable()
                .Select(l => new
                {
                    Tarih = l.CreatedDate.ToString("dd.MM.yyyy HH:mm"),
                    EskiDurum = GetStatusText(l.OldStatus),
                    YeniDurum = GetStatusText(l.NewStatus),
                    Aciklama = l.Note
                })
                .ToList();

            string musteriBilgisi = fullRecord.Customer != null
                ? $"{fullRecord.Customer.FirstName} {fullRecord.Customer.LastName} ({fullRecord.Customer.PhoneNumber})"
                : "Bilinmiyor";

            // OOP / Polimorfizm: Kaydın cihaz türüne göre Device referansı üzerinden GetDeviceSummary() çağrısı
            TechnicalServiceManagement.Entities.Abstract.Device deviceSummaryObj =
                fullRecord.DeviceName.Contains("iPhone", StringComparison.OrdinalIgnoreCase) ||
                fullRecord.DeviceName.Contains("Samsung", StringComparison.OrdinalIgnoreCase) ||
                fullRecord.DeviceName.Contains("Telefon", StringComparison.OrdinalIgnoreCase)
                    ? new Phone
                    {
                        Brand = fullRecord.DeviceName.Split(' ')[0],
                        Model = fullRecord.DeviceName,
                        SerialNumber = fullRecord.SerialNumber,
                        ImeiNumber = fullRecord.SerialNumber,
                        StorageCapacityGb = 128,
                        BatteryHealthPercent = 90,
                        HasScreenDamage = fullRecord.FaultDescription.Contains("ekran", StringComparison.OrdinalIgnoreCase)
                    }
                    : new Computer
                    {
                        Brand = fullRecord.DeviceName.Split(' ')[0],
                        Model = fullRecord.DeviceName,
                        SerialNumber = fullRecord.SerialNumber,
                        Processor = "Intel / AMD",
                        RamCapacityGb = 16,
                        StorageInfo = "512GB NVMe SSD",
                        HasDedicatedGpu = fullRecord.DeviceName.Contains("ROG", StringComparison.OrdinalIgnoreCase) ||
                                          fullRecord.DeviceName.Contains("RTX", StringComparison.OrdinalIgnoreCase)
                    };

            using var detailForm = new XtraForm
            {
                Text = $"Servis Kaydı Tam Detayı & İşlem Geçmişi — #{fullRecord.Id}",
                ClientSize = new Size(740, 620),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblHeader = new LabelControl
            {
                Text = deviceSummaryObj.GetDeviceSummary(),
                Location = new Point(20, 14),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(700, 26)
            };
            lblHeader.Appearance.Font = new Font("Segoe UI", 12f, FontStyle.Bold);
            lblHeader.Appearance.ForeColor = Color.FromArgb(56, 189, 248);

            var lblSubInfo = new LabelControl
            {
                Text = $"Müşteri: {musteriBilgisi}\nGüncel Durum: {GetStatusText(fullRecord.Status)}   |   Kayıt Tarihi: {fullRecord.CreatedDate:dd.MM.yyyy HH:mm}\nTahmini Tutar: {fullRecord.EstimatedCost:C2}   |   Kesin Tutar: {fullRecord.FinalCost:C2}",
                Location = new Point(20, 44),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(700, 56)
            };

            var lblFaultTitle = new LabelControl
            {
                Text = "Arıza Açıklaması (Tam Metin):",
                Location = new Point(20, 108)
            };
            lblFaultTitle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            var memoFault = new MemoEdit
            {
                Text = fullRecord.FaultDescription,
                Location = new Point(20, 128),
                Size = new Size(700, 75)
            };
            memoFault.Properties.ReadOnly = true;

            var lblAiTitle = new LabelControl
            {
                Text = "✨ Yapay Zeka Ön Teşhis Raporu:",
                Location = new Point(20, 212)
            };
            lblAiTitle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblAiTitle.Appearance.ForeColor = Color.FromArgb(192, 132, 252);

            var memoAi = new MemoEdit
            {
                Text = fullRecord.AiDiagnosisSummary,
                Location = new Point(20, 232),
                Size = new Size(700, 95)
            };
            memoAi.Properties.ReadOnly = true;

            var lblLogTitle = new LabelControl
            {
                Text = "🕒 Servis Durum Geçmişi (Audit Log):",
                Location = new Point(20, 338)
            };
            lblLogTitle.Appearance.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            lblLogTitle.Appearance.ForeColor = Color.FromArgb(52, 211, 153);

            var gridLogs = new GridControl
            {
                Location = new Point(20, 360),
                Size = new Size(700, 195),
                DataSource = statusLogs
            };
            var viewLogs = new GridView(gridLogs);
            gridLogs.MainView = viewLogs;
            viewLogs.OptionsBehavior.Editable = false;
            viewLogs.OptionsView.ShowGroupPanel = false;
            viewLogs.OptionsView.ColumnAutoWidth = true;
            viewLogs.OptionsView.RowAutoHeight = true;
            viewLogs.OptionsView.ShowIndicator = false;

            var btnClose = new SimpleButton
            {
                Text = "Kapat",
                Location = new Point(600, 570),
                Size = new Size(120, 34),
                DialogResult = DialogResult.OK
            };

            detailForm.Controls.AddRange(new Control[]
            {
                lblHeader, lblSubInfo, lblFaultTitle, memoFault, lblAiTitle, memoAi, lblLogTitle, gridLogs, btnClose
            });

            gridLogs.ForceInitialize();
            if (viewLogs.Columns["Tarih"] != null) { viewLogs.Columns["Tarih"].Caption = "Tarih / Saat"; viewLogs.Columns["Tarih"].Width = 120; }
            if (viewLogs.Columns["EskiDurum"] != null) { viewLogs.Columns["EskiDurum"].Caption = "Eski Durum"; viewLogs.Columns["EskiDurum"].Width = 105; }
            if (viewLogs.Columns["YeniDurum"] != null) { viewLogs.Columns["YeniDurum"].Caption = "Yeni Durum"; viewLogs.Columns["YeniDurum"].Width = 105; }
            if (viewLogs.Columns["Aciklama"] != null)
            {
                viewLogs.Columns["Aciklama"].Caption = "İşlem Açıklaması";
                viewLogs.Columns["Aciklama"].Width = 370;
                var memoCol = new RepositoryItemMemoEdit();
                gridLogs.RepositoryItems.Add(memoCol);
                viewLogs.Columns["Aciklama"].ColumnEdit = memoCol;
            }

            detailForm.AcceptButton = btnClose;
            detailForm.ShowDialog(this);
        }

        private void BtnSelectStatus_Click(object sender, EventArgs e)
        {
            var selectedRecord = gridView1.GetFocusedRow() as ServiceRecord;
            if (selectedRecord == null)
            {
                XtraMessageBox.Show("Lütfen tablodan durumunu değiştirmek istediğiniz bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var menu = new DXPopupMenu();
            menu.Items.Add(new DXMenuItem("🟠 Beklemede", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.Pending)));
            menu.Items.Add(new DXMenuItem("🔵 İncelemede", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.UnderInspection)));
            menu.Items.Add(new DXMenuItem("🟡 Onay Bekliyor", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.AwaitingApproval)));
            menu.Items.Add(new DXMenuItem("🟣 Onarımda", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.InRepair)));
            menu.Items.Add(new DXMenuItem("🟤 Parça Bekliyor", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.WaitingForPart)));
            menu.Items.Add(new DXMenuItem("🟢 Tamamlandı (Kesin Tutar Gir)", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.Completed)) { BeginGroup = true });
            menu.Items.Add(new DXMenuItem("✅ Teslim Edildi", (s, args) => ApplyDirectStatus(selectedRecord.Id, ServiceStatus.Delivered)));

            var btn = sender as Control;
            menu.ShowPopup(btn, new Point(0, btn.Height));
        }

        private void ApplyDirectStatus(int recordId, ServiceStatus targetStatus)
        {
            using var context = new AppDbContext();
            var recordInDb = context.ServiceRecords.Find(recordId);
            if (recordInDb == null) return;

            ServiceStatus previousStatus = recordInDb.Status;
            string logNote = $"Durum '{GetStatusText(previousStatus)}' aşamasından '{GetStatusText(targetStatus)}' aşamasına geçirildi.";

            if (targetStatus == ServiceStatus.Completed)
            {
                decimal defaultPrice = recordInDb.FinalCost > 0 ? recordInDb.FinalCost : recordInDb.EstimatedCost;
                decimal? enteredFinalCost = ShowFinalCostDialog(recordInDb.DeviceName, defaultPrice);

                if (enteredFinalCost == null)
                    return;

                recordInDb.FinalCost = enteredFinalCost.Value;
                logNote = $"İşlem tamamlandı. Kesin onarım tutarı {enteredFinalCost.Value:C2} olarak onaylandı.";
            }

            recordInDb.Status = targetStatus;

            context.ServiceStatusLogs.Add(new ServiceStatusLog
            {
                ServiceRecordId = recordInDb.Id,
                OldStatus = previousStatus,
                NewStatus = targetStatus,
                Note = logNote,
                CreatedDate = DateTime.Now,
                IsActive = true
            });

            context.SaveChanges();

            gridControlServiceRecords.DataSource = context.ServiceRecords.ToList();
            FormatServiceRecordsGrid();
            UpdateDashboardStats();
        }

        private decimal? ShowFinalCostDialog(string deviceName, decimal defaultAmount)
        {
            using var dialog = new XtraForm
            {
                Text = "Servis Tamamlama & Kesin Tutar",
                ClientSize = new Size(340, 175),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblInfo = new LabelControl
            {
                Text = $"'{deviceName}' işlemi tamamlandı.\nLütfen müşteriden tahsil edilecek kesin tutarı (TL) girin:",
                Location = new Point(16, 16),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Width = 305
            };

            var spinFinal = new SpinEdit
            {
                Location = new Point(16, 68),
                Width = 305,
                Value = defaultAmount
            };
            spinFinal.Properties.DisplayFormat.FormatType = FormatType.Numeric;
            spinFinal.Properties.DisplayFormat.FormatString = "c2";
            spinFinal.Properties.EditFormat.FormatType = FormatType.Numeric;
            spinFinal.Properties.EditFormat.FormatString = "n2";
            spinFinal.Properties.MaxValue = 1000000;

            var btnOk = new SimpleButton
            {
                Text = "Onayla ve Tamamla",
                Location = new Point(16, 118),
                Size = new Size(180, 34),
                DialogResult = DialogResult.OK
            };
            btnOk.LookAndFeel.UseDefaultLookAndFeel = false;
            btnOk.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnOk.Appearance.BackColor = Color.FromArgb(5, 150, 105);
            btnOk.Appearance.ForeColor = Color.White;
            btnOk.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnCancel = new SimpleButton
            {
                Text = "İptal",
                Location = new Point(206, 118),
                Size = new Size(115, 34),
                DialogResult = DialogResult.Cancel
            };

            dialog.Controls.AddRange(new Control[] { lblInfo, spinFinal, btnOk, btnCancel });
            dialog.AcceptButton = btnOk;
            dialog.CancelButton = btnCancel;

            return dialog.ShowDialog(this) == DialogResult.OK ? spinFinal.Value : null;
        }

        private void BtnExportExcel_Click(object sender, EventArgs e)
        {
            using var saveDialog = new SaveFileDialog
            {
                Filter = "Excel Dosyası (*.xlsx)|*.xlsx",
                FileName = $"Servis_Kayitlari_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                gridControlServiceRecords.ExportToXlsx(saveDialog.FileName);
                XtraMessageBox.Show("Servis kayıtları Excel dosyası olarak başarıyla dışa aktarıldı.", "Dışa Aktarma Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void GridView1_CustomColumnDisplayText(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventArgs e)
        {
            if (e.Column.FieldName == "Status" && e.Value is ServiceStatus status)
            {
                e.DisplayText = GetStatusText(status);
            }
        }

        private void GridView1_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            if (e.Column.FieldName == "Status" && e.CellValue is ServiceStatus status)
            {
                e.Appearance.Font = new Font(e.Appearance.Font, FontStyle.Bold);
                switch (status)
                {
                    case ServiceStatus.Pending:
                        e.Appearance.ForeColor = Color.FromArgb(251, 146, 60);
                        break;
                    case ServiceStatus.UnderInspection:
                        e.Appearance.ForeColor = Color.FromArgb(56, 189, 248);
                        break;
                    case ServiceStatus.AwaitingApproval:
                    case ServiceStatus.WaitingForPart:
                        e.Appearance.ForeColor = Color.FromArgb(250, 204, 21);
                        break;
                    case ServiceStatus.InRepair:
                        e.Appearance.ForeColor = Color.FromArgb(192, 132, 252);
                        break;
                    case ServiceStatus.Completed:
                    case ServiceStatus.Delivered:
                        e.Appearance.ForeColor = Color.FromArgb(52, 211, 153);
                        break;
                }
            }
        }

        private void simpleButton1_Click(object sender, EventArgs e)
        {
            using var addForm = new FormServiceRecordAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadServiceRecords();
                UpdateDashboardStats();
            }
        }

        private void BtnDeleteRecord_Click(object sender, EventArgs e)
        {
            var selectedRecord = gridView1.GetFocusedRow() as ServiceRecord;
            if (selectedRecord == null)
            {
                XtraMessageBox.Show("Lütfen silmek istediğiniz bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialogResult = XtraMessageBox.Show($"'{selectedRecord.DeviceName}' kaydını silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                using var context = new AppDbContext();
                var recordInDb = context.ServiceRecords.Find(selectedRecord.Id);
                if (recordInDb != null)
                {
                    context.ServiceRecords.Remove(recordInDb);
                    context.SaveChanges();

                    gridControlServiceRecords.DataSource = context.ServiceRecords.ToList();
                    FormatServiceRecordsGrid();
                    UpdateDashboardStats();

                    XtraMessageBox.Show("Servis kaydı başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void FormatServiceRecordsGrid()
        {
            var view = gridView1;
            view.GroupPanelText = "Gruplamak istediğiniz sütun başlığını buraya sürükleyin (Detay & geçmiş için çift tıklayın)";
            view.OptionsView.ColumnAutoWidth = true;

            if (view.Columns["Id"] != null) view.Columns["Id"].Visible = false;
            if (view.Columns["CustomerId"] != null) view.Columns["CustomerId"].Visible = false;
            if (view.Columns["Customer"] != null) view.Columns["Customer"].Visible = false;
            if (view.Columns["IsActive"] != null) view.Columns["IsActive"].Visible = false;

            if (view.Columns["DeviceName"] != null)
            {
                view.Columns["DeviceName"].Caption = "Cihaz Adı";
                view.Columns["DeviceName"].Width = 130;
                view.Columns["DeviceName"].SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Count, "Toplam: {0} Cihaz");
            }
            if (view.Columns["SerialNumber"] != null)
            {
                view.Columns["SerialNumber"].Caption = "Seri No";
                view.Columns["SerialNumber"].Width = 105;
            }
            if (view.Columns["FaultDescription"] != null)
            {
                view.Columns["FaultDescription"].Caption = "Arıza Açıklaması";
                view.Columns["FaultDescription"].Width = 220;
            }
            if (view.Columns["AiDiagnosisSummary"] != null)
            {
                view.Columns["AiDiagnosisSummary"].Caption = "Yapay Zeka Teşhisi";
                view.Columns["AiDiagnosisSummary"].Width = 270;
            }
            if (view.Columns["EstimatedCost"] != null)
            {
                view.Columns["EstimatedCost"].Caption = "Tahmini Tutar";
                view.Columns["EstimatedCost"].Width = 110;
                view.Columns["EstimatedCost"].DisplayFormat.FormatType = FormatType.Numeric;
                view.Columns["EstimatedCost"].DisplayFormat.FormatString = "c2";
                view.Columns["EstimatedCost"].SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Sum, "Tahmini: {0:c2}");
            }
            if (view.Columns["FinalCost"] != null)
            {
                view.Columns["FinalCost"].Caption = "Kesin Tutar";
                view.Columns["FinalCost"].Width = 110;
                view.Columns["FinalCost"].DisplayFormat.FormatType = FormatType.Numeric;
                view.Columns["FinalCost"].DisplayFormat.FormatString = "c2";
                view.Columns["FinalCost"].SummaryItem.SetSummary(DevExpress.Data.SummaryItemType.Sum, "Kesin: {0:c2}");
            }
            if (view.Columns["Status"] != null)
            {
                view.Columns["Status"].Caption = "Durum";
                view.Columns["Status"].Width = 115;
            }
            if (view.Columns["CreatedDate"] != null)
            {
                view.Columns["CreatedDate"].Caption = "Kayıt Tarihi";
                view.Columns["CreatedDate"].Width = 120;
                view.Columns["CreatedDate"].DisplayFormat.FormatType = FormatType.DateTime;
                view.Columns["CreatedDate"].DisplayFormat.FormatString = "g";
            }
        }

        private void LoadServiceRecords()
        {
            gridControlServiceRecords.DataSource = _serviceRecordService.GetAllRecords();
            FormatServiceRecordsGrid();
        }

        private void InitializeCustomersTab()
        {
            var customerTopPanel = new PanelControl
            {
                Dock = DockStyle.Top,
                Height = 52,
                BorderStyle = BorderStyles.NoBorder
            };

            var btnAddCustomer = new SimpleButton
            {
                Parent = customerTopPanel,
                Text = "+ Yeni Müşteri Ekle",
                Width = 155,
                Height = 32,
                Left = 10,
                Top = 10
            };
            btnAddCustomer.LookAndFeel.UseDefaultLookAndFeel = false;
            btnAddCustomer.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnAddCustomer.Appearance.BackColor = Color.FromArgb(37, 99, 235);
            btnAddCustomer.Appearance.ForeColor = Color.White;
            btnAddCustomer.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAddCustomer.Click += BtnAddCustomer_Click;

            var btnEditCustomer = new SimpleButton
            {
                Parent = customerTopPanel,
                Text = "Müşteriyi Düzenle",
                Width = 135,
                Height = 32,
                Left = 175,
                Top = 10
            };
            btnEditCustomer.LookAndFeel.UseDefaultLookAndFeel = false;
            btnEditCustomer.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnEditCustomer.Appearance.BackColor = Color.FromArgb(79, 70, 229);
            btnEditCustomer.Appearance.ForeColor = Color.White;
            btnEditCustomer.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnEditCustomer.Click += (s, e) => EditSelectedCustomer();

            var btnDeleteCustomer = new SimpleButton
            {
                Parent = customerTopPanel,
                Text = "Müşteriyi Sil",
                Width = 120,
                Height = 32,
                Left = 320,
                Top = 10
            };
            btnDeleteCustomer.LookAndFeel.UseDefaultLookAndFeel = false;
            btnDeleteCustomer.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnDeleteCustomer.Appearance.BackColor = Color.FromArgb(220, 38, 38);
            btnDeleteCustomer.Appearance.ForeColor = Color.White;
            btnDeleteCustomer.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnDeleteCustomer.Click += BtnDeleteCustomer_Click;

            gridControlCustomers = new GridControl { Dock = DockStyle.Fill };
            gridViewCustomers = new GridView(gridControlCustomers);
            gridControlCustomers.MainView = gridViewCustomers;
            gridControlCustomers.ViewCollection.Add(gridViewCustomers);

            gridViewCustomers.OptionsBehavior.Editable = false;
            gridViewCustomers.OptionsSelection.EnableAppearanceFocusedCell = false;
            gridViewCustomers.OptionsView.EnableAppearanceEvenRow = true;
            gridViewCustomers.OptionsHint.ShowCellHints = true;
            gridViewCustomers.RowHeight = 34;
            gridViewCustomers.DoubleClick += (s, e) => EditSelectedCustomer();

            xtraTabPage2.Controls.Add(gridControlCustomers);
            xtraTabPage2.Controls.Add(customerTopPanel);
            customerTopPanel.BringToFront();
            gridControlCustomers.BringToFront();
        }

        public void LoadCustomers()
        {
            gridControlCustomers.DataSource = _customerService.GetAllCustomers();
            FormatCustomersGrid();
        }

        private void FormatCustomersGrid()
        {
            var view = gridViewCustomers;
            view.GroupPanelText = "Gruplamak istediğiniz sütun başlığını buraya sürükleyin (Düzenlemek için çift tıklayın)";

            if (view.Columns["Id"] != null) view.Columns["Id"].Visible = false;
            if (view.Columns["IsActive"] != null) view.Columns["IsActive"].Visible = false;
            if (view.Columns["ServiceRecords"] != null) view.Columns["ServiceRecords"].Visible = false;
            if (view.Columns["FullName"] != null) view.Columns["FullName"].Visible = false;

            if (view.Columns["FirstName"] != null) view.Columns["FirstName"].Caption = "Ad";
            if (view.Columns["LastName"] != null) view.Columns["LastName"].Caption = "Soyad";
            if (view.Columns["PhoneNumber"] != null) view.Columns["PhoneNumber"].Caption = "Telefon";
            if (view.Columns["Email"] != null) view.Columns["Email"].Caption = "E-Posta";
            if (view.Columns["Address"] != null) view.Columns["Address"].Caption = "Adres";
            if (view.Columns["CreatedDate"] != null)
            {
                view.Columns["CreatedDate"].Caption = "Kayıt Tarihi";
                view.Columns["CreatedDate"].DisplayFormat.FormatType = FormatType.DateTime;
                view.Columns["CreatedDate"].DisplayFormat.FormatString = "g";
            }

            view.BestFitColumns();
        }

        private void BtnAddCustomer_Click(object sender, EventArgs e)
        {
            using var addForm = new FormCustomerAdd();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadCustomers();
                UpdateDashboardStats();
            }
        }

        private void EditSelectedCustomer()
        {
            var selectedCustomer = gridViewCustomers.GetFocusedRow() as Customer;
            if (selectedCustomer == null)
            {
                XtraMessageBox.Show("Lütfen düzenlemek istediğiniz bir müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var editForm = new XtraForm
            {
                Text = $"Müşteriyi Düzenle — #{selectedCustomer.Id}",
                ClientSize = new Size(460, 395),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            var lblFirstName = new LabelControl { Text = "Ad:", Location = new Point(20, 20) };
            var txtFirstName = new TextEdit { Text = selectedCustomer.FirstName, Location = new Point(20, 40), Size = new Size(200, 26) };

            var lblLastName = new LabelControl { Text = "Soyad:", Location = new Point(240, 20) };
            var txtLastName = new TextEdit { Text = selectedCustomer.LastName, Location = new Point(240, 40), Size = new Size(200, 26) };

            var lblPhone = new LabelControl { Text = "Telefon:", Location = new Point(20, 78) };
            var txtPhone = new TextEdit { Text = selectedCustomer.PhoneNumber, Location = new Point(20, 98), Size = new Size(420, 26) };

            var lblEmail = new LabelControl { Text = "E-Posta:", Location = new Point(20, 136) };
            var txtEmail = new TextEdit { Text = selectedCustomer.Email, Location = new Point(20, 156), Size = new Size(420, 26) };

            var lblAddress = new LabelControl { Text = "Adres:", Location = new Point(20, 194) };
            var memoAddress = new MemoEdit { Text = selectedCustomer.Address, Location = new Point(20, 214), Size = new Size(420, 90) };

            var btnSave = new SimpleButton
            {
                Text = "Değişiklikleri Kaydet",
                Location = new Point(180, 330),
                Size = new Size(150, 36)
            };
            btnSave.LookAndFeel.UseDefaultLookAndFeel = false;
            btnSave.LookAndFeel.Style = LookAndFeelStyle.Flat;
            btnSave.Appearance.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Appearance.ForeColor = Color.White;
            btnSave.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            var btnCancel = new SimpleButton
            {
                Text = "İptal",
                Location = new Point(340, 330),
                Size = new Size(100, 36),
                DialogResult = DialogResult.Cancel
            };

            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    XtraMessageBox.Show("Ad ve soyad alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var context = new AppDbContext();
                var entity = context.Customers.Find(selectedCustomer.Id);
                if (entity != null)
                {
                    entity.FirstName = txtFirstName.Text.Trim();
                    entity.LastName = txtLastName.Text.Trim();
                    entity.PhoneNumber = txtPhone.Text.Trim();
                    entity.Email = txtEmail.Text.Trim();
                    entity.Address = memoAddress.Text.Trim();
                    context.SaveChanges();
                }

                editForm.DialogResult = DialogResult.OK;
                editForm.Close();
            };

            editForm.Controls.AddRange(new Control[]
            {
                lblFirstName, txtFirstName, lblLastName, txtLastName,
                lblPhone, txtPhone, lblEmail, txtEmail,
                lblAddress, memoAddress, btnSave, btnCancel
            });

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                LoadCustomers();
                UpdateDashboardStats();
                XtraMessageBox.Show("Müşteri bilgileri başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDeleteCustomer_Click(object sender, EventArgs e)
        {
            var selectedCustomer = gridViewCustomers.GetFocusedRow() as Customer;
            if (selectedCustomer == null)
            {
                XtraMessageBox.Show("Lütfen silmek istediğiniz bir müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var context = new AppDbContext();

            bool hasServiceRecords = context.ServiceRecords.Any(sr => sr.CustomerId == selectedCustomer.Id && sr.IsActive);
            if (hasServiceRecords)
            {
                XtraMessageBox.Show($"'{selectedCustomer.FirstName} {selectedCustomer.LastName}' adlı müşteriye ait aktif servis kayıtları bulunmaktadır.\nÖnce bu kayıtları silmeli ya da tamamlamalısınız!", "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dialogResult = XtraMessageBox.Show($"'{selectedCustomer.FirstName} {selectedCustomer.LastName}' adlı müşteriyi silmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                var customerInDb = context.Customers.Find(selectedCustomer.Id);
                if (customerInDb != null)
                {
                    customerInDb.IsActive = false;
                    context.SaveChanges();

                    LoadCustomers();
                    UpdateDashboardStats();
                    XtraMessageBox.Show("Müşteri başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void SeedInitialData()
        {
            using var context = new AppDbContext();

            if (!context.Customers.Any())
            {
                var customer = new Customer
                {
                    FirstName = "Ahmet",
                    LastName = "Yılmaz",
                    PhoneNumber = "05551234567",
                    Email = "ahmet@ornek.com",
                    Address = "Elazığ Merkez",
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                context.Customers.Add(customer);
                context.SaveChanges();

                var record = new ServiceRecord
                {
                    CustomerId = customer.Id,
                    DeviceName = "Asus ROG Strix G16",
                    SerialNumber = "SN-987654",
                    FaultDescription = "Cihaz aşırı ısınıyor ve oyundayken aniden kapanıyor.",
                    AiDiagnosisSummary = "Termal macun kurumuş ve soğutma blokları tozlanmış; bakım ve macun değişimi önerilir.",
                    EstimatedCost = 1250,
                    Status = ServiceStatus.UnderInspection,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                context.ServiceRecords.Add(record);
                context.SaveChanges();
            }
        }

        private void simpleButton1_Click_1(object sender, EventArgs e)
        {
        }
    }
}