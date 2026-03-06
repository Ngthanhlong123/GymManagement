using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VNPAY;
using VNPAY.Models.Enums;
using VNPAY.Models;
using GymManagement.Models;
using GymManagement.Data;
using VNPAY.Models.Exceptions;

namespace GymManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VnpayController : ControllerBase
    {
        private readonly IVnpayClient _vnpayClient;
        private readonly AppDbContext _context;

        public VnpayController(IVnpayClient vnpayClient, AppDbContext context)
        {
            _vnpayClient = vnpayClient;
            _context = context;
        }

        [HttpGet("create-payment")]
        public  IActionResult CreatePayment(int idGoiTap)
        {
            var goiTap =  _context.GoiTaps.FirstOrDefault(x => x.IdGoiTap == idGoiTap);
            if (goiTap == null)
                return BadRequest("Gói tập không tồn tại");

            var thanhtoan = new ThanhToan
            {
                IdGoiTap = 1,
                IdHoiVien = 12,
                SoTien = goiTap.GiaTien,
                TrangThai = "DANG_THUC_HIEN",
                PhuongThuc = "VNPay",
                GhiChu = $"THANH TOAN GOI TAP {goiTap.TenGoi}",
                NgayTao = DateTime.UtcNow
            };

            _context.ThanhToans.Add(thanhtoan);
            _context.SaveChanges();

            var request = new VnpayPaymentRequest
            {
                Money = Convert.ToDouble(goiTap.GiaTien),
                Description = $"PAYMENT_{thanhtoan.IdThanhToan}",
                BankCode = BankCode.ANY,
                Language = DisplayLanguage.Vietnamese,
            };

            var paymentUrlInfor = _vnpayClient.CreatePaymentUrl(request);
            var paymentUrl = paymentUrlInfor.Url;

           

            return Ok(paymentUrl);
        }

        [HttpGet("ProceedAfterPayment")]
        public IActionResult ProceedAfterPayment()
        {
            try
            {
                var paymentResult = _vnpayClient.GetPaymentResult(this.Request);
                // Thực hiện hành động nếu thanh toán thành công tại đây. Ví dụ: Cập nhật trạng thái đơn hàng trong cơ sở dữ liệu.
                var description = paymentResult.Description;

                var idThanhToan = int.Parse(description.Replace("PAYMENT_", ""));
                var thanhtoan = _context.ThanhToans.FirstOrDefault(x => x.IdThanhToan == idThanhToan);
                if (thanhtoan == null)
                    return NotFound("Không tìm thấy giao dịch");

                var responseCode = Request.Query["vnp_ResponseCode"].ToString();
                if (responseCode == "00")
                {
                    thanhtoan.TrangThai = "THANH_CONG";
                }
                else
                {
                    thanhtoan.TrangThai = "THAT_BAI";
                }

                _context.SaveChanges();
                return Ok();
            }
            catch (VnpayException ex)  // Bắt lỗi liên quan đến VNPAY
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
