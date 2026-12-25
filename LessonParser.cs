static class LessonParser
{
    // Пара из одной строки файла: день;пара;предмет;аудитория.
    // Строка верная, если в ней ровно 4 поля, день и пара — целые числа от 1 до 6,
    // а предмет не пустой. Пробелы в начале и в конце полей убираются.
    // Если строка неверная, возвращает null.
    public static Lesson? ParseLine(string line)
    {
        if (line == null)
            return null;

        string[] parts = line.Split(';');
        if (parts.Length != 4)
            return null;                                   // не 4 поля

        string dayText = parts[0].Trim();
        string pairText = parts[1].Trim();
        string subject = parts[2].Trim();
        string room = parts[3].Trim();

        int day;
        if (!int.TryParse(dayText, out day))
            return null;                                   // день не число
        if (day < 1 || day > 6)
            return null;                                   // день вне диапазона

        int pair;
        if (!int.TryParse(pairText, out pair))
            return null;                                   // пара не число
        if (pair < 1 || pair > 6)
            return null;                                   // пара вне диапазона

        if (subject == "")
            return null;                                   // пустой предмет

        return new Lesson(day, pair, subject, room);
    }
}