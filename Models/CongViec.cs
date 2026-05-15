using System.ComponentModel.DataAnnotations;

namespace TodoListMVC.Models
{
    public class CongViec
    {
        [Required(ErrorMessage = "Mã công việc không được để trống")]
        [Display(Name = "Mã công việc")]
        public int MaCongViec { get; set; }

        [Required(ErrorMessage = "Tên công việc không được để trống")]
        [Display(Name = "Tên công việc")]
        [StringLength(200, ErrorMessage = "Tên công việc không vượt quá 200 ký tự")]
        public string TenCongViec { get; set; } = string.Empty;

        [Display(Name = "Trạng thái hoàn thành")]
        public bool TrangThaiHoanThanh { get; set; }
    }
}
