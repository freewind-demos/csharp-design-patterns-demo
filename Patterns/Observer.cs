using System;
using System.Collections.Generic;

namespace CsharpDesignPatternsDemo.Patterns
{
    /// <summary>
    /// 观察者模式 (Observer Pattern)
    /// 定义对象间的一对多依赖关系，当一个对象状态改变时，所有依赖它的对象都会被通知
    /// </summary>

    // 观察者接口
    public interface IObserver
    {
        void Update(string message);
    }

    // 具体观察者：用户A
    public class UserA : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"  [观察者] 用户A 收到通知: {message}");
        }
    }

    // 具体观察者：用户B
    public class UserB : IObserver
    {
        public void Update(string message)
        {
            Console.WriteLine($"  [观察者] 用户B 收到通知: {message}");
        }
    }

    // 主题接口
    public interface ISubject
    {
        void Attach(IObserver observer);
        void Detach(IObserver observer);
        void Notify();
    }

    // 具体主题：消息发布者
    public class MessagePublisher : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private string _message = "";

        public void Attach(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void Detach(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void Notify()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_message);
            }
        }

        public void SetMessage(string message)
        {
            _message = message;
            Console.WriteLine($"  [观察者] 发布新消息: {message}");
            Notify();
        }
    }
}
