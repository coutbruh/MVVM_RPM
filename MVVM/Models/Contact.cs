using MVVM.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace MVVM.Models
{
    public class Contact : ObservableObject
    {
        private string _name = string.Empty;
        private string _phone = string.Empty;
        // Допишите конструктор, который вызовет метод Validate для проверки значений.
        // Если некорректные – выбросить исключение
        public Contact(string name ,string phone) {
            Name = name;
            Phone= phone;
            Validate();
        }
        public string Name
        {
            get => _name;
            set { Set(ref _name, value); }
        }
        public string Phone
        {
            get => _phone;
            set { Set(ref _phone, value); }
        }
        // TODO: добавьте метод Validate(), который
        // проверяет, что Name не пуст и Phone
        // соответствует формату +7XXXXXXXXXX (или без кода страны)
        // Метод должен возвращать bool
        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
                throw new ArgumentException("Имя контакта не может быть пустым.");

            // Регулярное выражение для проверки телефона:
            // ^\+7\d{10}$   - +7 и 10 цифр
            // или ^\d{10}$   - 10 цифр без кода
            string phonePattern = @"^(\+7\d{10}|\d{10})$";
            if (!Regex.IsMatch(Phone, phonePattern))
                throw new ArgumentException("Номер телефона должен быть в формате +7XXXXXXXXXX или 10 цифр (XXXXXXXXXX).");

            return true;
        }
  
    }
}
