using StudentService.Model;
using StudentService.Storage;
using Index = StudentService.Model.Index;

namespace StudentService.DAO;

public class IndexDAO
{
    private readonly List<Index> _indexes;
    private readonly Storage<Index> _storage;


    public IndexDAO()
    {
        _storage = new Storage<Index>("indexes.txt");
        _indexes = _storage.Load();
    }

    private int GenerateId()
    {
        if (_indexes.Count == 0) return 0;
        return _indexes[^1].id + 1;
    }

    public Index AddIndex(Index index)
    {
        index.id = GenerateId();
        _indexes.Add(index);
        _storage.Save(_indexes);
        return index;
    }

    public Index? UpdateIndex(Index index)
    {
        Index? oldIndex = GetIndexById(index.id);
        if (oldIndex is null) return null;

        oldIndex.id = index.id;
        oldIndex.majorDesignation = index.majorDesignation;
        oldIndex.enrollmentNumber = index.enrollmentNumber;
        oldIndex.yearOfEnrollment = index.yearOfEnrollment;

        _storage.Save(_indexes);
        return oldIndex;
    }

    public Index? RemoveIndex(int id)
    {
        Index? index = GetIndexById(id);
        if (index == null) return null;

        _indexes.Remove(index);
        _storage.Save(_indexes);
        return index;
    }

    private Index? GetIndexById(int id)
    {
        return _indexes.Find(v => v.id == id);
    }

    public List<Index> GetAllIndexes()
    {
        return _indexes;
    }
}
