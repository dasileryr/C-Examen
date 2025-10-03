using System; // Подключаем стандартную библиотеку для работы с консолью и основными функциями
using System.Collections; // Подключаем коллекции, включая Hashtable (ассоциативный массив)
using System.IO; // Подключаем библиотеку для работы с файлами (чтение/запись)
using System.Linq; // Подключаем LINQ для удобной работы с коллекциями (например, сортировки)
using System.Collections.Generic; // Подключаем списки List<T> и другие обобщенные коллекции

class Program // Основной класс программы
{
    // Определяем файлы для хранения данных пользователей и их результатов в викторине
    static string usersFile = "users.txt"; // Файл с данными пользователей (логины, пароли, даты рождения)
    static string resultsFile = "results.txt"; // Файл с результатами викторины

    // Хэш-таблица для хранения данных пользователей (ключ - логин, значение - пароль и дата рождения)
    static Hashtable users = new Hashtable();

    static void Main() // Главный метод программы (точка входа)
    {
        LoadUsers(); // Загружаем пользователей из файла при запуске программы

        // Выводим меню выбора
        Console.WriteLine("Выберите действие:");
        Console.WriteLine("1 - Регистрация");
        Console.WriteLine("2 - Вход");
        string choice = Console.ReadLine(); // Считываем ввод пользователя

        // Обрабатываем выбор пользователя
        if (choice == "1") // Если выбрана регистрация
        {
            Register(); // Вызываем метод регистрации
        }
        else if (choice == "2") // Если выбран вход
        {
            Login(); // Вызываем метод входа
        }
        else // Если введен некорректный вариант
        {
            Console.WriteLine("Неверный выбор!"); // Выводим сообщение об ошибке
        }
    }

    static void Register() // Метод регистрации нового пользователя
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine(); // Получаем логин от пользователя

        // Проверяем, существует ли уже такой логин
        if (users.ContainsKey(login))
        {
            Console.WriteLine("Логин уже занят!"); // Сообщаем, что логин недоступен
            return; // Прерываем выполнение метода
        }

        Console.Write("Введите пароль: ");
        string password = Console.ReadLine(); // Получаем пароль

        Console.Write("Введите дату рождения (дд.ММ.гггг): ");
        string birthDate = Console.ReadLine(); // Получаем дату рождения

        // Формируем строку с данными пользователя и сохраняем в хэш-таблицу
        string userData = password + ";" + birthDate;
        users[login] = userData;

