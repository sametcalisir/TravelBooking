using System.ComponentModel.DataAnnotations;

namespace TatilRezervasyon.Models
{
    public class UserRegisterViewModel
    {
		[Required(ErrorMessage = "Lütfen adınızı giriniz.")]
		public string Name { get; set; }

		[Required(ErrorMessage = "Lütfen soyadınızı giriniz.")]
		public string SurName { get; set; }

		[Required(ErrorMessage = "Lütfen kullanıcı adınızı giriniz.")]
		public string UserName { get; set; }

		[Required(ErrorMessage = "Lütfen mail adresinizi giriniz.")]
		public string Mail { get; set; }

		[Required(ErrorMessage = "Lütfen şifre giriniz.")]
		public string Password { get; set; }

		[Required(ErrorMessage = "Lütfen şifre tekrar giriniz.")]
		[Compare("Password", ErrorMessage = "Şifreler eşleşmiyor.")]
		public string ConfirmPassword { get; set; }
	}
}
