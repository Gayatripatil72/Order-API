
using Microsoft.Data.SqlClient;
using System.Collections.Generic;
using WebAssignment2.DataAccess;
using WebAssignmengt2.Models;
using System.Data;

namespace WebAssignmengt2.Repository
{
    public class OrderRepository
    {
        private readonly DBHelper _db;

        public OrderRepository(IConfiguration config)
        {
            _db = new DBHelper(config);
        }

        public void AddOrder(Order order)
        {
            using var conn = _db.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();

            try
            {
                // Insert Order
                var orderCmd = new SqlCommand("InsertOrder", conn, tran)
                {
                    CommandType = CommandType.StoredProcedure
                };

                orderCmd.Parameters.AddWithValue("@CustName", order.CustName);
                orderCmd.Parameters.AddWithValue("@OrderDate", order.OrderDate);

                var outputId = new SqlParameter("@OrderId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                orderCmd.Parameters.Add(outputId);

                orderCmd.ExecuteNonQuery();
                int orderId = (int)outputId.Value;

                // Insert Items
                foreach (var item in order.Items)
                {
                    var itemCmd = new SqlCommand("InsertOrderItem", conn, tran)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    itemCmd.Parameters.AddWithValue("@OrderId", orderId);
                    itemCmd.Parameters.AddWithValue("@ProductName", item.ProductName);
                    itemCmd.Parameters.AddWithValue("@Qunatity", item.Qunatity);
                    itemCmd.Parameters.AddWithValue("@UnitPrice", item.UnitPrice);

                    itemCmd.ExecuteNonQuery();
                }

                tran.Commit();
            }
            catch
            {
                tran.Rollback();
                throw;
            }
        }

        public Order GetOrderById(int id)
        {
            var order = new Order();
            order.Items = new List<OrderItem>();

            using var conn = _db.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("GetOrderById", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@OrderId", id);

            using var reader = cmd.ExecuteReader();

            // Read order details
            if (reader.Read())
            {
                order.OrderId = reader.GetInt32(reader.GetOrdinal("OrderId"));
                order.CustName = reader["CustName"].ToString();
                order.OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate"));
            }
            else
            {
                return null;
            }

            // Read items
            if (reader.NextResult())
            {
                while (reader.Read())
                {
                    order.Items.Add(new OrderItem
                    {
                        ItemId = reader.GetInt32(reader.GetOrdinal("ItemId")),
                        OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                        ProductName = reader["ProductName"].ToString(),
                        Qunatity = reader.GetInt32(reader.GetOrdinal("Qunatity")),
                        UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice"))
                    });
                }
            }

            return order;
        }

        public List<Order> GetAllOrders()
        {
            var orders = new List<Order>();

            using var conn = _db.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("GetAllOrders", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                orders.Add(new Order
                {
                    OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                    CustName = reader["CustName"].ToString(),
                    OrderDate = reader.GetDateTime(reader.GetOrdinal("OrderDate")),
                    Items = new List<OrderItem>() // Can be loaded later if needed
                });
            }

            return orders;
        }

        public bool DeleteOrder(int id)
        {
            using var conn = _db.GetConnection();
            conn.Open();

            var cmd = new SqlCommand("DeleteOrder", conn)
            {
                CommandType = CommandType.StoredProcedure
            };
            cmd.Parameters.AddWithValue("@OrderId", id);

            int result = cmd.ExecuteNonQuery();
            return result > 0;
        }

        
    }
}