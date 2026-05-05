    using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DAO
{
    /// <summary>
    /// Singleton cung cấp kết nối DB và các hàm thao tác dùng chung cho toàn bộ lớp DAO.
    /// Thread-safe với double-check locking.
    /// </summary>
    public class DataProvider
    {
        // ── Singleton ─────────────────────────────────────────────────────────
        private static DataProvider _instance;
        private static readonly object _lock = new object();

        public static DataProvider Instance
        {
            get
            {
                if (_instance == null)
                    lock (_lock)
                        if (_instance == null)
                            _instance = new DataProvider();
                return _instance;
            }
        }

        private DataProvider() { }   // constructor private

        // ── Connection String ─────────────────────────────────────────────────
        // ✏️ Chỉnh Server= và thông tin xác thực cho phù hợp môi trường của bạn.
        private readonly string _connectionString = @"Data Source=.;Initial Catalog=CuaHangCoffe;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        public string ConnectionString => _connectionString;

        // ── ExecuteQuery – trả về DataTable ──────────────────────────────────
        /// <summary>Thực thi câu SELECT và trả về DataTable.</summary>
        public DataTable ExecuteQuery(
            string sql,
            SqlParameter[] parameters = null,
            CommandType cmdType = CommandType.Text)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn) { CommandType = cmdType })
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                using (var adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(dt);
            }
            return dt;
        }

        // ── ExecuteNonQuery – trả về số hàng bị ảnh hưởng ───────────────────
        /// <summary>
        /// Thực thi INSERT / UPDATE / DELETE đơn giản (không dùng Transaction).
        /// Khi cần Transaction, tự quản lý SqlConnection trong lớp DAO cụ thể.
        /// </summary>
        public int ExecuteNonQuery(
            string sql,
            SqlParameter[] parameters = null,
            CommandType cmdType = CommandType.Text)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn) { CommandType = cmdType })
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // ── ExecuteScalar – trả về giá trị đơn ───────────────────────────────
        public object ExecuteScalar(
            string sql,
            SqlParameter[] parameters = null,
            CommandType cmdType = CommandType.Text)
        {
            using (var conn = new SqlConnection(_connectionString))
            using (var cmd = new SqlCommand(sql, conn) { CommandType = cmdType })
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
        
    }
}