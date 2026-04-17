using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SistemaBlazor.Models
{
    public class Participant
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Campo Nome é obrigatório")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório")]
        [EmailAddress(ErrorMessage = "E-mail inválido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Campo data de registro é obrigatório")]
        [Range(typeof(DateTime), "1/1/1900","1/1/2100",ErrorMessage = "Data fora do invertalo permitido")]
        public DateTime DateRegistration { get; set; }
        [JsonIgnore]
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
