using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SistemaBlazor.Models
{
    public class Event
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo título é obrigatório!")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Campo Descrição é obrigatório!")]
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Informe a data é obrigatório")]
        public DateTime Datetime { get; set; }
        [Required(ErrorMessage = "Campo Local é obrigatório")]
        public string Location { get; set; } = string.Empty;
        [Required(ErrorMessage = "Campo capacidade maxima é obrigatório")]
        public int Maximum_Capacity { get; set; }
        [JsonIgnore]
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
