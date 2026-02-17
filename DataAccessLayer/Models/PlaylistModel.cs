namespace DataAccessLayer.Models;
public class PlaylistModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    public ICollection<PlaylistSongModel> PlaylistSongs { get; set; }
    public string PictureUrl { get; set; } 

}