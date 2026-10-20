using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.DataVisualization.Charting;
using Word = Microsoft.Office.Interop.Word;
using Excel = Microsoft.Office.Interop.Excel;
using System.IO;
using System.Drawing;

namespace UP01_523_Zasetsky_Delivery.Pages
{
    public partial class DiagramPage : Page
    {
        public class StatItem
        {
            public string Name { get; set; }
            public decimal Value { get; set; }
        }

        private List<StatItem> _currentData = new List<StatItem>();

        public DiagramPage()
        {
            InitializeComponent();

            CmbDiagramType.ItemsSource = Enum.GetValues(typeof(SeriesChartType));
            CmbDiagramType.SelectedItem = SeriesChartType.Column; 

            CmbDataMode.SelectedIndex = 0; 
        }

        private void CmbDataMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CmbDiagramType.SelectedItem is SeriesChartType chartType)
            {
                BuildChart(chartType);
            }
        }

        private void UpdateChart(object sender, SelectionChangedEventArgs e)
        {
            if (CmbDiagramType.SelectedItem is SeriesChartType chartType)
            {
                BuildChart(chartType);
            }
        }

        private void BuildChart(SeriesChartType chartType)
        {
            if (CmbDataMode.SelectedIndex == -1) return;

            StatChart.Series.Clear();
            StatChart.ChartAreas.Clear();
            StatChart.Titles.Clear();

            ChartArea area = new ChartArea("Main");
            area.AxisX.LabelStyle.Angle = -45; 
            area.AxisX.Interval = 1;
            StatChart.ChartAreas.Add(area);

            Series series = new Series("Данные")
            {
                ChartType = chartType,
                IsValueShownAsLabel = true,
                LabelFormat = "N0" 
            };
            StatChart.Series.Add(series);

            _currentData.Clear();

            if (CmbDataMode.SelectedIndex == 0) 
            {
                StatChart.Titles.Add("Топ-5 самых заказываемых блюд");

                var data = Core.context.order_item
                    .GroupBy(oi => oi.dish.name)
                    .Select(g => new StatItem
                    {
                        Name = g.Key,
                        Value = g.Sum(oi => oi.quantity)
                    })
                    .OrderByDescending(x => x.Value)
                    .Take(5) 
                    .ToList();

                _currentData = data;

                foreach (var item in data)
                {
                    series.Points.AddXY(item.Name, item.Value);
                }
            }
            else if (CmbDataMode.SelectedIndex == 1) 
            {
                StatChart.Titles.Add("Общая сумма заказов по клиентам");

                var data = Core.context.orders
                    .GroupBy(o => o.client.company_name)
                    .Select(g => new StatItem
                    {
                        Name = g.Key,
                        Value = g.Sum(o => o.total)
                    })
                    .OrderByDescending(x => x.Value)
                    .ToList();

                _currentData = data;

                foreach (var item in data)
                {
                    series.Points.AddXY(item.Name, item.Value);
                }
            }
        }

        private void BtnExportWord_Click(object sender, RoutedEventArgs e)
        {
            if (_currentData.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var application = new Word.Application();
            Word.Document document = application.Documents.Add();

            Word.Paragraph titleParagraph = document.Paragraphs.Add();
            Word.Range titleRange = titleParagraph.Range;
            titleRange.Text = StatChart.Titles.Count > 0 ? StatChart.Titles[0].Text : "Отчет";
            titleParagraph.set_Style("Заголовок");
            titleRange.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
            titleRange.InsertParagraphAfter();
            document.Paragraphs.Add();

            Word.Paragraph tableParagraph = document.Paragraphs.Add();
            Word.Range tableRange = tableParagraph.Range;
            Word.Table table = document.Tables.Add(tableRange, _currentData.Count + 1, 2);

            table.Borders.InsideLineStyle = table.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
            table.Rows[1].Range.Font.Name = "Times New Roman";
            table.Rows[1].Range.Font.Size = 14;
            table.Rows[1].Range.Bold = 1;

            table.Cell(1, 1).Range.Text = "Наименование";
            table.Cell(1, 2).Range.Text = "Значение";

            for (int i = 0; i < _currentData.Count; i++)
            {
                table.Cell(i + 2, 1).Range.Text = _currentData[i].Name;
                table.Cell(i + 2, 2).Range.Text = _currentData[i].Value.ToString("N2");
            }

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "StatisticReport.docx");
            document.SaveAs2(path);
            application.Visible = true;
            MessageBox.Show($"Отчет Word сохранен на рабочем столе:\n{path}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnExportExcel_Click(object sender, RoutedEventArgs e)
        {
            if (_currentData.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var application = new Excel.Application();
            Excel.Workbook workbook = application.Workbooks.Add();
            Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];

            worksheet.Cells[1, 1] = "Наименование";
            worksheet.Cells[1, 2] = "Значение";

            for (int i = 0; i < _currentData.Count; i++)
            {
                worksheet.Cells[i + 2, 1] = _currentData[i].Name;
                worksheet.Cells[i + 2, 2] = _currentData[i].Value;
            }

            worksheet.Columns.AutoFit();
            Excel.Range headerRange = worksheet.Range["A1", "B1"];
            headerRange.Font.Bold = true;
            headerRange.Interior.Color = System.Drawing.ColorTranslator.ToOle(System.Drawing.Color.LightGray);

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "StatisticReport.xlsx");
            workbook.SaveAs(path);
            application.Visible = true;
            MessageBox.Show($"Отчет Excel сохранен на рабочем столе:\n{path}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}