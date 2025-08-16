using StudentService.Model;
using System;
using System.ComponentModel;
using System.Globalization;

namespace StudentService.GUI.DTO
{
    public class AddressDTO : IDataErrorInfo, INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _street = string.Empty;
        private string _num = string.Empty;
        private string _city = string.Empty;
        private string _country = string.Empty;

        public string AddressBinding
        {
            get => $"{_street}|{_num}|{_city}|{_country}";
            set
            {
                var parts = (value ?? string.Empty).Split('|');
                _street = parts.Length > 0 ? parts[0] : string.Empty;
                _num = parts.Length > 1 ? parts[1] : string.Empty;
                _city = parts.Length > 2 ? parts[2] : string.Empty;
                _country = parts.Length > 3 ? parts[3] : string.Empty;
                OnPropertyChanged(nameof(AddressBinding));
            }
        }

        public AddressDTO() { }

        public AddressDTO(Address a)
        {
            if (a == null) return;
            Id = a.Id;
            _street = a.Street ?? string.Empty;
            _num = a.Num ?? string.Empty;
            _city = a.City ?? string.Empty;
            _country = a.Country ?? string.Empty;
        }

        public Address ToAddress()
        {
            return new Address(_street, _num, _city, _country) { Id = Id };
        }

        #region IDataErrorInfo
        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                if (columnName == nameof(AddressBinding))
                {
                    if (string.IsNullOrWhiteSpace(_street)) return "Street is required.";
                    if (string.IsNullOrWhiteSpace(_num)) return "Number is required.";
                    if (string.IsNullOrWhiteSpace(_city)) return "City is required.";
                    if (string.IsNullOrWhiteSpace(_country)) return "Country is required.";
                }
                return string.Empty;
            }
        }
        #endregion

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
