using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BewerbungsHelfer.Models
{
    public class Unternehmen
    {
        [Key]
        public int UnternehmenId { get; set; }
        [DisplayName("Name Der Firma")]
        public String Name { get; set; }
        public List<int>? AnsprechpartnerId { get; set; }
        public virtual List<Ansprechpartner>? Ansprechpartner {  get; set; }
        public String Straße { get; set; }
        public String Hausnummer { get; set; }
        public String PLZ { get; set; }
        public String Ort { get; set; }
        public String Homepage { get; set; }
        public String Anzeige {  get; set; }
    }
}
