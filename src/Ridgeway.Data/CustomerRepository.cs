using System.Data.SqlClient;

namespace Ridgeway.Data
{
    public class Customer
    {
        public int Id;
        public string Name;
        public string Email;
        public string Phone;
        public string VatNumber;
        public bool IsStaff;
    }

    public class CustomerRepository
    {
        public Customer FindByLogin(string email, string passwordHash)
        {
            return One("SELECT id, name, email, phone, vat_number, is_staff FROM customers WHERE email = @email AND password_md5 = @hash",
                       new SqlParameter("@email", email ?? ""), new SqlParameter("@hash", passwordHash));
        }

        public Customer Find(string id)
        {
            return One("SELECT id, name, email, phone, vat_number, is_staff FROM customers WHERE id = " + id);
        }

        private static Customer One(string sql, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(OrderRepository.ConnectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddRange(parameters);
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read())
                    {
                        return null;
                    }
                    return new Customer
                    {
                        Id = r.GetInt32(0), Name = r.GetString(1), Email = r.GetString(2), Phone = r.GetString(3),
                        VatNumber = r.GetString(4), IsStaff = r.GetBoolean(5),
                    };
                }
            }
        }
    }
}
