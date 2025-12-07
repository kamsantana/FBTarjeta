using System;
using System.ComponentModel.DataAnnotations;

namespace FBTarjeta.Models
{
	public class TarjetaCredito
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "El titular es requerido")]
		[StringLength(100, ErrorMessage = "El titular no puede exceder 100 caracteres")]
		public string Titular { get; set; } = string.Empty;

		[Required(ErrorMessage = "El número de tarjeta es requerido")]
		[StringLength(16, MinimumLength = 16, ErrorMessage = "El número de tarjeta debe tener 16 dígitos")]
		[RegularExpression(@"^\d{16}$", ErrorMessage = "Solo se permiten dígitos numéricos")]
		public string NumeroTarjeta { get; set; } = string.Empty;

		[Required(ErrorMessage = "La fecha de expiración es requerida")]
		[StringLength(5, MinimumLength = 5, ErrorMessage = "Formato debe ser MM/YY")]
		[RegularExpression(@"^(0[1-9]|1[0-2])\/[0-9]{2}$",
			ErrorMessage = "Formato debe ser MM/YY (ej: 12/25)")]
		public string FechaExpiracion { get; set; } = string.Empty;

		[Required(ErrorMessage = "El CVV es requerido")]
		[StringLength(3, MinimumLength = 3, ErrorMessage = "El CVV debe tener 3 dígitos")]
		[RegularExpression(@"^[0-9]{3}$", ErrorMessage = "CVV debe ser 3 dígitos numéricos")]
		public string CVV { get; set; } = string.Empty;
	}
}