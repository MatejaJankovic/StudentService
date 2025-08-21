using System;
using System.Linq;
using StudentService.Controllers;

namespace StudentService.View
{
    public class AddressConsoleView
    {
        private readonly AddressController _addressController;

        public AddressConsoleView(AddressController ac)
        {
            _addressController = ac;
        }

        public void Run()
        {
            Console.Clear();
            ConsoleHelpers.Title("Addresses");
            var all = _addressController.All();

            ConsoleHelpers.Info($"Count: {all.Count()}");
            Console.WriteLine("--------------------------------------------------------------");
            Console.WriteLine("{0,-3} | {1,-24} | {2,-8} | {3,-18} | {4}",
                "Id", "Street", "Num", "City", "Country");
            Console.WriteLine("--------------------------------------------------------------");
            foreach (var a in all)
            {
                Console.WriteLine("{0,-3} | {1,-24} | {2,-8} | {3,-18} | {4}",
                    a.Id, a.Street, a.Number, a.City, a.Country);
            }
            ConsoleHelpers.Pause();
        }
    }
}
