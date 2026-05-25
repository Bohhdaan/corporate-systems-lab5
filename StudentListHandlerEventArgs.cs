public class StudentListHandlerEventArgs : System.EventArgs
{
    public string CollectionName { get; }

    public string ChangeInfo { get; }

    public Student? ChangedStudent { get; }

    public StudentListHandlerEventArgs(
        string collectionName,
        string changeInfo,
        Student? changedStudent
    )
    {
        CollectionName = collectionName;
        ChangeInfo = changeInfo;
        ChangedStudent = changedStudent;
    }

    public override string ToString()
    {
        return $"Collection: {CollectionName}, " +
               $"Change: {ChangeInfo}, " +
               $"Student: {ChangedStudent?.ToShortString() ?? "null"}";
    }
}