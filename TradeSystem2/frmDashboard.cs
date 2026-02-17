using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace TradeSystem2
{
    public partial class frmDashboard : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;
Database=AccountingDB;
Trusted_Connection=True;
TrustServerCertificate=True;";

        public frmDashboard()
        {
            InitializeComponent();
            // لو عندك Load Event في الديزاينر سيشتغل، لكن نضمن هنا كمان
            this.Load += frmDashboard_Load;
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            // حاول تحديث الداشبورد عند الفتح
            RefreshDashboardSafe();
        }

        // ✅ هذه الميثود مطلوبة لأن الديزاينر عامل لها ربط
        private void btnDashRefresh_Click(object sender, EventArgs e)
        {
            RefreshDashboardSafe();
        }

        // ================= Helpers: Find Controls by Name =================
        private Chart GetChart(string name)
            => this.Controls.Find(name, true).FirstOrDefault() as Chart;

        private DataGridView GetGrid(string name)
            => this.Controls.Find(name, true).FirstOrDefault() as DataGridView;

        private DateTimePicker GetDate(string name)
            => this.Controls.Find(name, true).FirstOrDefault() as DateTimePicker;

        private Label GetLabel(string name)
            => this.Controls.Find(name, true).FirstOrDefault() as Label;

        private void RefreshDashboardSafe()
        {
            // ✅ غيّر الأسماء هنا لو كانت مختلفة في Designer
            var chart = GetChart("chartSalesDaily");
            var dgvCustomers = GetGrid("dgvCustomersTop");
            var dgvItems = GetGrid("dgvItemsTop");
            var dtFrom = GetDate("dtDashFrom");
            var dtTo = GetDate("dtDashTo");

            var lblInvoices = GetLabel("lblInvoiceCount");
            var lblSales = GetLabel("lblSalesTotal");
            var lblPaid = GetLabel("lblPaidTotal");
            var lblRemaining = GetLabel("lblRemainingTotal");

            if (dtFrom == null || dtTo == null)
            {
                MessageBox.Show("لم يتم العثور على dtDashFrom / dtDashTo في الداشبورد. تأكد من Name في Designer.");
                return;
            }

            // لو الكنترول غير موجود مش هنكسر البرنامج
            // هنكمل اللي موجود فقط
            DateTime from = dtFrom.Value.Date;
            DateTime to = dtTo.Value.Date;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // ====== KPIs ======
                using (SqlCommand cmd = new SqlCommand(@"
SELECT
    COUNT(*) AS InvoiceCount,
    ISNULL(SUM(Total),0) AS SalesTotal,
    ISNULL(SUM(Paid),0)  AS PaidTotal,
    ISNULL(SUM(Total-Paid),0) AS RemainingTotal
FROM SalesInvoices
WHERE InvoiceDate >= @from AND InvoiceDate < DATEADD(day,1,@to);", con))
                {
                    cmd.Parameters.AddWithValue("@from", from);
                    cmd.Parameters.AddWithValue("@to", to);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            if (lblInvoices != null) lblInvoices.Text = r["InvoiceCount"].ToString();
                            if (lblSales != null) lblSales.Text = Convert.ToDecimal(r["SalesTotal"]).ToString("0.00");
                            if (lblPaid != null) lblPaid.Text = Convert.ToDecimal(r["PaidTotal"]).ToString("0.00");
                            if (lblRemaining != null) lblRemaining.Text = Convert.ToDecimal(r["RemainingTotal"]).ToString("0.00");
                        }
                    }
                }

                // ====== Chart Daily Sales ======
                if (chart != null)
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT
    CAST(InvoiceDate as date) AS D,
    ISNULL(SUM(Total),0) AS Total
FROM SalesInvoices
WHERE InvoiceDate >= @from AND InvoiceDate < DATEADD(day,1,@to)
GROUP BY CAST(InvoiceDate as date)
ORDER BY D;", con))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@from", from);
                        da.SelectCommand.Parameters.AddWithValue("@to", to);
                        da.Fill(dt);
                    }

                    chart.Series.Clear();
                    if (chart.ChartAreas.Count == 0) chart.ChartAreas.Add(new ChartArea("Main"));
                    var s = new Series("Sales")
                    {
                        ChartType = SeriesChartType.Column,
                        XValueMember = "D",
                        YValueMembers = "Total"
                    };
                    chart.Series.Add(s);
                    chart.DataSource = dt;
                    chart.DataBind();
                }

                // ====== Top Customers ======
                if (dgvCustomers != null)
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 10
    C.CustomerName AS [Customer],
    ISNULL(SUM(SI.Total),0) AS [Total]
FROM SalesInvoices SI
INNER JOIN Customers C ON C.PartyID = SI.PartyID
WHERE SI.InvoiceDate >= @from AND SI.InvoiceDate < DATEADD(day,1,@to)
GROUP BY C.CustomerName
ORDER BY [Total] DESC;", con))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@from", from);
                        da.SelectCommand.Parameters.AddWithValue("@to", to);
                        da.Fill(dt);
                    }
                    dgvCustomers.DataSource = dt;
                }

                // ====== Top Items (by Qty) ======
                if (dgvItems != null)
                {
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT TOP 10
    ItemName AS [Item],
    ISNULL(SUM(Qty),0) AS [Qty]
FROM SalesInvoiceItems
GROUP BY ItemName
ORDER BY [Qty] DESC;", con))
                    {
                        da.Fill(dt);
                    }
                    dgvItems.DataSource = dt;
                }
            }
        }
    }
}
