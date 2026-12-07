using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace A4_SongsMVC_MIST450.Models
{
    public class Song
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Artist { get; set; }
        [DisplayName("Release Year")]
        public int ReleaseYear { get; set; }
        public string Genre { get; set; }
        
        public int Length { get; set; }
        [NotMapped]
        [Display(Name = "Length")]
        public TimeSpan Duration
        {
            get { return TimeSpan.FromSeconds(Length); }
        }



    }
}
