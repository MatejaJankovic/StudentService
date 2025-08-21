using System;
using System.ComponentModel;
using System.Globalization;
using StudentService.Model;

namespace GUI.DTO
{
    public class AddressDTO : IDataErrorInfo
    {
        public int Id { get; set; }

        public string Street { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty; 
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;

        public AddressDTO() { }

        public AddressDTO(Address a)
        {
            if (a == null) return;
            Id = a.Id;
            Street = a.Street ?? string.Empty;
            Number = a.Number.ToString(CultureInfo.InvariantCulture);
            City = a.City ?? string.Empty;
            Country = a.Country ?? string.Empty;
        }

        public Address ToAddress()
        {
            return new Address
            {
                Id = Id,
                Street = Street ?? string.Empty,
                Number = Number ?? string.Empty,
                City = City ?? string.Empty,
                Country = Country ?? string.Empty
            };
        }


        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Street):
                        return string.IsNullOrWhiteSpace(Street) ? "Street is required." : string.Empty;

                    case nameof(Number):
                        return string.IsNullOrWhiteSpace(Number) ? "Number is required." : string.Empty;

                    case nameof(City):
                        return string.IsNullOrWhiteSpace(City) ? "City is required." : string.Empty;

                    case nameof(Country):
                        return string.IsNullOrWhiteSpace(Country) ? "Country is required." : string.Empty;


                    case "AddressBinding":
                        if (string.IsNullOrWhiteSpace(Street) ||
                            !int.TryParse(Number, NumberStyles.Integer, CultureInfo.InvariantCulture, out _) ||
                            string.IsNullOrWhiteSpace(City) ||
                            string.IsNullOrWhiteSpace(Country))
                        {
                            return "Enter address as: Street Number, City, Country";
                        }
                        return string.Empty;

                    default:
                        return string.Empty;
                }
            }
        }

        public string IsValid
        {
            get
            {
                foreach (var prop in new[] { nameof(Street), nameof(Number), nameof(City), nameof(Country) })
                {
                    var err = this[prop];
                    if (!string.IsNullOrEmpty(err)) return err;
                }

                var composite = this["AddressBinding"];
                return string.IsNullOrEmpty(composite) ? string.Empty : composite;
            }
        }
    }
}
