using System.Diagnostics;
using BeautySalonWinFormsApp.Data;
using FastReport;
using FastReport.Export.PdfSimple;
using Microsoft.EntityFrameworkCore;

namespace BeautySalonWinFormsApp
{
    public partial class FormReport : Form
    {
        private readonly BeautySalonContext _context;

        public FormReport(BeautySalonContext context)
        {
            InitializeComponent();
            _context = context;
            LoadMasters();
        }

        private void LoadMasters()
        {
            var masters = _context.Masters.ToList();
            comboBoxMaster.DataSource = masters;
            comboBoxMaster.DisplayMember = "Surname";
            comboBoxMaster.ValueMember = "id";
        }

        private void buttonCreateReport_Click(object sender, EventArgs e)
        {
            if (comboBoxMaster.SelectedItem == null)
            {
                MessageBox.Show("Выберите мастера из списка!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedMaster = (Master)comboBoxMaster.SelectedItem;

            var appointments = _context.Appointments
                .Include(a => a.Client)
                .Include(a => a.Service)
                .Where(a => a.MasterId == selectedMaster.id)
                .Select(a => new
                {
                    Id = a.id,
                    ClientSurname = a.Client != null ? a.Client.Surname : "",
                    ServiceTitle = a.Service != null ? a.Service.Title : "",
                    Date = a.Date,
                    Time = $"{a.StartTime} - {a.EndTime}",
                    Price = a.BookedPrice,
                    Status = a.Status
                })
                .ToList();

            string masterFullName = $"{selectedMaster.Surname} {selectedMaster.FirstName} {selectedMaster.Patronymic}";
            string reportFileName = $"Отчет_мастера_{selectedMaster.Surname}.pdf";

            using (Report report = new Report())
            {
                report.Load("appointments.frx");
                report.SetParameterValue("MasterName", masterFullName);
                report.RegisterData(appointments, "Appointments");

                if (report.Prepare())
                {
                    PDFSimpleExport pdfExport = new PDFSimpleExport();
                    report.Export(pdfExport, reportFileName);
                }
            }

            OpenGeneratedPdf(reportFileName);
        }

        public static void GeneratePriceList(BeautySalonContext context)
        {
            var services = context.Services
                .Select(s => new
                {
                    Id = s.id,
                    Title = s.Title,
                    Description = s.Description,
                    Duration = s.Duration,
                    Price = s.Price
                })
                .ToList();

            string reportFileName = "Прайс_лист_услуг.pdf";

            using (Report report = new Report())
            {
                report.Load("services.frx");
                report.RegisterData(services, "Services");

                if (report.Prepare())
                {
                    PDFSimpleExport pdfExport = new PDFSimpleExport();
                    report.Export(pdfExport, reportFileName);
                }
            }

            OpenGeneratedPdf(reportFileName);
        }

        public static void GenerateRevenueReport(BeautySalonContext context)
        {
            var completedAppointments = context.Appointments
                .Include(a => a.Client)
                .Include(a => a.Master)
                .Include(a => a.Service)
                .Where(a => a.Status == "Выполнено")
                .Select(a => new
                {
                    Id = a.id,
                    Date = a.Date,
                    ClientSurname = a.Client != null ? a.Client.Surname : "",
                    MasterSurname = a.Master != null ? a.Master.Surname : "",
                    ServiceTitle = a.Service != null ? a.Service.Title : "",
                    BookedPrice = a.BookedPrice
                })
                .ToList();

            int totalRevenue = completedAppointments.Sum(a => a.BookedPrice);
            string reportFileName = "Ведомость_выручки.pdf";

            using (Report report = new Report())
            {
                report.Load("revenue.frx");
                report.SetParameterValue("TotalRevenue", totalRevenue);
                report.RegisterData(completedAppointments, "CompletedAppointments");

                if (report.Prepare())
                {
                    PDFSimpleExport pdfExport = new PDFSimpleExport();
                    report.Export(pdfExport, reportFileName);
                }
            }

            OpenGeneratedPdf(reportFileName);
        }

        private static void OpenGeneratedPdf(string reportFileName)
        {
            MessageBox.Show($"Отчёт успешно сформирован и сохранён в файл:\n{reportFileName}", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Process.Start(new ProcessStartInfo
            {
                FileName = Path.GetFullPath(reportFileName),
                UseShellExecute = true
            });
        }
    }
}
