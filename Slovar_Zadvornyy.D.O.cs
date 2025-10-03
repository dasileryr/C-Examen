using System.Collections;
using System.IO;
using System.Text;
using static System.Console;
namespace SimpleProject
{
    class Student
    {
        public string Name { get; set; }
        public string language { get; set; }
        public override string ToString()
        {
            if (language == "ru")
            {
                return $"Английский: {Name}";
            }
            else if (language == "en")
            {
                return $"Русский: {Name}";
            }
            else 
            { 
                return null;  
            }
        }
    }
    class Program
    {
        static void WriteFile(string filePath)
        {
            using (FileStream fs = new FileStream(@"D:\test1.txt", FileMode.Create, FileAccess.Write, FileShare.None))
            {
                // получаем данные для записи в файл
                WriteLine("Enter the data to write to the file: ");
                string writeText = ReadLine();
                // преобразуем строку в массив байт
                byte[] writeBytes = Encoding.Default.GetBytes(writeText);
                // записываем данные в файл
                fs.Write(writeBytes, 0, writeBytes.Length);
                WriteLine("Information recorded!");
            }
        }
        static string ReadFile(string filePath)
        {
            using (FileStream fs = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                byte[] readBytes = new byte[(int)fs.Length];
                // считываем данные из файла
                fs.Read(readBytes, 0, readBytes.Length);
                // преобразуем байты в строку
                return Encoding.Default.
                       GetString(readBytes);
            }
        }
        static void Main(string[] args)
        {



            
            while (true)
            {
                int vibor;
                string slovo, language_user="",a="",key;
                Hashtable hash = new Hashtable();
                while (true)
                {
                    Console.WriteLine($"1. Добавить слово в словарь ");
                    Console.WriteLine($"2. Найти перевод слова ");
                    Console.WriteLine($"3. Удалить слово или перевод ");
                    Console.WriteLine($"4. Посмотреть словарь ");
                    Console.WriteLine($"5. Экспортировать словарь в файл ");
                    Console.WriteLine($"6. Очистить файл ");
                    vibor = Convert.ToInt32(Console.ReadLine());
                    if (vibor == 2)
                    {
                        using (StreamReader sr = new StreamReader(@"D:\test1.txt"))
                        {
                            WriteLine($"\nСловарь:\n {ReadFile(@"D:\test1.txt")}");
                            Write("Введите слово, которое вы хотите перевести: ");
                            string searchWord = Console.ReadLine();
                            bool wordFound = false;

                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                if (line.Contains(searchWord))
                                {
                                    WriteLine($"Перевод вашего слова: {line}");
                                    wordFound = true;
                                    break; // Прекращаем поиск после нахождения первого совпадения
                                }
                            }

                            if (!wordFound)
                            {
                                WriteLine("Слово не найдено.");
                            }
                        }
                    }
                    else if (vibor == 1)
                    {
                        break;
                    }
                    else if (vibor == 3)
                    {
                        static void UpdateFile(string filePath, string key, string newValue)
                        {
                            // Считываем все строки из файла
                            string[] lines = File.ReadAllLines(filePath);

                            // Создаем список для обновленных строк
                            List<string> updatedLines = new List<string>();
                            bool updated = false;

                            // Проходим по каждой строке и обновляем значение, если найден ключ
                            foreach (string line in lines)
                            {
                                if (line.Contains(key)) // Проверяем наличие ключа
                                {
                                    // Создаем новую строку с обновленным значением
                                    string updatedLine = $"Английский: {newValue} На Русском: {key}";
                                    updatedLines.Add(updatedLine);
                                    updated = true;
                                }
                                else
                                {
                                    // Добавляем строки без изменений
                                    updatedLines.Add(line);
                                }
                            }

                            // Если ключ не найден, добавляем новую строку
                            if (!updated)
                            {
                                updatedLines.Add($"Английский: {newValue} На Русском: {key}");
                            }

                            // Перезаписываем файл с обновленными данными
                            File.WriteAllLines(filePath, updatedLines, Encoding.Default);
                            WriteLine("Файл успешно обновлен.");
                        }
                        WriteLine($"\nСловарь:\n {ReadFile(@"D:\test1.txt")}");
                        Console.WriteLine($"Введите слово которое нужно заменить ");
                        string userKey = Console.ReadLine();
                        Console.WriteLine($"Введите слово новое слово ");
                        string userValue = Console.ReadLine();
                        UpdateFile(@"D:\test1.txt",userKey,userValue);
                    }
                    else if (vibor == 6)
                    {
                        static void CleanFile()
                        {
                            List<string> updatedLines = new List<string>();

                            // Перезаписываем файл с обновленными данными
                            File.WriteAllLines(@"D:\test1.txt", updatedLines, Encoding.Default);
                            WriteLine("Файл успешно обновлен.");
                        }
                        CleanFile();
                        WriteLine($"\nСловарь:\n{ReadFile(@"D:\test1.txt")}");
                    }
                    else if (vibor == 5)
                    {
                        static void ExportFile(string fileName)
                        {
                            // Считываем все строки из файла
                            string[] lines = File.ReadAllLines(@"D:\test1.txt");

                            // Экспортируем файл
                            File.WriteAllLines(fileName, lines, Encoding.Default);
                            WriteLine("Файл успешно Экспортирован.");
                        }
                        WriteLine($"\nСловарь:\n {ReadFile(@"D:\test1.txt")}");
                        Console.WriteLine($"Введите имя файла ");
                        string fileName= Console.ReadLine();
                        ExportFile($@"D:\{fileName}");
                    }
                    else if (vibor == 4)
                    {
                        WriteLine($"\nСловарь:\n{ReadFile(@"D:\test1.txt")}");
                    }
                    else
                    {
                        Console.WriteLine($"Нет такого выбора ");
                    }
                }
                while (true)
                {
                    Console.Write("Какой вы хотите использовать словарь?\n\nru для Русско-Английского словаря или en для Английско-Русского словаря: ");
                    language_user = Convert.ToString(Console.ReadLine());
                    if (language_user == "ru")
                    {
                        a = "Русском";
                        break;
                    }
                    else if (language_user == "en")
                    {
                        a = "Английском";
                        break;
                    }
                    else
                    {
                        Console.WriteLine($"\nВведён неправильный язык, повторите попытку. ");
                    }
                }
                while (true)
                {
                    WriteLine($"\nСловарь:\n{ReadFile(@"D:\test1.txt")}");
                    Console.WriteLine($"Введите слово на {a}: ");
                    key = Console.ReadLine();
                    Console.WriteLine($"Введите перевод этого слова: ");
                    slovo = Console.ReadLine();
                    if (hash.ContainsKey(key))
                    {
                        //var value = hash[key];
                        //WriteLine($"Значение для ключа '{key}': {value}");
                        string currentValue = Convert.ToString(hash[key]);
                        hash[key] = $"{currentValue}, {slovo}";
                        static void UpdateFile(string filePath, string key, string newValue)
                        {
                            // Считываем все строки из файла
                            string[] lines = File.ReadAllLines(filePath);

                            // Создаем список для обновленных строк
                            List<string> updatedLines = new List<string>();
                            bool updated = false;

                            // Проходим по каждой строке и обновляем значение, если найден ключ
                            foreach (string line in lines)
                            {
                                if (line.Contains(key)) // Проверяем наличие ключа
                                {
                                    // Создаем новую строку с обновленным значением
                                    string updatedLine = $"Английский: {newValue} На Русском: {key}";
                                    updatedLines.Add(updatedLine);
                                    updated = true;
                                }
                                else
                                {
                                    // Добавляем строки без изменений
                                    updatedLines.Add(line);
                                }
                            }

                            // Если ключ не найден, добавляем новую строку
                            if (!updated)
                            {
                                updatedLines.Add($"Английский: {newValue} На Русском: {key}");
                            }

                            // Перезаписываем файл с обновленными данными
                            File.WriteAllLines(filePath, updatedLines, Encoding.Default);
                            WriteLine("Файл успешно обновлен.");
                        }

                    }
                    else
                    {
                        WriteLine($"Добавлено в словарь");
                        hash.Add(key, new Student { Name = slovo, language = language_user });
                    }

                    // hash.Add("Кружка", new Student { Name = "Cup", language = language_user });
                    // hash.Add("Книга", new Student { Name = "Book", language = language_user });
                    // hash.Add("Дверь", new Student { Name = "Door", language = language_user });
                    using (FileStream fs = new FileStream(@"D:\test1.txt", FileMode.Append, FileAccess.Write, FileShare.None))
                    {
                        // получаем данные для записи в файл
                        //WriteLine("Enter the data to write to the file: ");
                        string writeText = Convert.ToString($"{hash[key]} На {a}: {key}\n");
                        // преобразуем строку в массив байт
                        byte[] writeBytes = Encoding.Default.GetBytes(writeText);
                        // записываем данные в файл
                        fs.Write(writeBytes, 0, writeBytes.Length);
                        //WriteLine("Information recorded!");
                    }






                    






                    /*
                    WriteLine("----- Вывод ключ-значение -------\n");
                    foreach (object item in hash.Keys)
                    {
                        WriteLine("Русский: " + item + " Перевод на " + hash[item]);
                    }
                    */


                    /*
                    WriteLine("\n----- Коллекция значений после добавление элемента---- -\n");
                    foreach (object item in hash.Values)
                    { 
                        WriteLine(item); 
                    }
                    WriteLine("\n----- Удаление элемента по ключу \"two\" \n");
                    hash.Remove("two");
                    WriteLine($"Существует ли элемент \"two\":{hash.ContainsKey("two")}"); 
                    */










                    // выводим результат на консоль
                    //WriteLine($"\nData read from the file: {ReadFile(@"D:\test1.txt")}");
                    




                    Console.WriteLine($"1. Ввести ещё одно слово ");
                    Console.WriteLine($"2. Выйти ");
                    vibor = Convert.ToInt32(Console.ReadLine());
                    if (vibor == 2)
                    {
                        break;
                    }
                    else if (vibor == 1)
                    {

                    }
                    else
                    {
                        Console.WriteLine($"Нет такого выбора ");
                    }
                }
            }
        }
    }
}

