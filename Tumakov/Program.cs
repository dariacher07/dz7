class Program
{
    public static string ReverseString(string line) // 2 задание
    {
        if (line == null)
            return null;
        char[] charArray = line.ToCharArray(); //массив превращает строку в список отдельных символов потому что строку нельзя менять
        Array.Reverse(charArray);
        return new string(charArray);
    }
    public static void SearchMail(ref string s) // дз 1
    {
        if (string.IsNullOrEmpty(s)) //проверка на null или пустой строки
            return;
        int Index = s.IndexOf('#'); //Index равен индексу #
        if (Index != -1)
        {
            s = s.Substring(Index + 1).Trim();//Substring извлекает часть строки из исходной строки,Trim пробелы убирает
        }
        else
        {
            s = string.Empty;
        }
    }
    static void Main()
    {
        Console.WriteLine("№1");
        BankAccountTum account1 = new BankAccountTum(BankAccount.Checking, 1000000);
        BankAccountTum account2 = new BankAccountTum(BankAccount.Savings, 43);
        Console.WriteLine("До перевода:");
        account1.PrintInfo();
        account2.PrintInfo();
        bool transferToFriend = account2.Translation(account1, 1000);
        Console.WriteLine($"Перевод прошел: {transferToFriend}");
        Console.WriteLine("После перевода:");
        account1.PrintInfo();
        account2.PrintInfo();
        Console.WriteLine("№2");
        string inverted = ReverseString("Хорошего дня!");
        Console.WriteLine("Хорошего дня!");
        Console.WriteLine($"{inverted}");
        Console.WriteLine("№3");
        Console.Write("Введите имя файла: ");
        string fileName = Console.ReadLine();
        if (!File.Exists(fileName))
        {
            Console.WriteLine("Файл не найден.");
            return;
        }
        try
        {
            string caps = File.ReadAllText(fileName); // читает текст и сохраняет его как строку
            string capss = caps.ToUpper();
            string newFileName = "new" + Path.GetFileName(fileName); //Path.GetFileName — это метод из System.IO извлекает только имя файла
            File.WriteAllText(newFileName, capss); // записывает в файл строку
            Console.WriteLine($"Выходной файл: {newFileName}");
        }
        catch (Exception except)
        {
            Console.WriteLine($"Произошла ошибка: {except.Message}");
        }
        Console.WriteLine("№4");
        object parametr = 123456789;
        Console.WriteLine("CheckIs: " + SystemIFormattable.CheckIs(parametr));
        Console.WriteLine("CheckAs: " + SystemIFormattable.CheckAs(parametr));
        Console.WriteLine("дз№1");
        string file = "dz2.txt";   
        try
        {
            string[] lines = File.ReadAllLines(file); //массив читаем и добавляем строки
            string[] emails = new string[lines.Length]; // массив для почты
            for (int i = 0; i < lines.Length; i++)
            {
                string value = lines[i];
                SearchMail(ref value);
                emails[i] = value;
            }
            int count = 0;
            foreach (string email in emails) // смотрим непустые строки
                if (email != string.Empty)
                    count++;
            string[] counts = new string[count];
            int index = 0;
            foreach (string email in emails)
            {
                if (email != string.Empty)
                {
                    counts[index] = email;
                    index++;
                }
            }
            File.WriteAllLines("emails.txt", counts);//Записывает каждый элемент массива result как отдельную строку в emails.txt
            Console.WriteLine("Электронная почта находится в emails.txt");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        Console.WriteLine("дз№2");
        List<Song> songs = new List<Song>();
        Song song1 = new Song();
        song1.Name("Это всё она");
        song1.Author("Сергей Лазарев");
        songs.Add(song1);
        Song song2 = new Song();
        song2.Name("Самая самая");
        song2.Author("Егор Крид");
        song2.Prev(song1);
        songs.Add(song2);
        Song song3 = new Song();
        song3.Name("Трудный возраст");
        song3.Author("Maksim");
        song3.Prev(song2);
        songs.Add(song3);
        Song song4 = new Song();
        song4.Name("Malo");
        song4.Author("Егор Крид");
        song4.Prev(song3);
        songs.Add(song4);
        foreach (Song song in songs)
        {
            song.PrintInfo();
        }
        bool compare = songs[0].Equals(songs[1]);
        Console.WriteLine($"Первая и вторая песни одинаковые? Ответ: {compare}");
    }
}


