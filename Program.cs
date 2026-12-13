using System;
using System.Collections.Generic;
using System.Text;

interface ISearchable
{
    bool Matches(string query);
}

interface IFilterable
{
    bool MeetsFilter(string filterName, string filterValue);
}

interface ISortable
{
    string GetSortKey(string field);
}

class Song : ISearchable, IFilterable, ISortable
{
    private static int nextId = 1;

    public int Id { get; private set; }
    public string Artist { get; set; }
    public string Name { get; set; }
    public int Year { get; set; }
    public string Genre { get; set; } = "—";

    public Song(string artist, string name, int year)
    {
        Id = nextId++;
        Artist = artist;
        Name = name;
        Year = year;
    }

    public virtual string TypeName
    {
        get { return "Песня"; }
    }

    public virtual string Extra1
    {
        get { return "—"; }
    }

    public virtual bool Matches(string query)
    {
        return Name.Contains(query, StringComparison.OrdinalIgnoreCase)
            || Artist.Contains(query, StringComparison.OrdinalIgnoreCase)
            || Genre.Contains(query, StringComparison.OrdinalIgnoreCase)
            || Extra1.Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    public virtual bool MeetsFilter(string filterName, string filterValue)
    {
        switch (filterName)
        {
            case "year>":
                int a;
                return int.TryParse(filterValue, out a) && Year > a;
            case "year<":
                int b;
                return int.TryParse(filterValue, out b) && Year < b;
            case "artist":
                return Artist.Equals(filterValue, StringComparison.OrdinalIgnoreCase);
            case "genre":
                return Genre.Equals(filterValue, StringComparison.OrdinalIgnoreCase);
            case "type":
                return TypeName.Equals(filterValue, StringComparison.OrdinalIgnoreCase);
            default:
                return false;
        }
    }

    public virtual string GetSortKey(string field)
    {
        switch (field)
        {
            case "year": return Year.ToString("D5");
            case "artist": return Artist;
            case "extra": return Extra1;
            case "genre": return Genre;
            default: return Name;
        }
    }
}

class AlbumSong : Song
{
    public string Album { get; set; }

    public AlbumSong(string artist, string name, int year, string album, string genre)
        : base(artist, name, year)
    {
        Album = album;
        Genre = genre;
    }

    public override string TypeName
    {
        get { return "Альбом"; }
    }

    public override string Extra1
    {
        get { return Album; }
    }
}

class SingleSong : Song
{
    public string Label { get; set; }

    public SingleSong(string artist, string name, int year, string label, string genre)
        : base(artist, name, year)
    {
        Label = label;
        Genre = genre;
    }

    public override string TypeName
    {
        get { return "Сингл"; }
    }

    public override string Extra1
    {
        get { return Label; }
    }
}

class Program
{
    static List<Song> songs = new List<Song>();

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        songs.Add(new Song("The Beatles", "Nowhere Man", 1965));
        songs.Add(new AlbumSong("The Beatles", "Michelle", 1965, "Rubber Soul", "Folk rock"));
        songs.Add(new AlbumSong("Pink Floyd", "Time", 1973, "The Dark Side of the Moon", "Prog rock"));
        songs.Add(new SingleSong("The Beatles", "Now and Then", 2023, "Apple Corps", "Soft rock"));
        songs.Add(new SingleSong("Queen", "Bohemian Rhapsody", 1975, "EMI", "Rock"));

        int choice = -1;
        while (choice != 0)
        {
            Console.WriteLine();
            Console.WriteLine("=== КОЛЛЕКЦИЯ ПЕСЕН ===");
            Console.WriteLine("1. Показать все");
            Console.WriteLine("2. Добавить");
            Console.WriteLine("3. Поиск");
            Console.WriteLine("4. Фильтр");
            Console.WriteLine("5. Сортировка");
            Console.WriteLine("0. Выход");
            Console.Write("Выберите действие:");

            if (!int.TryParse(Console.ReadLine(), out choice))
            {
                Console.WriteLine("Введите число");
                choice = -1;
                continue;
            }

            switch (choice)
            {
                case 1: PrintTable(songs); break;
                case 2: AddSong(); break;
                case 3: Search(); break;
                case 4: Filter(); break;
                case 5: Sort(); break;
                case 0: break;
                default: Console.WriteLine("Такого пункта меню нет"); break;
            }
        }
    }

