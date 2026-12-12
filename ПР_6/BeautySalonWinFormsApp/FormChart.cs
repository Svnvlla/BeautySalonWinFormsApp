using BeautySalonWinFormsApp.Data;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Reflection.Emit;

namespace BeautySalonWinFormsApp
{
    public partial class FormChart : Form
    {
        private readonly BeautySalonContext _context;

        public FormChart(BeautySalonContext context)
        {
            InitializeComponent();

            cartesianChart1.Location = new Point(20, 20);
            cartesianChart1.Size = new Size(340, 340);

            pieChart1.Location = new Point(400, 40);
            pieChart1.Size = new Size(380, 340);

            labelAppointmentsByMaster.Location = new Point(95, 380);
            labelClientsByGender.Location = new Point(475, 380);

            _context = context;
            LoadCharts();
        }



        private void LoadCharts()
        {
            LoadAppointmentsByMasterChart();
            LoadClientsByGenderChart();
        }

        private void LoadAppointmentsByMasterChart()
        {
            var masters = _context.Masters.ToList();

            var appointmentCounts = _context.Appointments
                .GroupBy(a => a.MasterId)
                .ToDictionary(g => g.Key, g => g.Count());

            var masterNames = new List<string>();
            var values = new List<int>();

            foreach (var master in masters)
            {
                masterNames.Add(master.Surname);
                int count = appointmentCounts.ContainsKey(master.id)
                    ? appointmentCounts[master.id]
                    : 0;
                values.Add(count);
            }

            ISeries[] masterSeries =
            {
                new ColumnSeries<int>
                {
                    Name = "Количество записей",
                    Values = values
                }
            };

            Axis[] masterXAxis =
            {
                new Axis
                {
                    Labels = masterNames.ToArray(),
                    LabelsRotation = 30,
                    TextSize = 12,
                    LabelsPaint = new SolidColorPaint(SKColors.Black)
                }
            };

            Axis[] masterYAxis =
            {
                new Axis
                {
                    Name = "Количество записей",
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    MinLimit = 0,
                    MinStep = 1
                }
            };

            cartesianChart1.Series = masterSeries;
            cartesianChart1.XAxes = masterXAxis;
            cartesianChart1.YAxes = masterYAxis;
        }

        private void LoadClientsByGenderChart()
        {
            var genderCounts = _context.Clients
                .GroupBy(c => c.Gender)
                .Select(g => new
                {
                    Gender = g.Key,
                    Count = g.Count()
                })
                .ToList();

            var pieSeries = new List<ISeries>();

            foreach (var item in genderCounts)
            {
                pieSeries.Add(new PieSeries<int>
                {
                    Name = item.Gender,
                    Values = new[] { item.Count },
                    DataLabelsSize = 14,
                    DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                    DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                    DataLabelsFormatter = point => $"{item.Gender}: {point.Coordinate.PrimaryValue}"
                });
            }

            pieChart1.Series = pieSeries.ToArray();
            pieChart1.LegendPosition = LiveChartsCore.Measure.LegendPosition.Right;
            pieChart1.LegendTextPaint = new SolidColorPaint(SKColors.Black);
        }
    }
}
