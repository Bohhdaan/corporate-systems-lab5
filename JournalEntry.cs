public class JournalEntry
{
    public string CollectionName { get; }
    public string ChangeInfo { get; }
    public string StudentData { get; }

    public JournalEntry(
        string collectionName,
        string changeInfo,
        string studentData
    )
    {
        CollectionName = collectionName;
        ChangeInfo = changeInfo;
        StudentData = studentData;
    }

    public override string ToString()
    {
        return $"Collection: {CollectionName} | " +
               $"Change: {ChangeInfo} | " +
               $"Student: {StudentData}";
    }
}