    static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(s))
                return s.Trim();
            Console.WriteLine("Пустая строка");
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            int n;
            if (int.TryParse(Console.ReadLine(), out n) && n >= min && n <= max)
                return n;
            Console.WriteLine("Введите целое число от " + min + " до " + max);
        }
    }

    static string Cut(string s, int width)
    {
        if (s.Length <= width) return s.PadRight(width);
        return s.Substring(0, width - 1) + "…";
    }

    static void PrintTable(List<Song> list)
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Ничего не найдено");
            return;
        }

        string header = "ID".PadRight(4) + " | " + "Тип".PadRight(7) + " | " + "Исполнитель".PadRight(16)
            + " | " + "Название".PadRight(20) + " | " + "Год".PadRight(4)
            + " | " + "Альбом/Лейбл".PadRight(26) + " | " + "Жанр";
        Console.WriteLine(header);
        Console.WriteLine(new string('-', header.Length + 4));

        foreach (Song s in list)
        {
            Console.WriteLine(
                s.Id.ToString().PadRight(4) + " | " + Cut(s.TypeName, 7) + " | " + Cut(s.Artist, 16)
                + " | " + Cut(s.Name, 20) + " | " + s.Year.ToString().PadRight(4)
                + " | " + Cut(s.Extra1, 26) + " | " + s.Genre);
        }
    }

    static void AddSong()
    {
        Console.WriteLine("Тип объекта: 1 - Песня, 2 - Альбом, 3 - Сингл");
        int type = ReadInt("Ваш выбор: ", 1, 3);

        string artist = ReadString("Исполнитель: ");
        string name = ReadString("Название: ");
        int year = ReadInt("Год (1900-2100): ", 1900, 2100);

        Song song;
        if (type == 1)
        {
            song = new Song(artist, name, year);
            song.Genre = ReadString("Жанр: ");
        }
        else if (type == 2)
        {
            string album = ReadString("Альбом: ");
            string genre = ReadString("Жанр: ");
            song = new AlbumSong(artist, name, year, album, genre);
        }
        else
        {
            string label = ReadString("Лейбл: ");
            string genre = ReadString("Жанр: ");
            song = new SingleSong(artist, name, year, label, genre);
        }

        songs.Add(song);
        Console.WriteLine("Добавлено, ID: " + song.Id);
    }

    static void Search()
    {
        string query = ReadString("Запрос: ");
        List<Song> found = new List<Song>();

        foreach (Song s in songs)
        {
            if (s.Matches(query))
                found.Add(s);
        }

        PrintTable(found);
    }

    static void Filter()
    {
        Console.WriteLine("Критерий: 1 - год больше, 2 - год меньше, 3 - исполнитель, 4 - жанр, 5 - тип (Песня/Альбом/Сингл)");
        int c = ReadInt("Ваш выбор: ", 1, 5);

        string name;
        string value;
        switch (c)
        {
            case 1:
                name = "year>";
                value = ReadInt("Год больше: ", 0, 3000).ToString();
                break;
            case 2:
                name = "year<";
                value = ReadInt("Год меньше: ", 0, 3000).ToString();
                break;
            case 3:
                name = "artist";
                value = ReadString("Исполнитель: ");
                break;
            case 4:
                name = "genre";
                value = ReadString("Жанр: ");
                break;
            default:
                name = "type";
                value = ReadString("Тип: ");
                break;
        }

        List<Song> result = new List<Song>();
        foreach (Song s in songs)
        {
            if (s.MeetsFilter(name, value))
                result.Add(s);
        }

        PrintTable(result);
    }

    static void Sort()
    {
        Console.WriteLine("Сортировать по: 1 - названию, 2 - году, 3 - исполнителю, 4 - альбому/лейблу, 5 - жанру");
        int c = ReadInt("Ваш выбор: ", 1, 5);

        string field;
        switch (c)
        {
            case 1: field = "name"; break;
            case 2: field = "year"; break;
            case 3: field = "artist"; break;
            case 4: field = "extra"; break;
            default: field = "genre"; break;
        }

        List<Song> sorted = new List<Song>(songs);

        for (int i = 0; i < sorted.Count - 1; i++)
        {
            for (int j = 0; j < sorted.Count - 1 - i; j++)
            {
                string key1 = sorted[j].GetSortKey(field);
                string key2 = sorted[j + 1].GetSortKey(field);

                if (string.Compare(key1, key2, StringComparison.CurrentCultureIgnoreCase) > 0)
                {
                    Song temp = sorted[j];
                    sorted[j] = sorted[j + 1];
                    sorted[j + 1] = temp;
                }
            }
        }

        PrintTable(sorted);
    }
}