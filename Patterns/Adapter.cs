using System;

namespace CsharpDesignPatternsDemo.Patterns
{
    /// <summary>
    /// 适配器模式 (Adapter Pattern)
    /// 将一个类的接口转换成客户期望的另一个接口，使原本不兼容的类可以合作
    /// </summary>

    // 目标接口（客户端期望的接口）
    public interface ITarget
    {
        void Request();
    }

    // 适配者类（需要被适配的类）
    public class Adaptee
    {
        public void SpecificRequest()
        {
            Console.WriteLine("  [适配器] 被适配者执行特定操作");
        }
    }

    // 类适配器（通过继承实现）
    public class ClassAdapter : Adaptee, ITarget
    {
        public void Request()
        {
            Console.WriteLine("  [适配器] 类适配器: 转换接口...");
            SpecificRequest();
        }
    }

    // 对象适配器（通过组合实现）
    public class ObjectAdapter : ITarget
    {
        private readonly Adaptee _adaptee;

        public ObjectAdapter(Adaptee adaptee)
        {
            _adaptee = adaptee;
        }

        public void Request()
        {
            Console.WriteLine("  [适配器] 对象适配器: 转换接口...");
            _adaptee.SpecificRequest();
        }
    }
}
