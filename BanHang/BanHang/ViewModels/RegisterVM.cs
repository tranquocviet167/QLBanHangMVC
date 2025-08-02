using System.ComponentModel.DataAnnotations;

namespace BanHang.ViewModels
{
    public class RegisterVM
    {
        [Display(Name ="Tên đăng nhập")]
        [Required(ErrorMessage = "*")]
        [MaxLength(20,ErrorMessage ="Tối đa 20 kí tự")]
        public string MaKh { get; set; }



        [Display(Name ="Mật khẩu")]
        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]

        public string MatKhau { get; set; }



        [Display(Name ="Họ tên")]
        
        [MaxLength(50,ErrorMessage ="Tối đa 50 kí tự")]
        public string HoTen { get; set; }



        public bool GioiTinh { get; set; } = true;


        [Display(Name ="Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }
        [MaxLength(60, ErrorMessage = "Tối đa 60 kí tự")]

        [Display(Name = "Địa chỉ")]
        public string DiaChi { get; set; }
        [MaxLength(24, ErrorMessage = "Tối đa 24 kí tự")]
        [RegularExpression(@"0[93875]\d{8}",ErrorMessage ="Chưa đúng định dạng SĐT Việt Nam !")]

        [Display(Name = "Điện thoại")]
        public string DienThoai { get; set; }
        [EmailAddress(ErrorMessage ="Chưa đúng định dạng email")]


        public string Email { get; set; }

        public string? Hinh { get; set; }
    }
}
