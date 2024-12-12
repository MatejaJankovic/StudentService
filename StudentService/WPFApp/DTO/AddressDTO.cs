using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using StudentService.Model;

namespace WPFApp.DTO
{
    public class AddressDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string street;
        public string Street
        {
            get
            {
                return street;
            }
            set
            {
                if (value != street)
                {
                    street = value;
                    OnPropertyChanged("Street");
                }
            }
        }
        private int streetNumber;
        public int StreetNumber
        {
            get
            {
                return streetNumber;
            }
            set
            {
                if (value != streetNumber)
                {
                    streetNumber = value;
                    OnPropertyChanged("StreetNumber");
                }
            }
        }

        private string place;
        public string Place
        {
            get
            {
                return place;
            }
            set
            {
                if (value != place)
                {
                    place = value;
                    OnPropertyChanged("Place");
                }
            }
        }

        private string country;
        public string Country
        {
            get
            {
                return country;
            }
            set
            {
                if (value != country)
                {
                    country = value;
                    OnPropertyChanged("Country");
                }
            }
        }

        public Address ToAddress()
        {
            return new Address(street, streetNumber, place, country);
        }

        public AddressDTO()
        {
        }

        public AddressDTO(Address a)
        {
            Id = a.id;
            street = a.street;
            streetNumber = a.streetNumber;
            place = a.place;    
            country = a.country;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
