using MVVM.ViewModels;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Text.RegularExpressions;
using MVVM.Models;
using System.Linq;
using System.Xml.Linq;

namespace MVVM.ViewModels
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Contact> Contacts { get; }

        private string _name = string.Empty;
        public string Name
        {
            get => _name;
            set
            {
                Set(ref _name, value);
            }
        }

        private string _phone = string.Empty;
        public string Phone
        {
            get => _phone;
            set
            {
                Set(ref _phone, value);
            }
        }

        private Contact? _selectedContact;
        public Contact? SelectedContact
        {
            get => _selectedContact;
            set
            {
                Set(ref _selectedContact, value);
            }
        }

        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            Contacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact, CanAddContact);
            DeleteCommand = new RelayCommand<Contact>(DeleteContact, CanDeleteContact);
        }

        private void AddContact()
        {
            try
            {
                var newContact = new Contact(Name, Phone);
                Contacts.Add(newContact);
                Name = string.Empty;
                Phone = string.Empty;
            }
            catch (ArgumentException ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка добавления: {ex.Message}");
            }
        }

        private bool CanAddContact()
        {
            return !string.IsNullOrWhiteSpace(Name) && IsPhoneValid(Phone);
        }

        // ← МЕНЯЕМ: параметр object? вместо Contact?
        private void DeleteContact(object? parameter)
        {
            Contact? contact = parameter as Contact;
            if (contact != null && Contacts.Contains(contact))
            {
                Contacts.Remove(contact);
            }
        }

        // ← МЕНЯЕМ: параметр object? вместо Contact?
        private bool CanDeleteContact(object? parameter)
        {
            Contact? contact = parameter as Contact;
            return contact != null && Contacts.Contains(contact);
        }

        private bool IsPhoneValid(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;
            string phonePattern = @"^(\+7\d{10}|\d{10})$";
            return Regex.IsMatch(phone, phonePattern);
        }
    }
}