using System.ComponentModel;
using System.ComponentModel.DataAnnotations;  
 namespace DataAccessLayer.Models
   {
      
   public class SongModel
      {
         [Key]
         public int Id { get; set; }

         [Required]
         public string SongName { get; set; }

         [Required]
         public string Artist { get; set; }

         public string Genre { get; set; }

         public string Mood { get; set; }

         [Required]
         public string YouTubeLink { get; set; }

         [DefaultValue(0)]
         public int LikeCount { get; set; } = 0;
      }
   }