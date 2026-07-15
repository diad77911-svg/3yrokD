using System;

namespace Module3Part2
{
    public class Shop
    {
        private string name;
        private string address;
        private string profileDescription;
        private string phone;
        private string email;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public string ProfileDescription
        {
            get { return profileDescription; }
            set { profileDescription = value; }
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
            Console.Write("Введіть назву магазину: ");
            name = Console.ReadLine();
            Console.Write("Введіть адресу магазину: ");
            address = Console.ReadLine();
            Console.Write("Введіть опис профілю магазину: ");
            profileDescription = Console.ReadLine();
            Console.Write("Введіть контактний телефон: ");
            phone = Console.ReadLine();
            Console.Write("Введіть контактний e-mail: ");
            email = Console.ReadLine();
        }

        public override string ToString()
        {
            return $"Назва магазину: {name}\nАдреса: {address}\nПрофіль: {profileDescription}\nТелефон: {phone}\nE-mail: {email}";
        }
    }
}