        SaveUsers(); // Сохраняем обновленный список пользователей в файл
        Console.WriteLine("Регистрация успешна!"); // Выводим сообщение об успешной регистрации
    }

    static void Login() // Метод входа пользователя
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine(); // Получаем логин

        // Проверяем, существует ли пользователь
        if (!users.ContainsKey(login))
        {
            Console.WriteLine("Логин не найден!"); // Если логина нет в базе
            return;
        }

        Console.Write("Введите пароль: ");
        string password = Console.ReadLine(); // Получаем пароль

        Console.Write("Введите дату рождения (дд.ММ.гггг): ");
        string birthDate = Console.ReadLine(); // Получаем дату рождения

        // Получаем сохраненные данные пользователя
        string storedData = (string)users[login];
        string[] userData = storedData.Split(';'); // Разделяем строку по символу ';'
        string storedPassword = userData[0]; // Извлекаем пароль
        string storedBirthDate = userData[1]; // Извлекаем дату рождения

        // Проверяем введенные данные
        if (storedPassword == password && storedBirthDate == birthDate)
        {
            Console.WriteLine("Вход выполнен!"); // Подтверждаем успешный вход
            UserMenu(login); // Переход в меню пользователя
        }
        else
        {
            Console.WriteLine("Ошибка: неверный пароль или дата рождения!"); // Ошибка входа
        }
    }

    static void UserMenu(string login) // Меню пользователя после входа
    {
        while (true)
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1 - Начать викторину");
            Console.WriteLine("2 - Посмотреть результаты");
            Console.WriteLine("3 - Топ-20 игроков");
            Console.WriteLine("4 - Изменить настройки");
            Console.WriteLine("5 - Выйти");

            string choice = Console.ReadLine(); // Считываем выбор пользователя

            // Обрабатываем выбор пользователя
            if (choice == "1")
            {
                StartQuiz(login);
            }
            else if (choice == "2")
            {
                ShowResults(login);
            }
            else if (choice == "3")
            {
                ShowTopScores();
            }
            else if (choice == "4")
            {
                UpdateSettings(login);
            }
            else if (choice == "5")
            {
                return;
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
            }
        }
    }

    static void UpdateSettings(string login)
    {
        Console.Write("Введите новый пароль: ");
        string newPassword = Console.ReadLine();

        Console.Write("Введите новую дату рождения (дд.ММ.гггг): ");
        string newBirthDate = Console.ReadLine();

        // Обновляем данные пользователя
        users[login] = newPassword + ";" + newBirthDate;
        SaveUsers();
        Console.WriteLine("Настройки обновлены!");
    }


    static void ShowTopScores()
    {
        if (!File.Exists(resultsFile))
        {
            Console.WriteLine("Результатов пока нет!");
            return;
        }

        List<(string, int)> scores = new List<(string, int)>();

        // Загружаем результаты и сортируем по убыванию
        foreach (var line in File.ReadAllLines(resultsFile))
        {
            string[] parts = line.Split(':');
            string user = parts[0];
            int score = int.Parse(parts[1]);
            scores.Add((user, score));
        }

        scores = scores.OrderByDescending(s => s.Item2).Take(20).ToList();

        Console.WriteLine("Топ-20 игроков:");
        foreach (var score in scores)
        {
            Console.WriteLine($"{score.Item1}: {score.Item2}");
        }
    }


    static void ShowResults(string login)
    {
        if (!File.Exists(resultsFile))
        {
            Console.WriteLine("Результатов пока нет!");
            return;
        }

        foreach (var line in File.ReadAllLines(resultsFile))
        {
            if (line.StartsWith(login + ":"))
            {
                Console.WriteLine(line);
            }
        }
    }


    static void StartQuiz(string login) // Метод запуска викторины
    {
        var questions = new List<(string, string)> // Список вопросов и ответов
        {
            ("Какой основной ингредиент плова?", "рис"),
            ("В какой стране плов считается национальным блюдом?", "узбекистан"),
            ("Как называется традиционный казан для плова?", "казан"),
            ("Какой овощ придает плову сладковатый вкус?", "морковь"),
            ("Какой жир традиционно используют в узбекском плове?", "курдючный жир")
        };

        questions = questions.OrderBy(q => Guid.NewGuid()).ToList(); // Перемешиваем вопросы случайным образом
        int score = 0; // Очки пользователя

        foreach (var question in questions)
        {
            Console.WriteLine(question.Item1); // Выводим вопрос
            string answer = Console.ReadLine().Trim().ToLower(); // Читаем ответ пользователя

            if (answer == question.Item2) // Проверяем правильность ответа
            {
                score += 5; // Начисляем 5 очков за правильный ответ
            }
        }

        Console.WriteLine($"Ваш результат: {score} очков!");
        SaveResult(login, score); // Сохраняем результат в файл
    }

    static void SaveResult(string login, int score)
    {
        List<string> results = new List<string>();

        // Загружаем существующие результаты
        if (File.Exists(resultsFile))
        {
            results = File.ReadAllLines(resultsFile).ToList();
        }

        int maxScore = 0;
        foreach (var result in results)
        {
            if (result.StartsWith(login + ":"))
            {
                int oldScore = int.Parse(result.Split(':')[1]);
                if (oldScore > maxScore)
                {
                    maxScore = oldScore;
                }
            }
        }

        // Сохраняем новый рекорд, если он выше предыдущего
        if (score > maxScore)
        {
            results.RemoveAll(r => r.StartsWith(login + ":"));
            results.Add($"{login}:{score}");
            File.WriteAllLines(resultsFile, results);
            Console.WriteLine("Новый рекорд!");
        }
    }


    static void SaveUsers() // Метод сохранения пользователей в файл
    {
        List<string> userLines = new List<string>(); // Создаем список строк

        foreach (DictionaryEntry entry in users)
        {
            string line = entry.Key + ":" + entry.Value; // Формируем строку "логин:данные"
            userLines.Add(line); // Добавляем в список
        }

        File.WriteAllLines(usersFile, userLines); // Записываем в файл
    }

    static void LoadUsers() // Метод загрузки пользователей из файла
    {
        if (!File.Exists(usersFile)) return; // Если файла нет, выходим

        foreach (var line in File.ReadAllLines(usersFile)) // Читаем строки из файла
        {
            string[] parts = line.Split(':'); // Разделяем логин и данные
            if (parts.Length == 2) // Проверяем, что строка правильного формата     
            {
                users[parts[0]] = parts[1]; // Добавляем в хэш-таблицу
            }
        }
    }
}
