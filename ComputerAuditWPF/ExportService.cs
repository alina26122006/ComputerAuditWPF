using ComputerAuditWPF.Models;
using Microsoft.Win32;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows;

namespace ComputerAuditWPF.Services
{
    public class ExportService
    {
        static ExportService()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        /// <summary>
        /// Экспорт данных компьютеров в Excel
        /// </summary>
        public bool ExportComputersToExcel(List<PC> computers, string title = "Компьютеры")
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    DefaultExt = "xlsx",
                    FileName = $"{title}_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (var package = new ExcelPackage())
                    {
                        var worksheet = package.Workbook.Worksheets.Add(title);

                        // Заголовок
                        worksheet.Cells[1, 1, 1, 15].Merge = true;
                        worksheet.Cells[1, 1].Value = $"{title} - отчет от {DateTime.Now:dd.MM.yyyy HH:mm:ss}";
                        worksheet.Cells[1, 1].Style.Font.Size = 14;
                        worksheet.Cells[1, 1].Style.Font.Bold = true;
                        worksheet.Cells[1, 1].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;

                        // Заголовки колонок
                        string[] headers = { "ID", "Инв. номер", "Имя ПК", "Производитель", "Модель",
                                           "Процессор", "RAM (GB)", "HDD (GB)", "OS", "IP адрес",
                                           "MAC адрес", "Статус", "Пользователь", "Офис", "Последнее обновление" };

                        for (int i = 0; i < headers.Length; i++)
                        {
                            worksheet.Cells[2, i + 1].Value = headers[i];
                            worksheet.Cells[2, i + 1].Style.Font.Bold = true;
                            worksheet.Cells[2, i + 1].Style.Fill.PatternType = ExcelFillStyle.Solid;
                            worksheet.Cells[2, i + 1].Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                            worksheet.Cells[2, i + 1].Style.Border.BorderAround(ExcelBorderStyle.Thin);
                        }

                        // Данные
                        int row = 3;
                        foreach (var pc in computers)
                        {
                            worksheet.Cells[row, 1].Value = pc.IdPc;
                            worksheet.Cells[row, 2].Value = pc.InventoryNumber;
                            worksheet.Cells[row, 3].Value = pc.ComputerName;
                            worksheet.Cells[row, 4].Value = pc.Manufacturer;
                            worksheet.Cells[row, 5].Value = pc.Model;
                            worksheet.Cells[row, 6].Value = pc.Processor;
                            worksheet.Cells[row, 7].Value = pc.RamGb;
                            worksheet.Cells[row, 8].Value = pc.StorageGb;
                            worksheet.Cells[row, 9].Value = pc.OsVersion;
                            worksheet.Cells[row, 10].Value = pc.IpAddress;
                            worksheet.Cells[row, 11].Value = pc.MacAddress;
                            worksheet.Cells[row, 12].Value = pc.Status.ToString();
                            worksheet.Cells[row, 13].Value = pc.User?.Name;
                            worksheet.Cells[row, 14].Value = pc.Office?.Number;
                            worksheet.Cells[row, 15].Value = pc.LastSeen.ToString("dd.MM.yyyy HH:mm");
                            row++;
                        }

                        worksheet.Cells.AutoFitColumns();
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));

                        MessageBox.Show($"Экспорт завершен!\nФайл сохранен: {saveFileDialog.FileName}",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}