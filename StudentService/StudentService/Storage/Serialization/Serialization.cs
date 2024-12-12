using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentService.Storage.Serialization;

public interface ISerializable
{
    string[] ToCSV();

    void FromCSV(string[] values);
}
