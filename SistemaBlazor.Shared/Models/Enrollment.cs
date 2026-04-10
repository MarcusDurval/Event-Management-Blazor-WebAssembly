using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SistemaBlazor.Models
{
    public class Enrollment
    {
        public int Id { get; set; }
        public int EventId { get; set; }
        public int ParticipantId { get; set; }
        public DateTime RegistrationDate { get; set; }
        public string Status { get; set; } = string.Empty;

        
        public Event Events { get; set; }
        [JsonIgnore]
       
        public Participant Participants { get; set; }
    }
}
