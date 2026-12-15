int CountTask(List<string> tasks, string title)
{
    int count = 0;

    for (int i = 0; i < tasks.Count; i++)
    {
        if (tasks[i] == title)
        {
            count++;
        }
    }

    return count;
}