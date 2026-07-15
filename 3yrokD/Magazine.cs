using System;

namespace Module3Part2
{
    public class Magazine
    {
        private string title;
        private int foundationYear;
        private string description;
        private string phone;
        private string email;

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public int FoundationYear
        {
            get { return foundationYear; }
            set { foundationYear = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public void InputData()
        {
            Console.Write("Введіть назву журналу: ");
            title = Console.ReadLine();
            Console.Write("Введіть рік заснування: ");
            foundationYear = int.Parse(Console.ReadLine());
            Console.Write("Введіть опис журналу: ");
            description = Console.ReadLine();
            Console.Write("Введіть контактний телефон: ");
            phone = Console.ReadLine();
            Console.Write("Введіть контактний e-mail: ");
            email = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Назва журналу: {title}\nРік заснування: {foundationYear}\nОпис: {description}\nТелефон: {phone}\nE-mail: {email}";
        }
    }
}