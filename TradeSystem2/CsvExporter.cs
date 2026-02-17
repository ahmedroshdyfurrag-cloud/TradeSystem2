using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TradeSystem2.Helpers
{
    public static class CsvExporter
    {
        public static void ExportDataGridView(DataGridView dgv, string fileName)
        {
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للتصدير");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = fileName + "_" + DateTime.Now.ToString("yyyyMMdd");

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();

                // ✅ Headers
                foreach (DataGridViewColumn col in dgv.Columns)
                {
                    if (col.Visible)
                        sb.Append(col.HeaderText + ",");
                }

                sb.AppendLine();

                // ✅ Rows
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (row.IsNewRow) continue;

                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        if (cell.Visible)
                        {
                            string value = cell.Value?.ToString()
                                .Replace(",", " ")
                                .Replace("\n", " ")
                                .Replace("\r", " ");

                            sb.Append(value + ",");
                        }
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("✅ تم تصدير الملف بنجاح",
                    "Thimar System",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }


        // ⭐ تصدير DataTable (للتقارير)
        public static void ExportDataTable(DataTable dt, string fileName)
        {
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للتصدير");
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV File (*.csv)|*.csv";
                sfd.FileName = fileName;

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();

                // headers
                foreach (DataColumn col in dt.Columns)
                    sb.Append(col.ColumnName + ",");

                sb.AppendLine();

                // rows
                foreach (DataRow row in dt.Rows)
                {
                    foreach (var item in row.ItemArray)
                    {
                        string value = item.ToString()
                            .Replace(",", " ")
                            .Replace("\n", " ");

                        sb.Append(value + ",");
                    }

                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);

                MessageBox.Show("✅ تم تصدير التقرير بنجاح");
            }
        }
    }
}
