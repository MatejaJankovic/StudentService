using System.Collections.Generic;
using StudentService.DAO;
using StudentService.Model;
using StudentService.Observer;

namespace StudentService.Controllers
{
    public class AddressController
    {
        private readonly AddressDAO _addresses = new();

        public List<Address> All() => _addresses.All();
        public Address? FindById(int id) => _addresses.FindById(id);
        public Address Add(Address a) => _addresses.Add(a);
        public Address? Update(Address a) => _addresses.Update(a);
        public Address? Remove(int id) => _addresses.Remove(id);

        public void Subscribe(IObserver observer) => _addresses.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _addresses.Unsubscribe(observer);
    }
}
