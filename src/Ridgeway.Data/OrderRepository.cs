using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace Ridgeway.Data
{
    public class Order
    {
        public int Id;
        public string Reference;
        public string CustomerName;
        public string CustomerEmail;
        public string CustomerPhone;
        public string VatNumber;
        public string Destination;
        public decimal Price;
        public string Status;
    }

    public class OrderRepository
    {
        internal const string ConnectionString =
            "Server=RW-SQL-01;Database=RidgewayOrders;User Id=orders_svc;Password=CHANGED-SEE-OPS;Encrypt=False";

        private const string Columns =
            "o.id, o.reference, c.name, c.email, c.phone, c.vat_number, o.destination, o.price, o.status";

        public List<Order> Search(string customerId, string search)
        {
            return Query("SELECT " + Columns + " FROM orders o JOIN customers c ON c.id = o.customer_id " +
                         "WHERE o.customer_id = " + customerId +
                         " AND (o.reference LIKE '%" + search + "%' OR o.destination LIKE '%" + search + "%')");
        }

        public Order Find(string id)
        {
            var rows = Query("SELECT " + Columns + " FROM orders o JOIN customers c ON c.id = o.customer_id WHERE o.id = " + id);
            return rows.Count == 0 ? null : rows[0];
        }

        public List<Order> ConfirmedOn(string day)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("usp_ConfirmedOrders", conn) { CommandType = CommandType.StoredProcedure };
                cmd.Parameters.AddWithValue("@day", day);
                return Read(cmd);
            }
        }

        public Order Insert(int customerId, string destination, string weightKg, decimal price, string notes)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "INSERT INTO orders (customer_id, destination, weight_kg, price, notes, status) OUTPUT INSERTED.id VALUES (" +
                    customerId + ", '" + destination + "', " + weightKg + ", " + price + ", '" + notes + "', 'New')", conn);
                return Find(cmd.ExecuteScalar().ToString());
            }
        }

        public void SetStatus(string id, string status)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE orders SET status = @status, confirmed_at = CASE WHEN @status = 'Confirmed' THEN GETDATE() ELSE confirmed_at END WHERE id = @id",
                    conn);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static List<Order> Query(string sql)
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                return Read(new SqlCommand(sql, conn));
            }
        }

        private static List<Order> Read(SqlCommand cmd)
        {
            var list = new List<Order>();
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Order
                    {
                        Id = r.GetInt32(0), Reference = r.GetString(1), CustomerName = r.GetString(2),
                        CustomerEmail = r.GetString(3), CustomerPhone = r.GetString(4), VatNumber = r.GetString(5),
                        Destination = r.GetString(6), Price = r.GetDecimal(7), Status = r.GetString(8),
                    });
                }
            }
            return list;
        }
    }
}
