using StudentService.Model;
using StudentService.Storage;

namespace StudentService.Model.DAO;

public class AddressDAO
{
    private readonly List<Address> _addresses;
    private readonly Storage<Address> _storage;


    public AddressDAO()
    {
        _storage = new Storage<Address>("addresses.txt");
        _addresses = _storage.Load();
    }

    private int GenerateId()
    {
        if (_addresses.Count == 0) return 0;
        return _addresses[^1].id + 1;
    }

    public Address AddAddress(Address address)
    {
        address.id = GenerateId();
        _addresses.Add(address);
        _storage.Save(_addresses);
        return address;
    }

    public Address? UpdateAddress(Address address)
    {
        Address? oldAddress = GetAddressById(address.id);
        if (oldAddress is null) return null;

        oldAddress.id = address.id;
        oldAddress.street = address.street;
        oldAddress.streetNumber = address.streetNumber;
        oldAddress.place = address.place;
        oldAddress.country = address.country;

        _storage.Save(_addresses);
        return oldAddress;
    }

    public Address? RemoveAddress(int id)
    {
        Address? address = GetAddressById(id);
        if (address == null) return null;

        _addresses.Remove(address);
        _storage.Save(_addresses);
        return address;
    }

    private Address? GetAddressById(int id)
    {
        return _addresses.Find(v => v.id == id);
    }

    public List<Address> GetAllAddresses()
    {
        return _addresses;
    }
}
