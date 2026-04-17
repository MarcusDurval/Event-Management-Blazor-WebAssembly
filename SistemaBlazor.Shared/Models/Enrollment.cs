using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SistemaBlazor.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Informe identificador do evento")]
        public int EventId { get; set; }
        [Required(ErrorMessage = "Informe identificador do participante")]
        public int ParticipantId { get; set; }
        [Required(ErrorMessage = "Informe registro da inscrição")]
        [Range(typeof(DateTime), "1/1/1900","1/1/2100",ErrorMessage = "Data fora do intervalo permitido ")]
        public DateTime RegistrationDate { get; set; }
        [Required(ErrorMessage = "Informe status da inscrição")]
        public string Status { get; set; } = string.Empty;

        public Event Events { get; set; }
        [JsonIgnore]
       
        public Participant Participants { get; set; }
    }
}
