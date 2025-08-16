using System;
using System.Collections.Generic;
using System.Linq;
using StudentService.Model;
using StudentService.Observer;
using StudentService.Serialization;

namespace StudentService.DAO
{
    public class StudentDAO
    {
        private readonly Storage<Student> _storage = new("students.txt");
        private readonly List<IObserver> _observers = new();
        private readonly List<Student> _cache;

        public StudentDAO()
        {
            _cache = _storage.Load();
        }

        private void Persist() => _storage.Save(_cache);
        private void Notify()
        {
            foreach (var o in _observers) o.Update();
        }


        public List<Student> All() => _cache.Select(Clone).ToList();

        public List<Student> All(Func<Student, bool>? predicate)
            => predicate is null ? All() : _cache.Where(predicate).Select(Clone).ToList();

        public Student Add(Student s)
        {
  
            s.Id = _cache.Count == 0 ? 1 : _cache.Max(x => x.Id) + 1;
            _cache.Add(s);
            Persist();
            Notify();
            return s;
        }

        public Student? Remove(int id)
        {
            var existing = _cache.FirstOrDefault(s => s.Id == id);
            if (existing == null) return null;

            _cache.Remove(existing);
            Persist();
            Notify();
            return existing;
        }

        public Student? Update(Student s)
        {
            var i = _cache.FindIndex(x => x.Id == s.Id);
            if (i < 0) return null;

            _cache[i] = s;
            Persist();
            Notify();
            return s;
        }

        public Student? FindById(int id)
            => _cache.FirstOrDefault(s => s.Id == id)?.Let(Clone);


        public void Subscribe(IObserver observer)
        {
            if (!_observers.Contains(observer)) _observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
        }


        private static Student Clone(Student s)
        {
            return new Student(
                s.Surname,
                s.Name,
                s.BDate,
                s.Address,
                s.PhoneNumber,
                s.Email,
                s.Index,
                s.CurrentYear,
                s.Status)
            {
                Id = s.Id,
                AvgGrade = s.AvgGrade,
                PassedExams = new System.Collections.ObjectModel.ObservableCollection<Grade>(s.PassedExams),
                FailedExams = s.FailedExams.ToList()
            };
        }
    }

    internal static class Opt
    {
        public static TOut? Let<TIn, TOut>(this TIn? x, Func<TIn, TOut> f) where TIn : class
            => x is null ? default : f(x);
    }
}
