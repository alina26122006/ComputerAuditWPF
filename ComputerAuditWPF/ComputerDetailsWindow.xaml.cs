using System;
using System.Linq;
using System.Text.Json;
using System.Windows;
using ComputerAuditWPF.Models;

namespace ComputerAuditWPF
{
    public partial class ComputerDetailsWindow : Window
    {
        public ComputerDetailsWindow(string rawJson, string computerName)
        {
            InitializeComponent();
            lblTitle.Text = $"Детальная информация: {computerName}";
            LoadData(rawJson);
        }

        private void LoadData(string rawJson)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(rawJson);
                JsonElement root = doc.RootElement;

                // Основная информация
                txtComputerName.Text = root.TryGetProperty("ComputerName", out JsonElement cn) ? cn.GetString() : "N/A";
                txtDomainUser.Text = root.TryGetProperty("DomainUser", out JsonElement du) ? du.GetString() : "N/A";
                txtWindowsVersion.Text = root.TryGetProperty("WindowsVersion", out JsonElement wv) ? wv.GetString() : "N/A";

                // Системные идентификаторы
                if (root.TryGetProperty("SystemIds", out JsonElement systemIds))
                {
                    txtSystemUUID.Text = systemIds.TryGetProperty("SystemUUID", out JsonElement uuid) ? uuid.GetString() : "N/A";
                    txtBIOSSerial.Text = systemIds.TryGetProperty("BIOSSerial", out JsonElement bios) ? bios.GetString() : "N/A";
                }

                // Материнская плата
                if (root.TryGetProperty("Motherboard", out JsonElement motherboard))
                {
                    txtMotherboardManufacturer.Text = motherboard.TryGetProperty("Manufacturer", out JsonElement man) ? man.GetString() : "N/A";
                    txtMotherboardProduct.Text = motherboard.TryGetProperty("Product", out JsonElement prod) ? prod.GetString() : "N/A";
                    txtMotherboardSerial.Text = motherboard.TryGetProperty("Serial", out JsonElement ser) ? ser.GetString() : "N/A";
                }

                // Процессор
                if (root.TryGetProperty("CPU", out JsonElement cpu))
                {
                    txtCPUName.Text = cpu.TryGetProperty("Name", out JsonElement name) ? name.GetString() : "N/A";
                    txtProcessorId.Text = cpu.TryGetProperty("ProcessorId", out JsonElement pid) ? pid.GetString() : "N/A";

                    int cores = cpu.TryGetProperty("Cores", out JsonElement c) ? c.GetInt32() : 0;
                    int threads = cpu.TryGetProperty("Threads", out JsonElement t) ? t.GetInt32() : 0;
                    txtCoresThreads.Text = $"{cores} / {threads}";
                }

                // Оперативная память
                if (root.TryGetProperty("RAM", out JsonElement ram))
                {
                    double totalRam = ram.TryGetProperty("TotalRAMGB", out JsonElement total) ? total.GetDouble() : 0;
                    txtRAMSummary.Text = $"Всего RAM: {totalRam} GB | Слотов: {(ram.TryGetProperty("TotalSlots", out JsonElement slots) ? slots.GetInt32() : 0)}";
                    if (ram.TryGetProperty("Modules", out JsonElement modules) && modules.ValueKind == JsonValueKind.Array)
                    {
                        var ramModules = modules.EnumerateArray()
                            .Select(m => new
                            {
                                Capacity = m.TryGetProperty("CapacityGB", out JsonElement cap) ? $"{cap.GetDouble()} GB" : "N/A",
                                Speed = m.TryGetProperty("SpeedMHz", out JsonElement spd) ? $"{spd.GetString()} MHz" : "N/A",
                                PartNumber = m.TryGetProperty("PartNumber", out JsonElement pn) ? pn.GetString() : "N/A"
                            }).ToList();
                        dgRAMModules.ItemsSource = ramModules;
                    }
                }

