using Entity;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Data
{
    public class DInvoice
    {

        public List<Invoice> Read()
        {
            List<Invoice> list = new List<Invoice>();
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_ReadInvoices", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Invoice
                    {
                        InvoiceID = Convert.ToInt32(reader["invoice_id"]),
                        CustomerID = reader["customer_id"] != DBNull.Value ? Convert.ToInt32(reader["customer_id"]) : (int?)null,
                        Customer = new Customer
                        {
                            CustomerID = Convert.ToInt32(reader["c_id"]),
                            Name = reader["name"].ToString(),
                            Address = reader["address"].ToString(),
                            Phone = reader["phone"].ToString(),
                            Active = Convert.ToBoolean(reader["customer_active"])
                        },
                        Date = Convert.ToDateTime(reader["date"]),
                        Total = Convert.ToDecimal(reader["total"]),
                        Active = true
                    });
                }
            }
            return list;
        }

        public void Create(Invoice invoice)
        {
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_CreateInvoice", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@customer_id", (object)invoice.CustomerID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date", invoice.Date);
                cmd.Parameters.AddWithValue("@total", invoice.Total);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Update(Invoice invoice)
        {
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateInvoice", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@invoice_id", invoice.InvoiceID);
                cmd.Parameters.AddWithValue("@customer_id", (object)invoice.CustomerID ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@date", invoice.Date);
                cmd.Parameters.AddWithValue("@total", invoice.Total);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }


        public void Delete(Invoice invoice)
        {
            using (SqlConnection conn = new SqlConnection(Constant._connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteInvoice", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@invoice_id", invoice.InvoiceID);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
