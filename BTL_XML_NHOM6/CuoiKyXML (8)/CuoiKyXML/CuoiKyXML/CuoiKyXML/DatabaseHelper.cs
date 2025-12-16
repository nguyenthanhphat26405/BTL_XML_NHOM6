using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace CuoiKyXML
{
    public class DatabaseHelper
    {
        private static string connectionString = ConfigurationManager.ConnectionStrings["QuanLyNhaTroConnection"].ConnectionString;

        // Generic helper methods for reuse
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static DataTable ExecuteDataTable(string query, CommandType commandType = CommandType.Text, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = commandType;
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query, CommandType commandType = CommandType.Text, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = commandType;
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        public static object ExecuteScalar(string query, CommandType commandType = CommandType.Text, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.CommandType = commandType;
                    if (parameters != null && parameters.Length > 0)
                        cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteScalar();
                }
            }
        }

        public static void FillDataTable(SqlCommand cmd, DataTable dt)
        {
            if (cmd == null) throw new ArgumentNullException(nameof(cmd));
            if (dt == null) throw new ArgumentNullException(nameof(dt));
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                cmd.Connection = conn;
                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }
        }

        // ========== PHÒNG ==========
        public static DataTable GetAllRooms()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Rooms ORDER BY RoomCode";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static DataRow GetRoomByCode(string roomCode)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Rooms WHERE RoomCode = @RoomCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomCode", roomCode);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static DataRow GetRoomById(int roomID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Rooms WHERE RoomID = @RoomID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static void UpdateRoomStatus(string roomCode, string status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Rooms SET Status = @Status WHERE RoomCode = @RoomCode";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@RoomCode", roomCode);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ========== KHÁCH THUÊ ==========
        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Customers ORDER BY FullName";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static DataRow GetCustomerByCCCD(string cccd)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Customers WHERE CCCD = @CCCD";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CCCD", cccd);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int InsertCustomer(string fullName, int? birthYear, string phone, string cccd, 
            string address, string vehicleType, string vehiclePlate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Customers (FullName, BirthYear, Phone, CCCD, Address, VehicleType, VehiclePlate)
                                VALUES (@FullName, @BirthYear, @Phone, @CCCD, @Address, @VehicleType, @VehiclePlate);
                                SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@BirthYear", birthYear.HasValue ? (object)birthYear.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Phone", phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CCCD", cccd ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@VehicleType", vehicleType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@VehiclePlate", vehiclePlate ?? (object)DBNull.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public static void UpdateCustomer(int customerID, string fullName, int? birthYear, string phone, string cccd,
            string address, string vehicleType, string vehiclePlate)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE Customers SET 
                                FullName = @FullName, 
                                BirthYear = @BirthYear, 
                                Phone = @Phone, 
                                CCCD = @CCCD, 
                                Address = @Address, 
                                VehicleType = @VehicleType, 
                                VehiclePlate = @VehiclePlate
                                WHERE CustomerID = @CustomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.Parameters.AddWithValue("@FullName", fullName);
                    cmd.Parameters.AddWithValue("@BirthYear", birthYear.HasValue ? (object)birthYear.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@Phone", phone ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@CCCD", cccd ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@Address", address ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@VehicleType", vehicleType ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@VehiclePlate", vehiclePlate ?? (object)DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void DeleteCustomer(int customerID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable SearchCustomers(string searchTerm)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM Customers 
                                WHERE FullName LIKE @Search OR 
                                      Phone LIKE @Search OR 
                                      CCCD LIKE @Search OR 
                                      Address LIKE @Search
                                ORDER BY FullName";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        // ========== PHÒNG - KHÁCH ==========
        public static DataTable GetRoomCustomers(int roomID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT rc.*, c.FullName, c.BirthYear, c.Phone, c.CCCD, c.Address, c.VehicleType, c.VehiclePlate
                                FROM RoomCustomers rc
                                INNER JOIN Customers c ON rc.CustomerID = c.CustomerID
                                WHERE rc.RoomID = @RoomID AND rc.DateLeave IS NULL
                                ORDER BY rc.DateJoin";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt;
        }

        public static void AddCustomerToRoom(int roomID, int customerID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO RoomCustomers (RoomID, CustomerID, DateJoin)
                                VALUES (@RoomID, @CustomerID, GETDATE())";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void RemoveCustomerFromRoom(int roomID, int customerID)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE RoomCustomers 
                                SET DateLeave = GETDATE()
                                WHERE RoomID = @RoomID AND CustomerID = @CustomerID AND DateLeave IS NULL";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    cmd.Parameters.AddWithValue("@CustomerID", customerID);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ========== HỢP ĐỒNG ==========
        public static DataTable GetAllContracts()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT c.*, r.RoomCode 
                                FROM Contracts c
                                INNER JOIN Rooms r ON c.RoomID = r.RoomID
                                ORDER BY c.ContractID DESC";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static DataRow GetContractByRoomID(int roomID)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT TOP 1 * FROM Contracts 
                                WHERE RoomID = @RoomID 
                                ORDER BY ContractID DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public static int InsertContract(int roomID, DateTime startDate, int priceRoom, int priceElectric, 
            int priceWater, int priceInternet, int priceCleaning)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Contracts (RoomID, StartDate, PriceRoom, PriceElectric, PriceWater, PriceInternet, PriceCleaning)
                                VALUES (@RoomID, @StartDate, @PriceRoom, @PriceElectric, @PriceWater, @PriceInternet, @PriceCleaning);
                                SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@PriceRoom", priceRoom);
                    cmd.Parameters.AddWithValue("@PriceElectric", priceElectric);
                    cmd.Parameters.AddWithValue("@PriceWater", priceWater);
                    cmd.Parameters.AddWithValue("@PriceInternet", priceInternet);
                    cmd.Parameters.AddWithValue("@PriceCleaning", priceCleaning);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // ========== HÓA ĐƠN ==========
        public static DataTable GetAllBills()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM v_BillDetail ORDER BY Year DESC, Month DESC";
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                {
                    adapter.Fill(dt);
                }
            }
            return dt;
        }

        public static void CreateBill(int roomID, int month, int year, int oldElectric, int newElectric, 
            int oldWater, int newWater)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("sp_CreateBill", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@RoomID", roomID);
                    cmd.Parameters.AddWithValue("@Month", month);
                    cmd.Parameters.AddWithValue("@Year", year);
                    cmd.Parameters.AddWithValue("@OldElectric", oldElectric);
                    cmd.Parameters.AddWithValue("@NewElectric", newElectric);
                    cmd.Parameters.AddWithValue("@OldWater", oldWater);
                    cmd.Parameters.AddWithValue("@NewWater", newWater);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ========== ĐĂNG NHẬP ==========
        public static bool ValidateUser(string username, string password)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", username);
                    cmd.Parameters.AddWithValue("@Password", password);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }
    }
}

