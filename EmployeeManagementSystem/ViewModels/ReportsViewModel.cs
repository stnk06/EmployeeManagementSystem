using EmployeeManagementSystem.DataAccess.Statistics;
using EmployeeManagementSystem.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Input;
using iTextSharp.text;
using iTextSharp.text.pdf;
using LiveCharts;
using LiveCharts.Wpf;
using Microsoft.Win32;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Threading;

namespace EmployeeManagementSystem.ViewModels
{
    public class ReportsViewModel : BaseViewModel
    {
        private readonly StatisticsRepository _statisticsRepository;
        private UserControl _chartControl;

        public UserControl ChartControl
        {
            get => _chartControl;
            private set => SetProperty(ref _chartControl, value);
        }

        private string _currentReportTitle;
        public string CurrentReportTitle
        {
            get => _currentReportTitle;
            private set => SetProperty(ref _currentReportTitle, value);
        }

        private DataTable _currentReportData;
        public List<string> AvailableReports { get; }

        private string _selectedReport;
        public string SelectedReport
        {
            get => _selectedReport;
            set
            {
                if (SetProperty(ref _selectedReport, value))
                {
                    _ = GenerateReportAsync();
                }
            }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public ICommand ExportToPdfCommand { get; }

        public ReportsViewModel()
        {
            _statisticsRepository = new StatisticsRepository();
            AvailableReports = new List<string>
            {
                "Детальная ведомость сотрудников",
                "Распределение сотрудников по отделам",
                "Динамика найма по годам",
                "Распределение сотрудников по возрасту",
                "Средняя зарплата по отделам"
            };
            ExportToPdfCommand = new RelayCommand(ExportToPdf, CanExport);
            SelectedReport = AvailableReports.FirstOrDefault();
        }

        private async Task GenerateReportAsync()
        {
            ErrorMessage = string.Empty;
            ChartControl = null;
            _currentReportData = null;
            IsLoading = true;

            if (string.IsNullOrEmpty(SelectedReport))
            {
                IsLoading = false;
                return;
            }

            try
            {
                CurrentReportTitle = SelectedReport;
                DataTable data = null;

                data = await Task.Run(async () =>
                {
                    switch (SelectedReport)
                    {
                        case "Детальная ведомость сотрудников":
                            return await _statisticsRepository.GetDetailedEmployeeReportAsync();
                        case "Распределение сотрудников по отделам":
                            return await _statisticsRepository.GetEmployeeCountByDepartmentAsync();
                        case "Динамика найма по годам":
                            return await _statisticsRepository.GetHiresByYearAsync();
                        case "Распределение сотрудников по возрасту":
                            return await _statisticsRepository.GetEmployeeCountByAgeGroupAsync();
                        case "Средняя зарплата по отделам":
                            return await _statisticsRepository.GetAverageSalaryByDepartmentAsync();
                        default:
                            return null;
                    }
                });

                _currentReportData = data;

                if (data != null && data.Rows.Count > 0)
                {
                    switch (SelectedReport)
                    {
                        case "Детальная ведомость сотрудников":
                            ChartControl = CreateDetailReportPlaceholder(data);
                            break;
                        case "Распределение сотрудников по отделам":
                            ChartControl = CreatePieChart(data, "DepartmentName", "EmployeeCount");
                            break;
                        case "Динамика найма по годам":
                            ChartControl = CreateColumnChart(data, "HireYear", "EmployeeCount", "Год", "Количество нанятых");
                            break;
                        case "Распределение сотрудников по возрасту":
                            ChartControl = CreateColumnChart(data, "AgeGroup", "EmployeeCount", "Возрастная группа", "Количество сотрудников");
                            break;
                        case "Средняя зарплата по отделам":
                            ChartControl = CreateBarChart(data, "DepartmentName", "AverageSalary", "Средняя зарплата", "Отдел");
                            break;
                    }
                }
                else
                {
                    ErrorMessage = "Нет данных для отображения по выбранному отчету.";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка генерации отчета: {ex.Message}";
                _currentReportData = null;
                ChartControl = null;
            }
            finally
            {
                IsLoading = false;
                ((RelayCommand)ExportToPdfCommand).RaiseCanExecuteChanged();
            }
        }

        private UserControl CreateDetailReportPlaceholder(DataTable data)
        {
            var panel = new StackPanel { VerticalAlignment = System.Windows.VerticalAlignment.Center };

            var text = new TextBlock
            {
                Text = $"Загружено {data.Rows.Count} записей.\nДля просмотра с группировкой и суммами нажмите 'Экспорт в PDF'.",
                FontSize = 16,
                TextAlignment = System.Windows.TextAlignment.Center,
                Foreground = Brushes.Gray
            };
            panel.Children.Add(text);

            return new UserControl { Content = panel };
        }

        private UserControl CreatePieChart(DataTable data, string labelColumn, string valueColumn)
        {
            var series = new SeriesCollection();
            foreach (DataRow row in data.Rows)
            {
                series.Add(new PieSeries
                {
                    Title = row[labelColumn].ToString(),
                    Values = new ChartValues<double> { Convert.ToDouble(row[valueColumn]) },
                    DataLabels = true,
                    LabelPoint = chartPoint => $"{chartPoint.Y} ({chartPoint.Participation:P})"
                });
            }
            return new PieChart { Series = series, LegendLocation = LegendLocation.Right };
        }

        private UserControl CreateColumnChart(DataTable data, string labelColumn, string valueColumn, string xAxisTitle, string yAxisTitle)
        {
            var values = new ChartValues<double>();
            var labels = new List<string>();
            foreach (DataRow row in data.Rows)
            {
                values.Add(Convert.ToDouble(row[valueColumn]));
                labels.Add(row[labelColumn].ToString());
            }
            return new CartesianChart
            {
                Series = new SeriesCollection
                {
                    new ColumnSeries { Title = yAxisTitle, Values = values, DataLabels = true }
                },
                AxisX = new AxesCollection { new Axis { Title = xAxisTitle, Labels = labels.ToArray() } },
                AxisY = new AxesCollection { new Axis { Title = yAxisTitle, LabelFormatter = value => value.ToString("N0") } },
                LegendLocation = LegendLocation.None
            };
        }

        private UserControl CreateBarChart(DataTable data, string labelColumn, string valueColumn, string xAxisTitle, string yAxisTitle)
        {
            var values = new ChartValues<decimal>();
            var labels = new List<string>();
            foreach (DataRow row in data.Rows)
            {
                values.Add(Convert.ToDecimal(row[valueColumn]));
                labels.Add(row[labelColumn].ToString());
            }
            return new CartesianChart
            {
                Series = new SeriesCollection
                {
                    new RowSeries { Title = xAxisTitle, Values = values, DataLabels = true, LabelPoint = p => p.X.ToString("C0") }
                },
                AxisY = new AxesCollection { new Axis { Title = yAxisTitle, Labels = labels.ToArray() } },
                AxisX = new AxesCollection { new Axis { Title = xAxisTitle, LabelFormatter = value => ((decimal)value).ToString("C0") } },
                LegendLocation = LegendLocation.None
            };
        }

        private bool CanExport(object parameter)
        {
            return _currentReportData != null && _currentReportData.Rows.Count > 0 && !IsLoading;
        }

        private void ExportToPdf(object parameter)
        {
            ErrorMessage = string.Empty;
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF document (*.pdf)|*.pdf",
                FileName = $"{CurrentReportTitle}_{DateTime.Now:yyyyMMdd_HHmm}.pdf"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    var pageSize = SelectedReport == "Детальная ведомость сотрудников" ? PageSize.A4 : PageSize.A4.Rotate();
                    Document doc = new Document(pageSize, 30, 30, 40, 40);

                    PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(saveFileDialog.FileName, FileMode.Create));
                    doc.Open();

                    string fontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "ARIAL.TTF");
                    BaseFont baseFont;
                    try
                    {
                        baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                    }
                    catch
                    {
                        baseFont = BaseFont.CreateFont(BaseFont.HELVETICA, "CP1251", BaseFont.NOT_EMBEDDED);
                    }

                    var titleFont = new Font(baseFont, 16, Font.BOLD);
                    var groupHeaderFont = new Font(baseFont, 12, Font.BOLD, BaseColor.DARK_GRAY);
                    var headerFont = new Font(baseFont, 10, Font.BOLD, BaseColor.WHITE);
                    var cellFont = new Font(baseFont, 10, Font.NORMAL);
                    var footerFont = new Font(baseFont, 10, Font.BOLD);

                    doc.Add(new Paragraph(CurrentReportTitle, titleFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 15 });
                    doc.Add(new Paragraph($"Дата формирования: {DateTime.Now:dd.MM.yyyy HH:mm}", cellFont) { Alignment = Element.ALIGN_CENTER, SpacingAfter = 20 });

                    // Вставка графика: "Фотографируем" текущий график с экрана
                    if (SelectedReport != "Детальная ведомость сотрудников" && ChartControl != null)
                    {
                        byte[] chartImage = CaptureChartImage(ChartControl);
                        if (chartImage != null)
                        {
                            var image = iTextSharp.text.Image.GetInstance(chartImage);
                            // Масштабируем под ширину страницы с учетом отступов
                            float pageWidth = doc.PageSize.Width - doc.LeftMargin - doc.RightMargin;
                            // Ограничиваем высоту, чтобы график не занимал всю страницу, если он длинный
                            float maxHeight = doc.PageSize.Height - 100;

                            image.ScaleToFit(pageWidth, maxHeight);
                            image.Alignment = Element.ALIGN_CENTER;
                            image.SpacingAfter = 20;
                            doc.Add(image);
                        }
                    }

                    // Табличная часть
                    if (SelectedReport == "Детальная ведомость сотрудников")
                    {
                        ExportGroupedReport(doc, _currentReportData, groupHeaderFont, headerFont, cellFont, footerFont);
                    }
                    else
                    {
                        ExportSimpleTableReport(doc, _currentReportData, headerFont, cellFont);
                    }

                    doc.Close();
                    writer.Close();
                    ErrorMessage = $"Отчет успешно сохранен в {saveFileDialog.FileName}.";
                }
                catch (Exception ex)
                {
                    ErrorMessage = $"Ошибка экспорта: {ex.Message}";
                }
            }
        }

        private byte[] CaptureChartImage(UserControl chartControl)
        {
            byte[] imageBytes = null;
            if (System.Windows.Application.Current != null)
            {
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    try
                    {
                        double width = chartControl.ActualWidth;
                        double height = chartControl.ActualHeight;

                        // Проверяем, отрисован ли контрол
                        if (width <= 0 || height <= 0)
                        {
                            // Если размеры не определены, пытаемся измерить принудительно
                            chartControl.Measure(new System.Windows.Size(double.PositiveInfinity, double.PositiveInfinity));
                            width = chartControl.DesiredSize.Width;
                            height = chartControl.DesiredSize.Height;
                            chartControl.Arrange(new System.Windows.Rect(0, 0, width, height));
                        }

                        if (width > 0 && height > 0)
                        {
                            RenderTargetBitmap bmp = new RenderTargetBitmap((int)width, (int)height, 96, 96, PixelFormats.Pbgra32);
                            bmp.Render(chartControl);

                            PngBitmapEncoder encoder = new PngBitmapEncoder();
                            encoder.Frames.Add(BitmapFrame.Create(bmp));

                            using (MemoryStream stream = new MemoryStream())
                            {
                                encoder.Save(stream);
                                imageBytes = stream.ToArray();
                            }
                        }
                    }
                    catch (Exception)
                    {
                        // Игнорируем ошибки захвата изображения, чтобы не прерывать экспорт таблицы
                    }
                });
            }
            return imageBytes;
        }

        private void ExportGroupedReport(Document doc, DataTable data, Font groupFont, Font headerFont, Font cellFont, Font footerFont)
        {
            string currentGroup = "";
            PdfPTable table = null;

            int groupCount = 0;
            decimal groupSalarySum = 0;
            int totalCount = 0;
            decimal totalSalarySum = 0;

            int colCount = 4;
            float[] widths = new float[] { 3f, 3f, 2f, 2f };

            foreach (DataRow row in data.Rows)
            {
                string groupValue = row["DepartmentName"].ToString();

                if (groupValue != currentGroup)
                {
                    if (table != null)
                    {
                        AddGroupFooter(table, groupCount, groupSalarySum, footerFont);
                        doc.Add(table);
                        doc.Add(new Paragraph(" ", cellFont));
                    }

                    currentGroup = groupValue;
                    groupCount = 0;
                    groupSalarySum = 0;

                    var groupPara = new Paragraph($"Отдел: {currentGroup}", groupFont);
                    groupPara.SpacingBefore = 10f;
                    groupPara.SpacingAfter = 5f;
                    doc.Add(groupPara);

                    table = new PdfPTable(colCount) { WidthPercentage = 100 };
                    table.SetWidths(widths);

                    AddCellHeader(table, "ФИО сотрудника", headerFont);
                    AddCellHeader(table, "Должность", headerFont);
                    AddCellHeader(table, "Дата найма", headerFont);
                    AddCellHeader(table, "Оклад (руб.)", headerFont);
                }

                string name = row["FullName"].ToString();
                string pos = row["PositionTitle"].ToString();
                DateTime hire = Convert.ToDateTime(row["HireDate"]);
                decimal salary = Convert.ToDecimal(row["Salary"]);

                table.AddCell(new PdfPCell(new Phrase(name, cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(pos, cellFont)) { Padding = 5 });
                table.AddCell(new PdfPCell(new Phrase(hire.ToString("dd.MM.yyyy"), cellFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_CENTER });
                table.AddCell(new PdfPCell(new Phrase(salary.ToString("N2"), cellFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });

                groupCount++;
                groupSalarySum += salary;
                totalCount++;
                totalSalarySum += salary;
            }

            if (table != null)
            {
                AddGroupFooter(table, groupCount, groupSalarySum, footerFont);
                doc.Add(table);
            }

            doc.Add(new Paragraph(" ", cellFont));
            var grandTotalTable = new PdfPTable(2) { WidthPercentage = 40, HorizontalAlignment = Element.ALIGN_RIGHT };
            grandTotalTable.AddCell(new PdfPCell(new Phrase("Всего сотрудников:", footerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY, Padding = 5 });
            grandTotalTable.AddCell(new PdfPCell(new Phrase(totalCount.ToString(), footerFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
            grandTotalTable.AddCell(new PdfPCell(new Phrase("Общий фонд оплаты:", footerFont)) { BackgroundColor = BaseColor.LIGHT_GRAY, Padding = 5 });
            grandTotalTable.AddCell(new PdfPCell(new Phrase(totalSalarySum.ToString("C2"), footerFont)) { Padding = 5, HorizontalAlignment = Element.ALIGN_RIGHT });
            doc.Add(grandTotalTable);
        }

        private void AddCellHeader(PdfPTable table, string text, Font font)
        {
            var cell = new PdfPCell(new Phrase(text, font));
            cell.BackgroundColor = new BaseColor(76, 175, 80);
            cell.HorizontalAlignment = Element.ALIGN_CENTER;
            cell.Padding = 6;
            table.AddCell(cell);
        }

        private void AddGroupFooter(PdfPTable table, int count, decimal sum, Font font)
        {
            var whiteSmoke = new BaseColor(245, 245, 245);

            var cellTotalLabel = new PdfPCell(new Phrase("Итого по отделу:", font));
            cellTotalLabel.Colspan = 2;
            cellTotalLabel.HorizontalAlignment = Element.ALIGN_RIGHT;
            cellTotalLabel.Padding = 5;
            cellTotalLabel.BackgroundColor = whiteSmoke;
            table.AddCell(cellTotalLabel);

            var cellCount = new PdfPCell(new Phrase($"{count} чел.", font));
            cellCount.HorizontalAlignment = Element.ALIGN_CENTER;
            cellCount.Padding = 5;
            cellCount.BackgroundColor = whiteSmoke;
            table.AddCell(cellCount);

            var cellSum = new PdfPCell(new Phrase(sum.ToString("N2"), font));
            cellSum.HorizontalAlignment = Element.ALIGN_RIGHT;
            cellSum.Padding = 5;
            cellSum.BackgroundColor = whiteSmoke;
            table.AddCell(cellSum);
        }

        private void ExportSimpleTableReport(Document doc, DataTable data, Font headerFont, Font cellFont)
        {
            var table = new PdfPTable(data.Columns.Count) { WidthPercentage = 100, SpacingBefore = 10f };

            foreach (DataColumn column in data.Columns)
            {
                string displayColumnName = GetRussianColumnName(column.ColumnName);
                var cell = new PdfPCell(new Phrase(displayColumnName, headerFont));
                cell.BackgroundColor = new BaseColor(76, 175, 80);
                cell.HorizontalAlignment = Element.ALIGN_CENTER;
                cell.Padding = 6;
                table.AddCell(cell);
            }

            foreach (DataRow row in data.Rows)
            {
                foreach (object item in row.ItemArray)
                {
                    string text = item is decimal d ? d.ToString("N2") : item.ToString();
                    var cell = new PdfPCell(new Phrase(text, cellFont));
                    cell.Padding = 5;
                    if (item is int || item is decimal || item is double)
                        cell.HorizontalAlignment = Element.ALIGN_RIGHT;

                    table.AddCell(cell);
                }
            }
            doc.Add(table);
        }

        private string GetRussianColumnName(string englishName)
        {
            switch (englishName)
            {
                case "DepartmentName": return "Название отдела";
                case "EmployeeCount": return "Количество сотрудников";
                case "HireYear": return "Год найма";
                case "AgeGroup": return "Возрастная группа";
                case "AverageSalary": return "Средняя зарплата";
                case "Department": return "Отдел";
                default: return englishName;
            }
        }
    }
}