using Microsoft.AspNetCore.Mvc;
using TodoListMVC.Data;
using TodoListMVC.Models;

namespace TodoListMVC.Controllers
{
    /// <summary>
    /// Controller quản lý các chức năng CRUD của công việc (TodoList)
    /// Tuân thủ mô hình MVC: Controller nhận request, gọi Model (Repository), trả View
    /// </summary>
    public class CongViecController : Controller
    {
        // ===================== INDEX - Xem danh sách =====================
        [HttpGet]
        public IActionResult Index()
        {
            var danhSach = CongViecRepository.GetAll();
            return View(danhSach);
        }

        // ===================== DETAILS - Xem chi tiết =====================
        [HttpGet]
        public IActionResult Details(int id)
        {
            var congViec = CongViecRepository.GetById(id);
            if (congViec == null)
            {
                TempData["Error"] = $"Không tìm thấy công việc có mã {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(congViec);
        }

        // ===================== CREATE - Thêm mới =====================
        [HttpGet]
        public IActionResult Create()
        {
            // Gợi ý mã tiếp theo
            ViewBag.NextId = CongViecRepository.GetNextId();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CongViec congViec)
        {
            if (CongViecRepository.Exists(congViec.MaCongViec))
            {
                ModelState.AddModelError("MaCongViec", "Mã công việc đã tồn tại, vui lòng chọn mã khác.");
            }

            if (ModelState.IsValid)
            {
                CongViecRepository.Add(congViec);
                TempData["Success"] = $"Thêm công việc \"{congViec.TenCongViec}\" thành công!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.NextId = CongViecRepository.GetNextId();
            return View(congViec);
        }

        // ===================== EDIT - Sửa công việc =====================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var congViec = CongViecRepository.GetById(id);
            if (congViec == null)
            {
                TempData["Error"] = $"Không tìm thấy công việc có mã {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(congViec);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CongViec congViec)
        {
            if (id != congViec.MaCongViec)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                bool updated = CongViecRepository.Update(congViec);
                if (!updated)
                {
                    TempData["Error"] = "Không tìm thấy công việc để cập nhật.";
                    return RedirectToAction(nameof(Index));
                }
                TempData["Success"] = $"Cập nhật công việc \"{congViec.TenCongViec}\" thành công!";
                return RedirectToAction(nameof(Index));
            }
            return View(congViec);
        }

        // ===================== DELETE - Xóa công việc =====================
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var congViec = CongViecRepository.GetById(id);
            if (congViec == null)
            {
                TempData["Error"] = $"Không tìm thấy công việc có mã {id}.";
                return RedirectToAction(nameof(Index));
            }
            return View(congViec);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var congViec = CongViecRepository.GetById(id);
            if (congViec != null)
            {
                CongViecRepository.Delete(id);
                TempData["Success"] = $"Đã xóa công việc \"{congViec.TenCongViec}\" thành công!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
