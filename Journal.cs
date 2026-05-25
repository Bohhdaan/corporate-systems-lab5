using System.Collections.Generic;

public class Journal
{
    private List<JournalEntry> entries;

    public Journal()
    {
        entries = new List<JournalEntry>();
    }

    // обробник події StudentCountChanged
    public void OnStudentCountChanged(object source, StudentListHandlerEventArgs args)
    {
        entries.Add(new JournalEntry(
            args.CollectionName,
            args.ChangeInfo,
            args.ChangedStudent?.ToShortString() ?? "null"
        ));
    }

    // обробник події StudentReferenceChanged
    public void OnStudentReferenceChanged(object source, StudentListHandlerEventArgs args)
    {
        entries.Add(new JournalEntry(
            args.CollectionName,
            args.ChangeInfo,
            args.ChangedStudent?.ToShortString() ?? "null"
        ));
    }

    public override string ToString()
    {
        string result = "";
        foreach (JournalEntry entry in entries)
            result += entry.ToString() + "\n";
        return result;
    }
}
