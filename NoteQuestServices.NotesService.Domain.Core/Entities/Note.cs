namespace NoteQuestServices.NotesService.Domain.Core.Entities;

public class Note
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Author { get; set; }
    public string RelatedSubject { get; set; }
    public string FileName { get; set; }
//    public string Content { get; set; }
    public string FileType { get; set; }
    public string FileLocation { get; set; }
    
}