using System.ComponentModel.DataAnnotations;

namespace BewerbungsHelfer.Models
{
    public class Ansprechpartner
    {
        [Key]
        public int AnsprechpartnerId { get; set; }
        public String Vorname { get; set; }
        public String Nachname { get; set; }
        public String EMail { get; set; }
    }
}