                // Видеокарты
                if (root.TryGetProperty("GPUs", out JsonElement gpus) && gpus.ValueKind == JsonValueKind.Array)
                {
                    var gpuList = gpus.EnumerateArray()
                        .Select(g => new
                        {
                            Name = g.TryGetProperty("Name", out JsonElement n) ? n.GetString() : "N/A",
                            RAM = g.TryGetProperty("AdapterRAMGB", out JsonElement ramGpu) ? $"{ramGpu.GetDouble()} GB" : "N/A",
                            Driver = g.TryGetProperty("DriverVersion", out JsonElement dv) ? dv.GetString() : "N/A",
                            Resolution = g.TryGetProperty("Resolution", out JsonElement res) ? res.GetString() : "N/A"
                        }).ToList();
                    dgGPU.ItemsSource = gpuList;
                }

                // Диски
                if (root.TryGetProperty("PhysicalDisks", out JsonElement disks) && disks.ValueKind == JsonValueKind.Array)
                {
                    var diskList = disks.EnumerateArray()
                        .Select(d => new
                        {
                            Model = d.TryGetProperty("Model", out JsonElement m) ? m.GetString() : "N/A",
                            Size = d.TryGetProperty("SizeGB", out JsonElement s) ? $"{s.GetDouble():F0} GB" : "N/A",
                            Serial = d.TryGetProperty("SerialNumber", out JsonElement sn) ? sn.GetString() : "N/A"
                        }).ToList();
                    dgDisks.ItemsSource = diskList;
                }

                // Мониторы
                if (root.TryGetProperty("Monitors", out JsonElement monitors) && monitors.ValueKind == JsonValueKind.Array)
                {
                    var monitorList = monitors.EnumerateArray()
                        .Select(m => new
                        {
                            Model = m.TryGetProperty("ModelName", out JsonElement mn) ? mn.GetString() : "N/A",
                            Serial = m.TryGetProperty("SerialNumber", out JsonElement snM) ? snM.GetString() : "N/A",
                            Manufacturer = m.TryGetProperty("ManufacturerCode", out JsonElement mc) ? mc.GetString() : "N/A",
                            Diagonal = m.TryGetProperty("DiagonalInches", out JsonElement diag) ? $"{diag.GetDouble():F0}\"" : "N/A"
                        }).ToList();
                    dgMonitors.ItemsSource = monitorList;
                }

                // Принтеры
                if (root.TryGetProperty("Printers", out JsonElement printers) && printers.ValueKind == JsonValueKind.Array)
                {
                    var printerList = printers.EnumerateArray()
                        .Select(p => new
                        {
                            Name = p.TryGetProperty("Name", out JsonElement pn) ? pn.GetString() : "N/A",
                            Status = p.TryGetProperty("Status", out JsonElement st) ? st.GetString() : "N/A",
                            Port = p.TryGetProperty("PortName", out JsonElement port) ? port.GetString() : "N/A",
                            IP = p.TryGetProperty("IPAddress", out JsonElement ip) ? ip.GetString() : "N/A"
                        }).ToList();
                    dgPrinters.ItemsSource = printerList;
                }

                // Сетевые адаптеры
                if (root.TryGetProperty("NetworkAdapters", out JsonElement netAdapters) && netAdapters.ValueKind == JsonValueKind.Array)
                {
                    var adapterList = netAdapters.EnumerateArray()
                        .Select(a => new
                        {
                            Name = a.TryGetProperty("Name", out JsonElement n) ? n.GetString() : "N/A",
                            MAC = a.TryGetProperty("MACAddress", out JsonElement mac) ? mac.GetString() : "N/A",
                            IP = a.TryGetProperty("IPv4Address", out JsonElement ip) ? ip.GetString() : "N/A",
                            Status = a.TryGetProperty("Status", out JsonElement st) ? st.GetString() : "N/A"
                        }).ToList();
                    dgNetworkAdapters.ItemsSource = adapterList;
                }

                // Полный JSON
                txtFullJson.Text = FormatJson(rawJson);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string FormatJson(string json)
        {
            try
            {
                using JsonDocument doc = JsonDocument.Parse(json);
                return JsonSerializer.Serialize(doc.RootElement, new JsonSerializerOptions { WriteIndented = true });
            }
            catch
            {
                return json;
            }
        }
    }
}