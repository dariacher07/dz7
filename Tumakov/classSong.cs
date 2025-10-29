class Song
{
    private string name;      // название песни
    private string author;    // автор (исполнитель) песни
    public Song prev;         // ссылка на предыдущую песню (может быть null)

    // Метод для заполнения поля name
    public void Name(string name)
    {
        this.name = name;
    }
    //метод для заполнения поля author
    public void Author(string author)
    {
        this.author = author;
    }
    //метод для заполнения поля prev
    public void Prev(Song prev)
    {
        this.prev = prev;
    }
    public void PrintInfo()
    {
        Console.WriteLine($"Песня: {name}");
        Console.WriteLine($"Певец: {author}");
    }
    //public string Title() { ... /*возвращ название+исполнитель*/ ...}
    public string Title
    {
        get
        {
            return $"Песня:{name} Певец:{author}";
        }
    }
    //метод, который сравнивает между собой два объекта-песни:
    public override bool Equals(object obj)
    {
        if (obj is not Song count)
        {
            return false;
        }
        else
        {
            return name == count.name && author == count.author;
        }
    }
}
