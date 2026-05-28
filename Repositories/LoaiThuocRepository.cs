using MySql.Data.MySqlClient;
using TraCuuBenhNhan.Helpers;
using TraCuuBenhNhan.Models;
using System.Windows;

namespace TraCuuBenhNhan.Repositories
{
    public class LoaiThuocRepository
    {
        private readonly DBHelper db = new DBHelper();

        public List<LoaiThuoc> GetAll()
        {
            var ds = new List<LoaiThuoc>();

            try
            {
                using var conn = db.GetConnection();
                conn.Open();

                using var cmd = new MySqlCommand("SELECT * FROM LOAITHUOC", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ds.Add(new LoaiThuoc
                    {
                        MaLoaiThuoc = reader.GetString("MaLoaiThuoc"),
                        TenLoaiThuoc = reader.GetString("TenLoaiThuoc"),
                        MaDonViTinh = reader.GetString("MaDonViTinh"),
                        MaCachDung = reader.GetString("MaCachDung"),
                        SoLuongTon = reader.GetInt32("SoLuongTon")
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách thuốc: " + ex.Message);
            }

            return ds;
        }
    }
}