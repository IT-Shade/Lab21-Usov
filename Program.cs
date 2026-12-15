bool InsertTaskSafe(List<string> tasks, int index, string title)
{
    if (index < 0 || index > tasks.Count)
    {
        return false;
    }

    tasks.Insert(index, title);
    return true;
}

void PrintTasks(List<string> tasks)
{
    if (tasks.Count == 0)
    {
        Console.WriteLine("Список пуст");
        return;
    }

    for (int i = 0; i < tasks.Count; i++)
    {
        Console.WriteLine($"{i}: {tasks[i]}");
    }
}

bool RemoveTaskAtSafe(List<string> tasks, int index)
{
    if (index < 0 || index >= tasks.Count)
    {
        return false;
    }

    tasks.RemoveAt(index);
    return true;
}

Console.Write("Сколько задач добавить сначала: ");

int count = Convert.ToInt32(Console.ReadLine());

List<string> tasks = new List<string>();

for (int i = 0; i < count; i++)
{
    Console.Write($"Задача {i + 1}: ");
    string title = Console.ReadLine() ?? "";
    tasks.Add(title);
}

PrintTasks(tasks);

Console.Write("Новая задача для добавления в конец: ");

string newTask = Console.ReadLine() ?? "";
tasks.Add(newTask);
Console.WriteLine("Задача добавлена");

Console.Write("Задача для вставки: ");

string insertTask = Console.ReadLine() ?? "";
Console.Write("Индекс вставки: ");

int insertIndex = Convert.ToInt32(Console.ReadLine());

if (InsertTaskSafe(tasks, insertIndex, insertTask))
{
    Console.WriteLine("Задача вставлена");
}
else
{
    Console.WriteLine("Недопустимый индекс вставки");
}

Console.Write("Название для удаления: ");

string removeTask = Console.ReadLine() ?? "";

if (tasks.Remove(removeTask))
{
    Console.WriteLine("Первое совпадение удалено");
}
else
{
    Console.WriteLine("Задача не найдена");
}

Console.Write("Индекс для удаления: ");

int removeIndex = Convert.ToInt32(Console.ReadLine());

if (RemoveTaskAtSafe(tasks, removeIndex))
{
    Console.WriteLine("Задача по индексу удалена");
}
else
{
    Console.WriteLine("Недопустимый индекс удаления");
}

Console.Write("Название для поиска: ");

string searchTask = Console.ReadLine() ?? "";

int foundIndex = tasks.IndexOf(searchTask);

if (foundIndex >= 0)
{
    Console.WriteLine($"Первый индекс: {foundIndex}");
}
else
{
    Console.WriteLine("Задача не найдена");
}

Console.WriteLine(">>> Итоговый список дел <<<");
Console.WriteLine();
Console.WriteLine($"Количество задач: {tasks.Count}");
PrintTasks(tasks);

List<string> test = new List<string>();

Console.WriteLine(InsertTaskSafe(test, 0, "Код"));
Console.WriteLine(InsertTaskSafe(test, test.Count, "Тест"));
Console.WriteLine(InsertTaskSafe(test, -1, "Ошибка"));
Console.WriteLine(InsertTaskSafe(test, test.Count + 1, "Ошибка"));
Console.WriteLine(RemoveTaskAtSafe(test, test.Count));
Console.WriteLine(RemoveTaskAtSafe(test, -1));
Console.WriteLine(RemoveTaskAtSafe(test, 0));
Console.WriteLine(RemoveTaskAtSafe(test, 0));
Console.WriteLine(RemoveTaskAtSafe(test, 0));
PrintTasks(test);