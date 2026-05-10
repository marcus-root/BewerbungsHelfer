using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BewerbungsHelfer.Models
{
    public class Bewerbung
    {
        [Key]
        public int BewerbungId { get; set; }
        public virtual Unternehmen Unternehmen {  get; set; }
        [DisplayName("Beworben am")]
        [DataType(DataType.Date)]
        public DateOnly? BeworbenAm {  get; set; }
        [DisplayName("Antwort erhalten am")]
        [DataType(DataType.Date)]
        public DateOnly? AntwortErhaltenAm { get; set; }
        public bool Absage {  get; set; }
        public String? Notizen {  get; set; }
    }
}
