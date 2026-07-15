using System;

namespace Module3Part2
{
    public class Website
    {

        private string name;
        private string path;
        private string description;
        private string address;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Path
        {
            get { return path; }
            set { path = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public void InputData()
        {
            Console.Write("Введіть назву сайту: ");
            name = Console.ReadLine();
            Console.Write("Введіть шлях до сайту: ");
            path = Console.ReadLine();
            Console.Write("Введіть опис сайту: ");
            description = Console.ReadLine();
            Console.Write("Введіть адресу сайту (URL): ");
            address = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Назва сайту: {name}\nШлях: {path}\nОпис: {description}\nАдреса: {address}";
        }
    }
}