using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace Rubab_Tailors
{
    internal class DatabaseHelper
    {
        private static string dbPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tailor_database.db");
        private static string connStr => $"Data Source={dbPath}";

        public static SqliteConnection GetConnection()
        {
            var con = new SqliteConnection(connStr);
            con.Open();

            // Status column auto-add
            try
            {
                var alter = con.CreateCommand();
                alter.CommandText = "ALTER TABLE customer ADD COLUMN status TEXT DEFAULT 'pending'";
                alter.ExecuteNonQuery();
            }
            catch { }

            return con;
        }

        // ─── CUSTOMERS ───────────────────────────────────────────────

        public static List<CustomerModel> GetAllCustomers()
        {
            var list = new List<CustomerModel>();
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                SELECT c.id, c.name, c.phone, c.booking_date, c.return_date,
                       c.suits, c.total, c.received, c.balance,
                       COALESCE(m.lambai,''), COALESCE(m.bazu,''), COALESCE(m.tera,''),
                       COALESCE(m.gala,''), COALESCE(m.chati,''), COALESCE(m.kamar,''),
                       COALESCE(m.shalwar,''), COALESCE(m.poncha,''), COALESCE(m.pajama,''),
                       COALESCE(s.ghera,''), COALESCE(s.collar,''), COALESCE(s.silai,''),
                       COALESCE(s.front_pocket,''), COALESCE(s.shalwar_pocket,''),
                       COALESCE(s.button,''), COALESCE(s.note,''),
                       COALESCE(c.status,'pending')
                FROM customer c
                LEFT JOIN measurements m ON c.id = m.customer_id
                LEFT JOIN styles s ON c.id = s.customer_id
                ORDER BY c.id DESC";

            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CustomerModel
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Phone = reader.GetString(2),
                    BookingDate = reader.GetString(3),
                    ReturnDate = reader.GetString(4),
                    Suits = reader.GetInt32(5),
                    Total = reader.GetDouble(6),
                    Received = reader.GetDouble(7),
                    Balance = reader.GetDouble(8),
                    Lambai = reader.GetString(9),
                    Bazu = reader.GetString(10),
                    Tera = reader.GetString(11),
                    Gala = reader.GetString(12),
                    Chati = reader.GetString(13),
                    Kamar = reader.GetString(14),
                    Shalwar = reader.GetString(15),
                    Poncha = reader.GetString(16),
                    Pajama = reader.GetString(17),
                    Ghera = reader.GetString(18),
                    Collar = reader.GetString(19),
                    Silai = reader.GetString(20),
                    FrontPocket = reader.GetString(21),
                    ShalwarPocket = reader.GetString(22),
                    Button = reader.GetString(23),
                    Note = reader.GetString(24),
                    Status = reader.GetString(25),
                });
            }
            return list;
        }

        public static void AddCustomer(CustomerModel c)
        {
            using var con = GetConnection();
            using var transaction = con.BeginTransaction();
            try
            {
                var cmd = con.CreateCommand();
                cmd.CommandText = @"INSERT INTO customer
                    (name, phone, booking_date, return_date, suits, total, received, balance, status)
                    VALUES (@name, @phone, @booking, @return, @suits, @total, @received, @balance, @status)";
                cmd.Parameters.AddWithValue("@name", c.Name);
                cmd.Parameters.AddWithValue("@phone", c.Phone);
                cmd.Parameters.AddWithValue("@booking", c.BookingDate);
                cmd.Parameters.AddWithValue("@return", c.ReturnDate);
                cmd.Parameters.AddWithValue("@suits", c.Suits);
                cmd.Parameters.AddWithValue("@total", c.Total);
                cmd.Parameters.AddWithValue("@received", c.Received);
                cmd.Parameters.AddWithValue("@balance", c.Balance);
                cmd.Parameters.AddWithValue("@status", c.Status);
                cmd.ExecuteNonQuery();

                cmd.CommandText = "SELECT last_insert_rowid()";
                long customerId = (long)cmd.ExecuteScalar()!;

                var cmd2 = con.CreateCommand();
                cmd2.CommandText = @"INSERT INTO measurements
                    (customer_id, lambai, bazu, tera, gala, chati, kamar, shalwar, poncha, pajama)
                    VALUES (@cid, @lambai, @bazu, @tera, @gala, @chati, @kamar, @shalwar, @poncha, @pajama)";
                cmd2.Parameters.AddWithValue("@cid", customerId);
                cmd2.Parameters.AddWithValue("@lambai", c.Lambai);
                cmd2.Parameters.AddWithValue("@bazu", c.Bazu);
                cmd2.Parameters.AddWithValue("@tera", c.Tera);
                cmd2.Parameters.AddWithValue("@gala", c.Gala);
                cmd2.Parameters.AddWithValue("@chati", c.Chati);
                cmd2.Parameters.AddWithValue("@kamar", c.Kamar);
                cmd2.Parameters.AddWithValue("@shalwar", c.Shalwar);
                cmd2.Parameters.AddWithValue("@poncha", c.Poncha);
                cmd2.Parameters.AddWithValue("@pajama", c.Pajama);
                cmd2.ExecuteNonQuery();

                var cmd3 = con.CreateCommand();
                cmd3.CommandText = @"INSERT INTO styles
                    (customer_id, ghera, collar, silai, front_pocket, shalwar_pocket, button, note)
                    VALUES (@cid, @ghera, @collar, @silai, @pocket, @shalwarpocket, @button, @note)";
                cmd3.Parameters.AddWithValue("@cid", customerId);
                cmd3.Parameters.AddWithValue("@ghera", c.Ghera);
                cmd3.Parameters.AddWithValue("@collar", c.Collar);
                cmd3.Parameters.AddWithValue("@silai", c.Silai);
                cmd3.Parameters.AddWithValue("@pocket", c.FrontPocket);
                cmd3.Parameters.AddWithValue("@shalwarpocket", c.ShalwarPocket);
                cmd3.Parameters.AddWithValue("@button", c.Button);
                cmd3.Parameters.AddWithValue("@note", c.Note);
                cmd3.ExecuteNonQuery();

                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public static void UpdateCustomer(CustomerModel c)
        {
            using var con = GetConnection();
            using var transaction = con.BeginTransaction();
            try
            {
                var cmd = con.CreateCommand();
                cmd.CommandText = @"UPDATE customer SET
                    name=@name, phone=@phone, booking_date=@booking,
                    return_date=@return, suits=@suits, total=@total,
                    received=@received, balance=@balance, status=@status
                    WHERE id=@id";
                cmd.Parameters.AddWithValue("@name", c.Name);
                cmd.Parameters.AddWithValue("@phone", c.Phone);
                cmd.Parameters.AddWithValue("@booking", c.BookingDate);
                cmd.Parameters.AddWithValue("@return", c.ReturnDate);
                cmd.Parameters.AddWithValue("@suits", c.Suits);
                cmd.Parameters.AddWithValue("@total", c.Total);
                cmd.Parameters.AddWithValue("@received", c.Received);
                cmd.Parameters.AddWithValue("@balance", c.Balance);
                cmd.Parameters.AddWithValue("@status", c.Status);
                cmd.Parameters.AddWithValue("@id", c.Id);
                cmd.ExecuteNonQuery();

                var cmd2 = con.CreateCommand();
                cmd2.CommandText = @"UPDATE measurements SET
                    lambai=@lambai, bazu=@bazu, tera=@tera, gala=@gala,
                    chati=@chati, kamar=@kamar, shalwar=@shalwar,
                    poncha=@poncha, pajama=@pajama WHERE customer_id=@cid";
                cmd2.Parameters.AddWithValue("@lambai", c.Lambai);
                cmd2.Parameters.AddWithValue("@bazu", c.Bazu);
                cmd2.Parameters.AddWithValue("@tera", c.Tera);
                cmd2.Parameters.AddWithValue("@gala", c.Gala);
                cmd2.Parameters.AddWithValue("@chati", c.Chati);
                cmd2.Parameters.AddWithValue("@kamar", c.Kamar);
                cmd2.Parameters.AddWithValue("@shalwar", c.Shalwar);
                cmd2.Parameters.AddWithValue("@poncha", c.Poncha);
                cmd2.Parameters.AddWithValue("@pajama", c.Pajama);
                cmd2.Parameters.AddWithValue("@cid", c.Id);
                cmd2.ExecuteNonQuery();

                var cmd3 = con.CreateCommand();
                cmd3.CommandText = @"UPDATE styles SET
                    ghera=@ghera, collar=@collar, silai=@silai,
                    front_pocket=@pocket, shalwar_pocket=@shalwarpocket,
                    button=@button, note=@note WHERE customer_id=@cid";
                cmd3.Parameters.AddWithValue("@ghera", c.Ghera);
                cmd3.Parameters.AddWithValue("@collar", c.Collar);
                cmd3.Parameters.AddWithValue("@silai", c.Silai);
                cmd3.Parameters.AddWithValue("@pocket", c.FrontPocket);
                cmd3.Parameters.AddWithValue("@shalwarpocket", c.ShalwarPocket);
                cmd3.Parameters.AddWithValue("@button", c.Button);
                cmd3.Parameters.AddWithValue("@note", c.Note);
                cmd3.Parameters.AddWithValue("@cid", c.Id);
                cmd3.ExecuteNonQuery();

                transaction.Commit();
            }
            catch { transaction.Rollback(); throw; }
        }

        public static void DeleteCustomer(int id)
        {
            using var con = GetConnection();
            using var transaction = con.BeginTransaction();
            try
            {
                // Foreign keys OFF pehle
                var fk = con.CreateCommand();
                fk.CommandText = "PRAGMA foreign_keys = OFF";
                fk.ExecuteNonQuery();

                var cmd1 = con.CreateCommand();
                cmd1.CommandText = "DELETE FROM styles WHERE customer_id=@id";
                cmd1.Parameters.AddWithValue("@id", id);
                cmd1.ExecuteNonQuery();

                var cmd2 = con.CreateCommand();
                cmd2.CommandText = "DELETE FROM measurements WHERE customer_id=@id";
                cmd2.Parameters.AddWithValue("@id", id);
                cmd2.ExecuteNonQuery();

                var cmd3 = con.CreateCommand();
                cmd3.CommandText = "DELETE FROM customer WHERE id=@id";
                cmd3.Parameters.AddWithValue("@id", id);
                cmd3.ExecuteNonQuery();

                transaction.Commit();

                // Foreign keys wapis ON
                var fk2 = con.CreateCommand();
                fk2.CommandText = "PRAGMA foreign_keys = ON";
                fk2.ExecuteNonQuery();
            }
            catch { transaction.Rollback(); throw; }
        }

        public static void UpdateCustomerStatus(int id, string status)
        {
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = "UPDATE customer SET status=@status WHERE id=@id";
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static int GetCustomerCountByStatus(string status)
        {
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM customer WHERE status=@status";
            cmd.Parameters.AddWithValue("@status", status);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static double GetTotalIncome()
        {
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COALESCE(SUM(total), 0) FROM customer";
            return Convert.ToDouble(cmd.ExecuteScalar());
        }

        // ─── ORDERS ──────────────────────────────────────────────────

        public static int GetOrdersCount()
        {
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM orders";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public static List<OrderModel> GetAllOrders()
        {
            var list = new List<OrderModel>();
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                SELECT o.id, o.customer_id, o.order_date, o.delivery_date, o.suits,
                       o.total, o.received, o.balance, o.notes,
                       o.lambai, o.bazu, o.tera, o.gala, o.chati, o.kamar,
                       o.shalwar, o.poncha, o.pajama, o.ghera, o.collar, o.silai,
                       o.front_pocket, o.shalwar_pocket, o.button,
                       COALESCE(o.name,'نامعلوم'), COALESCE(o.phone,'')
                FROM orders o ORDER BY o.id DESC";

            var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new OrderModel
                {
                    Id = reader.GetInt32(0),
                    OrderDate = reader.IsDBNull(2) ? "" : reader.GetString(2),
                    DeliveryDate = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Suits = reader.IsDBNull(4) ? 0 : reader.GetInt32(4),
                    Total = reader.IsDBNull(5) ? 0 : reader.GetDouble(5),
                    Received = reader.IsDBNull(6) ? 0 : reader.GetDouble(6),
                    Balance = reader.IsDBNull(7) ? 0 : reader.GetDouble(7),
                    Notes = reader.IsDBNull(8) ? "" : reader.GetString(8),
                    Lambai = reader.IsDBNull(9) ? "" : reader.GetString(9),
                    Bazu = reader.IsDBNull(10) ? "" : reader.GetString(10),
                    Tera = reader.IsDBNull(11) ? "" : reader.GetString(11),
                    Gala = reader.IsDBNull(12) ? "" : reader.GetString(12),
                    Chati = reader.IsDBNull(13) ? "" : reader.GetString(13),
                    Kamar = reader.IsDBNull(14) ? "" : reader.GetString(14),
                    Shalwar = reader.IsDBNull(15) ? "" : reader.GetString(15),
                    Poncha = reader.IsDBNull(16) ? "" : reader.GetString(16),
                    Pajama = reader.IsDBNull(17) ? "" : reader.GetString(17),
                    Ghera = reader.IsDBNull(18) ? "" : reader.GetString(18),
                    Collar = reader.IsDBNull(19) ? "" : reader.GetString(19),
                    Silai = reader.IsDBNull(20) ? "" : reader.GetString(20),
                    FrontPocket = reader.IsDBNull(21) ? "" : reader.GetString(21),
                    ShalwarPocket = reader.IsDBNull(22) ? "" : reader.GetString(22),
                    Button = reader.IsDBNull(23) ? "" : reader.GetString(23),
                    CustomerName = reader.IsDBNull(24) ? "" : reader.GetString(24),
                    Phone = reader.IsDBNull(25) ? "" : reader.GetString(25),
                });
            }
            return list;
        }

        public static void DeleteOrder(int id)
        {
            using var con = GetConnection();
            var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM orders WHERE id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ✅ FIXED: Foreign key OFF karo pehle, phir insert + delete
        public static void CompleteOrder(CustomerModel c)
        {
            using var con = GetConnection();

            // ⚠️ Foreign keys band karo — warna customer delete fail hoga
            var fk = con.CreateCommand();
            fk.CommandText = "PRAGMA foreign_keys = OFF";
            fk.ExecuteNonQuery();

            using var transaction = con.BeginTransaction();
            try
            {
                // Step 1: Orders table mein insert karo
                var cmd = con.CreateCommand();
                cmd.CommandText = @"INSERT INTO orders
                    (customer_id, order_date, delivery_date, suits, total, received, balance,
                     status, notes, name, phone,
                     lambai, bazu, tera, gala, chati, kamar, shalwar, poncha, pajama,
                     ghera, collar, silai, front_pocket, shalwar_pocket, button)
                    VALUES
                    (@cid, @odate, @ddate, @suits, @total, @received, @balance,
                     'Completed', @notes, @name, @phone,
                     @lambai, @bazu, @tera, @gala, @chati, @kamar, @shalwar, @poncha, @pajama,
                     @ghera, @collar, @silai, @pocket, @shalwarpocket, @button)";

                cmd.Parameters.AddWithValue("@cid", c.Id);
                cmd.Parameters.AddWithValue("@odate", c.BookingDate);
                cmd.Parameters.AddWithValue("@ddate", c.ReturnDate);
                cmd.Parameters.AddWithValue("@suits", c.Suits);
                cmd.Parameters.AddWithValue("@total", c.Total);
                cmd.Parameters.AddWithValue("@received", c.Received);
                cmd.Parameters.AddWithValue("@balance", c.Balance);
                cmd.Parameters.AddWithValue("@notes", c.Note);
                cmd.Parameters.AddWithValue("@name", c.Name);
                cmd.Parameters.AddWithValue("@phone", c.Phone);
                cmd.Parameters.AddWithValue("@lambai", c.Lambai);
                cmd.Parameters.AddWithValue("@bazu", c.Bazu);
                cmd.Parameters.AddWithValue("@tera", c.Tera);
                cmd.Parameters.AddWithValue("@gala", c.Gala);
                cmd.Parameters.AddWithValue("@chati", c.Chati);
                cmd.Parameters.AddWithValue("@kamar", c.Kamar);
                cmd.Parameters.AddWithValue("@shalwar", c.Shalwar);
                cmd.Parameters.AddWithValue("@poncha", c.Poncha);
                cmd.Parameters.AddWithValue("@pajama", c.Pajama);
                cmd.Parameters.AddWithValue("@ghera", c.Ghera);
                cmd.Parameters.AddWithValue("@collar", c.Collar);
                cmd.Parameters.AddWithValue("@silai", c.Silai);
                cmd.Parameters.AddWithValue("@pocket", c.FrontPocket);
                cmd.Parameters.AddWithValue("@shalwarpocket", c.ShalwarPocket);
                cmd.Parameters.AddWithValue("@button", c.Button);
                cmd.ExecuteNonQuery();

                // Step 2: Customer se related styles delete karo
                var del1 = con.CreateCommand();
                del1.CommandText = "DELETE FROM styles WHERE customer_id = @id";
                del1.Parameters.AddWithValue("@id", c.Id);
                del1.ExecuteNonQuery();

                // Step 3: Measurements delete karo
                var del2 = con.CreateCommand();
                del2.CommandText = "DELETE FROM measurements WHERE customer_id = @id";
                del2.Parameters.AddWithValue("@id", c.Id);
                del2.ExecuteNonQuery();

                // Step 4: Customer delete karo
                var del3 = con.CreateCommand();
                del3.CommandText = "DELETE FROM customer WHERE id = @id";
                del3.Parameters.AddWithValue("@id", c.Id);
                del3.ExecuteNonQuery();

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
            finally
            {
                // Foreign keys wapis ON
                var fk2 = con.CreateCommand();
                fk2.CommandText = "PRAGMA foreign_keys = ON";
                fk2.ExecuteNonQuery();
            }
        }
    }

    // ─── MODELS ──────────────────────────────────────────────────────

    public class CustomerModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Phone { get; set; } = "";
        public string BookingDate { get; set; } = "";
        public string ReturnDate { get; set; } = "";
        public int Suits { get; set; }
        public double Total { get; set; }
        public double Received { get; set; }
        public double Balance { get; set; }
        public string Lambai { get; set; } = "";
        public string Bazu { get; set; } = "";
        public string Tera { get; set; } = "";
        public string Gala { get; set; } = "";
        public string Chati { get; set; } = "";
        public string Kamar { get; set; } = "";
        public string Shalwar { get; set; } = "";
        public string Poncha { get; set; } = "";
        public string Pajama { get; set; } = "";
        public string Ghera { get; set; } = "";
        public string Collar { get; set; } = "";
        public string Silai { get; set; } = "";
        public string FrontPocket { get; set; } = "";
        public string ShalwarPocket { get; set; } = "";
        public string Button { get; set; } = "";
        public string Note { get; set; } = "";
        public string Status { get; set; } = "pending";
    }

    public class OrderModel
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public string Phone { get; set; } = "";
        public string OrderDate { get; set; } = "";
        public string DeliveryDate { get; set; } = "";
        public int Suits { get; set; }
        public double Total { get; set; }
        public double Received { get; set; }
        public double Balance { get; set; }
        public string Notes { get; set; } = "";
        public string Lambai { get; set; } = "";
        public string Bazu { get; set; } = "";
        public string Tera { get; set; } = "";
        public string Gala { get; set; } = "";
        public string Chati { get; set; } = "";
        public string Kamar { get; set; } = "";
        public string Shalwar { get; set; } = "";
        public string Poncha { get; set; } = "";
        public string Pajama { get; set; } = "";
        public string Ghera { get; set; } = "";
        public string Collar { get; set; } = "";
        public string Silai { get; set; } = "";
        public string FrontPocket { get; set; } = "";
        public string ShalwarPocket { get; set; } = "";
        public string Button { get; set; } = "";
    }
}