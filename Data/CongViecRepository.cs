using TodoListMVC.Models;

namespace TodoListMVC.Data
{
    /// <summary>
    /// Lớp lưu trữ dữ liệu công việc tạm thời trong bộ nhớ (thay thế database)
    /// </summary>
    public static class CongViecRepository
    {
        private static List<CongViec> _danhSach = new List<CongViec>
        {
            new CongViec { MaCongViec = 1, TenCongViec = "Đi chợ", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 2, TenCongViec = "Chơi thể thao", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 3, TenCongViec = "Chơi game", TrangThaiHoanThanh = false },
            new CongViec { MaCongViec = 4, TenCongViec = "Học bài", TrangThaiHoanThanh = false },
        };

        public static List<CongViec> GetAll() => _danhSach.ToList();

        public static CongViec? GetById(int id) =>
            _danhSach.FirstOrDefault(x => x.MaCongViec == id);

        public static void Add(CongViec congViec)
        {
            _danhSach.Add(congViec);
        }

        public static bool Update(CongViec congViec)
        {
            var item = _danhSach.FirstOrDefault(x => x.MaCongViec == congViec.MaCongViec);
            if (item == null) return false;
            item.TenCongViec = congViec.TenCongViec;
            item.TrangThaiHoanThanh = congViec.TrangThaiHoanThanh;
            return true;
        }

        public static bool Delete(int id)
        {
            var item = _danhSach.FirstOrDefault(x => x.MaCongViec == id);
            if (item == null) return false;
            _danhSach.Remove(item);
            return true;
        }

        public static bool Exists(int id) =>
            _danhSach.Any(x => x.MaCongViec == id);

        public static int GetNextId() =>
            _danhSach.Count == 0 ? 1 : _danhSach.Max(x => x.MaCongViec) + 1;
    }
}
