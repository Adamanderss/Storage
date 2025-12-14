using System.ComponentModel.DataAnnotations;

namespace Storage.Models
{
	public class Product
	{
		public int Id { get; set; }

		[Required(ErrorMessage = "Namn är obligatoriskt")]
		public string Name { get; set; }

		[Range(0.01, 100000,
		   ErrorMessage = "Priset måste vara mellan 0,01 och 100 000")]
		public int Price { get; set; }

		[DataType(DataType.Date)]
		public DateTime OrderDate{ get; set; }

		public string Category { get; set; }

		public string Shelf { get; set; }

		public int Count { get; set; }

		public string Description { get; set; }
	}
}
