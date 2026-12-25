static class TimetableFile
{
    // Все верные пары из файла в том же порядке.
    // Заголовок, пустые и неверные строки пропускаются.
    // Если файла нет или он пустой, возвращается пустой список.
    public static List<Lesson> Load(string path)
    {
        List<Lesson> lessons = new List<Lesson>();
        if (!File.Exists(path))
            return lessons;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)             // с индекса 1: строка 0 — заголовок
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;                                  // пустая строка

            Lesson? lesson = LessonParser.ParseLine(lines[i]);
            if (lesson != null)
                lessons.Add(lesson);
        }

        return lessons;
    }

    // Номера строк с ошибками. Строки нумеруются с 1, заголовок — строка 1.
    // Пустые строки ошибкой не считаются, но в нумерации участвуют.
    // Если файла нет, возвращается пустой список.
    public static List<int> BadLines(string path)
    {
        List<int> bad = new List<int>();
        if (!File.Exists(path))
            return bad;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)             // заголовок (индекс 0) пропускаем
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;                                  // пустая строка — не ошибка

            if (LessonParser.ParseLine(lines[i]) == null)
                bad.Add(i + 1);                            // индекс 1 — это строка 2 в редакторе
        }

        return bad;
    }
}