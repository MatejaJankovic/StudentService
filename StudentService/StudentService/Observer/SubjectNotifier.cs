namespace StudentService.Observer
{
    public class SubjectNotifier
    {
        private readonly List<IObserver> _observers = new();

        public void Subscribe(IObserver observer)
        {
            if (observer == null) return;
            if (_observers.Contains(observer)) return;
            _observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            if (observer == null) return;
            _observers.Remove(observer);
        }

        protected void NotifyObservers()
        {
            foreach (var observer in _observers)
                observer.Update();
        }
    }
}
