using Infragistics.Controls.Barcodes;
using Infragistics.Win;
using Infragistics.Win.DataVisualization;
using Infragistics.Win.UltraWinGrid;
using System.Data;

namespace UltraGrid_Barcode
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            ultraGrid1.DataSource = getTable();
        }

        private DataTable getTable()
        {
            var table = new DataTable();

            table.Columns.Add("col1", typeof(Int32));
            table.Columns.Add("col2", typeof(string));

            var rand = new Random();

            for (var i = 0; i < 5; i++)
            {
                table.Rows.Add(new object[] { i, rand.Next(1000000, 10000000).ToString() + rand.Next(10000, 100000).ToString() });
            }

            return table;
        }

        private void ultraGrid1_InitializeLayout(object sender, InitializeLayoutEventArgs e)
        {
            e.Layout.Override.RowSizing = RowSizing.AutoFixed;
            e.Layout.GroupByBox.Hidden = true;

            var barcode = new UltraEanUpcBarcode();
            barcode.CodeType = EanUpcCodeType.Ean13;
            barcode.Height = 100;

            var barcodeRenderer = new BarcodeRenderer(barcode);

            e.Layout.Bands[0].Columns["col2"].Editor = barcodeRenderer;
            e.Layout.Bands[0].Columns["col2"].Width = 200;
        }
    }

    class BarcodeRenderer : ControlContainerEditor
    {
        private UltraEanUpcBarcode barcode;

        public BarcodeRenderer(UltraEanUpcBarcode barcode)
        {
            this.barcode = barcode;
            this.RenderingControl = barcode;
        }

        protected override object RendererValue
        {
            get
            {
                return this.barcode.Data;
            }
            set
            {
                this.barcode.Data = value.ToString();
            }
        }
    }
}
