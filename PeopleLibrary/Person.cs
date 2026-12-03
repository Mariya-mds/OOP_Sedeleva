using System.Text.RegularExpressions;

namespace PeopleLibrary
{
    /// <summary>
    /// Класс, представляющий человека
    /// Хранит имя, фамилию, возраст и пол, проверяет правильность
    /// значений при установке свойств и умеет создавать случайного человека
    /// </summary>
    public class Person
    {
        /// <summary>
        /// Максимальное возможное число для ввода возраста
        /// </summary>
        public const int MaxAge = 100;

        /// <summary>
        /// Минимальное возможное число для ввода возраста
        /// </summary>
        public const int MinAge = 0;

        /// <summary>
        /// Шаблон для проверки русского имени или фамилии.
        /// </summary>
        private const string RussianPattern = @"^[А-Яа-яЁё]+([ -][А-Яа-яЁё]+)*$";

        /// <summary>
        /// Шаблон для проверки английского имени или фамилии.
        /// </summary>
        private const string EnglishPattern = @"^[A-Za-z]+([ -][A-Za-z]+)*$";

        /// <summary>
        /// Хранит имя человека в отформатированном виде
        /// </summary>
        private string _name = string.Empty;

        /// <summary>
        /// Хранит фамилию человека в отформатированном виде
        /// </summary>
        private string _surname = string.Empty;

        /// <summary>
        /// Хранит возраст человека. Не может быть отрицательным
        /// </summary>
        private int _age;

        /// <summary>
        /// Создает пустой объект человека для последующего заполнения свойств.
        /// </summary>
        public Person()
        {
        }

        /// <summary>
        /// Создает нового человека с заданными характеристиками
        /// Все значения проходят проверку через соответствующие свойства
        /// </summary>
        /// <param name="name">Имя человека. Не может быть пустым</param>
        /// <param name="surname">Фамилия человека. Не может быть пустой</param>
        /// <param name="age">Возраст человека. Не может быть отрицательным</param>
        /// <param name="gender">Пол человека</param>
        public Person(string name, string surname, int age, Gender gender) 
        { 
            Name = name;
            Surname = surname;
            Age = age;
            Gender = gender;
        }

        /// <summary>
        /// Проверяет и форматирует значение имени/фамилии
        /// </summary>
        /// <param name="value">Проверяемое значение</param>
        /// <param name="fieldName">Название поля для сообщения</param>
        /// <param name="paramName">Имя свойства для ParamName</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        private static string Validate(string value, 
            string fieldName, string paramName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException(
                    $"{fieldName} не может быть пустым!", paramName);
            }

            if (!IsValidName(value))
            {
                throw new ArgumentException(
                    $"{fieldName} может содержать только русские/английские буквы," +
                    " пробелы и дефисы!", paramName);
            }

            return FormatName(value);
        }

        /// <summary>
        /// Имя человека
        /// При установке значения проверяется, что оно не пустое и содержит
        /// только русские/английские буквы, пробелы и дефисы
        /// </summary>
        public string Name
        { 
            get 
            { 
                return _name; 
            }
            set
            {
                string validName = Validate(value, "Имя", nameof(Name));
                CompareLanguage(validName, _surname);
                _name = validName;
            }
        }

        /// <summary>
        /// Фамилия человека
        /// При установке значения проверяется, что оно не пустое и содержит
        /// только русские/английские буквы, пробелы и дефисы
        /// </summary>
        public string Surname
        {
            get
            {
                return _surname;
            }
            set
            {
                string validSurname = Validate(value, "Фамилия", nameof(Surname));
                CompareLanguage(_name, validSurname);
                _surname = validSurname;
            }
        }

        /// <summary>
        /// Возраст человека
        /// При установке значения проверяется, что оно не отрицательное
        /// </summary>
        public int Age
        {
            get
            {
                return _age;
            }
            set
            {
                if (value < 0 || value > MaxAge)
                {
                    throw new ArgumentException("Возраст должен быть" +
                        //TODO: RSDN +
                        $" положительным и в диапазоне от {MinAge} до " +
                        $"{MaxAge}!", nameof(Age));
                }
                _age = value;
            }
        }

        /// <summary>
        /// Пол человека
        /// </summary>
        public Gender Gender { get; set; }

        /// <summary>
        /// Генератор случайных значений
        /// Используется при создании случайного человека
        /// </summary>
        private static readonly Random _random = new Random();

        /// <summary>
        /// Создает человека со случайными характеристиками
        /// </summary>
        public static Person GetRandomPerson()
        {
            string[] maleNames =
            {
                "Иван", "Александр", "Дмитрий", "Сергей", "леонардо вильгельм"
            };

            string[] femaleNames =
            {
                "Мария", "Анна", "АННА-МАРИЯ", "Екатерина", "Ольга"
            };

            string[] maleSurnames =
            {
                "ИвАнОв", "Петров", "Сидоров", "Смирнов", "Кузнецов"
            };

            string[] femaleSurnames =
            { 
                "Иванова", "ПетРова", "СидОровА", "Смирнова"
            };


            Gender gender = _random.Next(2) == 0 
                ? Gender.Male 
                : Gender.Female;

            string[] names = gender == Gender.Male 
                ? maleNames 
                : femaleNames;
            string[] surnames = gender == Gender.Male 
                ? maleSurnames 
                : femaleSurnames;

            string name = names[_random.Next(names.Length)];
            string surname = surnames[_random.Next(surnames.Length)];

            int age = _random.Next(MinAge, MaxAge);

            return new Person(name, surname, age, gender);
        }

        /// <summary>
        /// Проверяет, что имя и фамилия написаны на одном языке
        /// </summary>
        public static void CompareLanguage(string name, string surname)
        {
            if (!string.IsNullOrEmpty(name)
                && !string.IsNullOrEmpty(surname))
            {
                if (Regex.IsMatch(name, RussianPattern)
                    != Regex.IsMatch(surname, RussianPattern))
                {
                    throw new ArgumentException(
                        "Язык имени и фамилии не совпадают");
                }
            }
        }

        /// <summary>
        /// Проверяет, является ли строка корректным именем или фамилией
        /// Строка считается корректной, если состоит из русских/английских
        /// букв, а слова разделены пробелами или дефисами
        /// </summary>
        private static bool IsValidName(string value)
        {
            return Regex.IsMatch(value, RussianPattern)
                || Regex.IsMatch(value, EnglishPattern);
        }

        /// <summary>
        /// Приводит имя или фамилию к правильному регистру
        /// </summary>
        private static string FormatName(string value)
        {
            string[] words = value.ToLower().Split(' ');

            for (int i = 0; i < words.Length; i++)
            {
                string[] parts = words[i].Split('-');

                for (int j = 0; j < parts.Length; j++)
                {
                    char[] letters = parts[j].ToCharArray();
                    letters[0] = char.ToUpper(letters[0]);
                    parts[j] = string.Join("", letters);
                }

                words[i] = string.Join("-", parts);
            }

            return string.Join(" ", words);
        }

        /// <summary>
        /// Представление человека
        /// </summary>
        public string GetInfo()
        {
            return $"- имя: {Name}\n" +
                   $"- фамилия: {Surname}\n" +
                   $"- лет: {Age}\n" +
                   $"- гендер: {Gender}\n";
        }
    }
}
