using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class AddressDAO : SubjectNotifier
    {
        private readonly List<Address> _addresses;
        private readonly Storage<Address> _storage;

        public AddressDAO()
        {
            _storage = new Storage<Address>("addresses.txt");
            _addresses = _storage.Load();
        }

        private int CreateID() => _addresses.Count == 0 ? 1 : _addresses[^1].Id + 1;

        public List<Address> All() => _addresses;

        public Address? FindById(int id) => _addresses.Find(a => a.Id == id);

        public Address Add(Address address)
        {
            address.Id = CreateID();
            _addresses.Add(address);
            _storage.Save(_addresses);
            NotifyObservers();
            return address;
        }

        public Address? Update(Address address)
        {
            var old = FindById(address.Id);
            if (old is null) return null;

            old.Street = address.Street;
            old.Number = address.Number;
            old.City = address.City;
            old.Country = address.Country;

            _storage.Save(_addresses);
            NotifyObservers();
            return old;
        }

        public Address? Remove(int id)
        {
            var found = FindById(id);
            if (found is null) return null;

            _addresses.Remove(found);
            _storage.Save(_addresses);
            NotifyObservers();
            return found;
        }
    }
}
