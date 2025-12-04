using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Notesbin.Models;

[Table("notes")]
public class Note
{
    [Column("id")]
    public int Id { get; set; }
    [Column("title")]
    public required string Title { get; set; }
    [Column("body")]
    [DataType(DataType.Text)]
    public required string Body { get; set; }
    [Column("start_at")]
    public required DateTime StartAt { get; set; }
    [Column("end_at")]
    public DateTime? EndAt { get; set; }
}
