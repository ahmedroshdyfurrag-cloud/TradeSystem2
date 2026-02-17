using System;
using System.Data;
using System.Data.SqlClient;

namespace TradeSystem2
{
    public class AccountService
    {
        private readonly string cs;

        public AccountService(string connectionString)
        {
            cs = connectionString;
        }

        /// <summary>
        /// رصيد طرف = OpeningBalance + (مدين - دائن) من JournalEntries
        /// يعتمد على PartyName داخل AccountName (حل بسيط بدون شجرة حسابات)
        /// </summary>
        public decimal GetPartyBalance(int partyId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string partyName = GetPartyName(con, partyId);
                decimal opening = GetOpeningBalance(con, partyId);

                using (SqlCommand cmd = new SqlCommand(@"
SELECT ISNULL(SUM(Debit - Credit), 0)
FROM JournalEntries
WHERE AccountName = @name", con))
                {
                    cmd.Parameters.AddWithValue("@name", partyName);
                    decimal movement = Convert.ToDecimal(cmd.ExecuteScalar());
                    return opening + movement;
                }
            }
        }

        public DataTable GetPartyStatement(int partyId)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                string partyName = GetPartyName(con, partyId);
                decimal opening = GetOpeningBalance(con, partyId);

                using (SqlDataAdapter da = new SqlDataAdapter(@"
;WITH X AS (
    SELECT EntryDate, InvoiceID, Debit, Credit, (Debit - Credit) AS Movement
    FROM JournalEntries
    WHERE AccountName = @name
)
SELECT
    EntryDate AS [التاريخ],
    InvoiceID AS [فاتورة],
    Debit AS [مدين],
    Credit AS [دائن],
    Movement AS [الحركة],
    (@opening + SUM(Movement) OVER(ORDER BY EntryDate, InvoiceID ROWS UNBOUNDED PRECEDING)) AS [الرصيد]
FROM X
ORDER BY EntryDate, InvoiceID", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@name", partyName);
                    da.SelectCommand.Parameters.AddWithValue("@opening", opening);

                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        /// <summary>
        /// إجمالي المبيعات حسب الصنف خلال فترة
        /// </summary>
        public DataTable GetSalesByItem(DateTime from, DateTime to)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT
    SII.ItemCode AS [كود],
    SII.ItemName AS [الصنف],
    SUM(SII.Qty) AS [إجمالي الكمية],
    SUM(SII.Qty * SII.Price) AS [إجمالي المبيعات]
FROM SalesInvoiceItems SII
INNER JOIN SalesInvoices SI ON SI.InvoiceID = SII.InvoiceID
WHERE SI.InvoiceDate >= @from AND SI.InvoiceDate < DATEADD(day,1,@to)
GROUP BY SII.ItemCode, SII.ItemName
ORDER BY [إجمالي المبيعات] DESC", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@from", from.Date);
                da.SelectCommand.Parameters.AddWithValue("@to", to.Date);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        /// <summary>
        /// ملخص التكاليف (نثرية + مقاولين نقل/عمالة/فرز/إشراف) من JournalEntries بطريقة بسيطة:
        /// أي AccountName يبدأ بـ "مقاول" أو "مصاريف" نعتبره تكلفة.
        /// </summary>
        public DataTable GetCostsSummary(DateTime from, DateTime to)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT
    AccountName AS [البند],
    SUM(Debit) AS [إجمالي مدين],
    SUM(Credit) AS [إجمالي دائن],
    SUM(Debit - Credit) AS [الصافي]
FROM JournalEntries
WHERE EntryDate >= @from AND EntryDate < DATEADD(day,1,@to)
  AND (AccountName LIKE N'%مصاريف%' OR AccountName LIKE N'%مقاول%' OR AccountName LIKE N'%نقل%' OR AccountName LIKE N'%فرز%' OR AccountName LIKE N'%اشراف%' OR AccountName LIKE N'%إشراف%')
GROUP BY AccountName
ORDER BY [الصافي] DESC", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@from", from.Date);
                da.SelectCommand.Parameters.AddWithValue("@to", to.Date);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private string GetPartyName(SqlConnection con, int partyId)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT PartyName FROM Parties WHERE PartyID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", partyId);
                object r = cmd.ExecuteScalar();
                return (r == null || r == DBNull.Value) ? "طرف" : r.ToString();
            }
        }

        private decimal GetOpeningBalance(SqlConnection con, int partyId)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(OpeningBalance,0) FROM Parties WHERE PartyID=@id", con))
            {
                cmd.Parameters.AddWithValue("@id", partyId);
                return Convert.ToDecimal(cmd.ExecuteScalar());
            }
        }
    }
}
