using System;
using System.Windows.Forms;
using SbisEtrn.Models;

namespace SbisEtrn.Forms
{
    public partial class DocumentDetailsForm : Form
    {
        public DocumentDetailsForm(DocumentDetails details)
        {
            InitializeComponent();
            UiTheme.EnableDarkTitleBar(this);
            UiTheme.ApplyAppIcon(this);

            if (details == null)
            {
                UiMessageBox.Show(this, "Документ не содержит деталей.",
                    "Просмотр", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Text = $"Накладная №{details.Number} от {FormatDate(details.DocumentDate)}";

            var vm = new DocumentDetailsViewModel(details);
            propertyGrid.SelectedObject = vm;

            // Раскрываем категории сразу.
            try
            {
                if (propertyGrid.SelectedGridItem != null)
                {
                    foreach (GridItem item in propertyGrid.SelectedGridItem.GridItems)
                    {
                        item.Expanded = true;
                    }
                }
            }
            catch
            {
                // не критично — пользователь раскроет вручную
            }
        }

        private static string FormatDate(DateTime? dt)
        {
            return dt.HasValue
                ? dt.Value.ToString("dd.MM.yyyy")
                : string.Empty;
        }
    }

    /// <summary>
    /// Модель для PropertyGrid — только для чтения, понятные имена полей.
    /// </summary>
    public class DocumentDetailsViewModel
    {
        private readonly DocumentDetails _d;

        public DocumentDetailsViewModel(DocumentDetails d) { _d = d; }

        // ---- Основное ----

        [System.ComponentModel.Category("Основное")]
        [System.ComponentModel.DisplayName("Номер")]
        [System.ComponentModel.ReadOnly(true)]
        public string Number => _d.Number;

        [System.ComponentModel.Category("Основное")]
        [System.ComponentModel.DisplayName("Дата")]
        [System.ComponentModel.ReadOnly(true)]
        public string Date => _d.DocumentDate.HasValue
            ? _d.DocumentDate.Value.ToString("dd.MM.yyyy")
            : string.Empty;

        [System.ComponentModel.Category("Основное")]
        [System.ComponentModel.DisplayName("Статус")]
        [System.ComponentModel.ReadOnly(true)]
        public string Status => _d.Status;

        [System.ComponentModel.Category("Основное")]
        [System.ComponentModel.DisplayName("Направление")]
        [System.ComponentModel.ReadOnly(true)]
        public string Direction => _d.Direction;

        // ---- Участники ----

        [System.ComponentModel.Category("Участники")]
        [System.ComponentModel.DisplayName("Грузоотправитель")]
        [System.ComponentModel.ReadOnly(true)]
        public string Shipper => FormatOrg(_d.ShipperName, _d.ShipperInn);

        [System.ComponentModel.Category("Участники")]
        [System.ComponentModel.DisplayName("Грузополучатель")]
        [System.ComponentModel.ReadOnly(true)]
        public string Consignee => FormatOrg(_d.ConsigneeName, _d.ConsigneeInn);

        [System.ComponentModel.Category("Участники")]
        [System.ComponentModel.DisplayName("Перевозчик")]
        [System.ComponentModel.ReadOnly(true)]
        public string Carrier => FormatOrg(_d.CarrierName, _d.CarrierInn);

        // ---- Маршрут ----

        [System.ComponentModel.Category("Маршрут")]
        [System.ComponentModel.DisplayName("Адрес погрузки")]
        [System.ComponentModel.ReadOnly(true)]
        public string LoadingAddress => _d.LoadingAddress;

        [System.ComponentModel.Category("Маршрут")]
        [System.ComponentModel.DisplayName("Адрес доставки")]
        [System.ComponentModel.ReadOnly(true)]
        public string DeliveryAddress => _d.DeliveryAddress;

        // ---- Транспорт ----

        [System.ComponentModel.Category("Транспорт")]
        [System.ComponentModel.DisplayName("Водитель")]
        [System.ComponentModel.ReadOnly(true)]
        public string DriverName => _d.DriverName;

        [System.ComponentModel.Category("Транспорт")]
        [System.ComponentModel.DisplayName("Водительское удостоверение")]
        [System.ComponentModel.ReadOnly(true)]
        public string DriverLicense => _d.DriverLicense;

        [System.ComponentModel.Category("Транспорт")]
        [System.ComponentModel.DisplayName("ТС (марка)")]
        [System.ComponentModel.ReadOnly(true)]
        public string VehicleBrand => _d.VehicleBrand;

        [System.ComponentModel.Category("Транспорт")]
        [System.ComponentModel.DisplayName("ТС (номер)")]
        [System.ComponentModel.ReadOnly(true)]
        public string VehicleNumber => _d.VehicleNumber;

        // ---- Груз ----

        [System.ComponentModel.Category("Груз")]
        [System.ComponentModel.DisplayName("Наименование")]
        [System.ComponentModel.ReadOnly(true)]
        public string CargoName => _d.CargoName;

        [System.ComponentModel.Category("Груз")]
        [System.ComponentModel.DisplayName("Вес брутто")]
        [System.ComponentModel.ReadOnly(true)]
        public decimal? GrossWeight => _d.GrossWeight;

        [System.ComponentModel.Category("Груз")]
        [System.ComponentModel.DisplayName("Количество мест")]
        [System.ComponentModel.ReadOnly(true)]
        public int? PackageCount => _d.PackageCount;

        [System.ComponentModel.Category("Груз")]
        [System.ComponentModel.DisplayName("Стоимость")]
        [System.ComponentModel.ReadOnly(true)]
        public decimal? CargoValue => _d.CargoValue;

        // ---- Вспомогательное ----

        private static string FormatOrg(string name, string inn)
        {
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(inn))
                return "—";
            if (string.IsNullOrWhiteSpace(inn))
                return name;
            if (string.IsNullOrWhiteSpace(name))
                return $"ИНН {inn}";
            return $"{name} (ИНН {inn})";
        }
    }
}