namespace backend.Models
{
    public enum ArchiveStatus
    {
        Pending, // just created
        Running, // started working 
        Done, // finished working
        Error // error occured
    }
}