using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    public class LearningEvents : IDemo, INotable
    {
        public string Note { get; } = "Event is a delegate that can be invoked only by its owner. Others can only subscribe (+=) and unsubscribe (-=).";

        private event EventHandler OnTest;

        private event EventHandler<CustomEventArgs> OnTestCustomEventArgs;

        private event EventHandler<CustomEventArgs> _OnTestCustomEventArgsWithAddAndRemove;

        public event EventHandler<CustomEventArgs> OnTestCustomEventArgsWithAddAndRemove
        {
            add
            {
                _OnTestCustomEventArgsWithAddAndRemove = (EventHandler<CustomEventArgs>)System.Delegate.Combine(value, _OnTestCustomEventArgsWithAddAndRemove);
            }
            remove
            {
                _OnTestCustomEventArgsWithAddAndRemove = (EventHandler<CustomEventArgs>)System.Delegate.Remove(value, _OnTestCustomEventArgsWithAddAndRemove);
            }
        }

        public class CustomEventArgs : EventArgs
        {
            public string Name { get; set; }
        }

        private void Start()
        {
            OnTest += LearningEvents_OnTest1;
            OnTest += LearningEvents_OnTest2;
            OnTestCustomEventArgs += LearningEvents_OnTestCustomEventArgs;
        }

        private void LearningEvents_OnTestCustomEventArgs(object sender, CustomEventArgs e)
        {
            Console.WriteLine($"Custom event args: {e.Name}");
        }

        private void LearningEvents_OnTest1(object sender, EventArgs e)
        {
            Console.WriteLine("OnTest1");
        }

        private void LearningEvents_OnTest2(object sender, EventArgs e)
        {
            Console.WriteLine("OnTest2");
        }

        private void Update()
        {
            if (true == true)
            {
                OnTest?.Invoke(this, EventArgs.Empty);
                OnTestCustomEventArgs?.Invoke(this, new CustomEventArgs { Name = "test" });
            }
        }

        public void Demo()
        {
            Start();
            Update();
            DoAddAndRemoveExample();
            DoPublisherExample();
        }

        private void DoAddAndRemoveExample()
        {
            OnTestCustomEventArgsWithAddAndRemove += LearningEvents_OnTestCustomEventArgs; // wywołuje add
            _OnTestCustomEventArgsWithAddAndRemove?.Invoke(this, new CustomEventArgs { Name = "add and remove" });

            OnTestCustomEventArgsWithAddAndRemove -= LearningEvents_OnTestCustomEventArgs; // wywołuje remove
            Console.WriteLine($"No subscribers: {_OnTestCustomEventArgsWithAddAndRemove is null}");
        }

        private void DoPublisherExample()
        {
            Thermometer thermometer = new();
            EventHandler<TemperatureChangedEventArgs> handler =
                (sender, e) => Console.WriteLine($"Temperature: {e.OldValue} -> {e.NewValue}");

            thermometer.TemperatureChanged += handler;
            thermometer.Temperature = 20;
            thermometer.Temperature = 20; // bez zmiany - bez zdarzenia

            // Wydawca trzyma referencję do subskrybenta. Brak odpięcia to częsta przyczyna wycieków pamięci.
            thermometer.TemperatureChanged -= handler;
            thermometer.Temperature = 30;

            // thermometer.TemperatureChanged(...) - nie skompiluje się, wywołać może tylko klasa Thermometer.
        }

        private class TemperatureChangedEventArgs : EventArgs
        {
            public int OldValue { get; init; }
            public int NewValue { get; init; }
        }

        private class Thermometer
        {
            private int _temperature;

            public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;

            public int Temperature
            {
                get => _temperature;
                set
                {
                    if (_temperature == value) return;
                    TemperatureChangedEventArgs args = new() { OldValue = _temperature, NewValue = value };
                    _temperature = value;
                    OnTemperatureChanged(args);
                }
            }

            // Konwencja: metoda protected virtual On<Zdarzenie>, żeby klasa pochodna mogła zmienić zachowanie.
            protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
            {
                TemperatureChanged?.Invoke(this, e);
            }
        }
    }
}