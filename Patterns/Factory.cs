using System;

namespace CsharpDesignPatternsDemo.Patterns
{
    /// <summary>
    /// 工厂模式 (Factory Pattern)
    /// 定义一个创建对象的接口，但由子类决定实例化哪个类
    /// </summary>

    // 产品接口
    public interface IProduct
    {
        void Operation();
    }

    // 具体产品 A
    public class ConcreteProductA : IProduct
    {
        public void Operation()
        {
            Console.WriteLine("  [工厂] 具体产品A: 执行操作");
        }
    }

    // 具体产品 B
    public class ConcreteProductB : IProduct
    {
        public void Operation()
        {
            Console.WriteLine("  [工厂] 具体产品B: 执行操作");
        }
    }

    // 抽象工厂
    public interface IProductFactory
    {
        IProduct CreateProduct(string type);
    }

    // 具体工厂
    public class ProductFactory : IProductFactory
    {
        public IProduct CreateProduct(string type)
        {
            return type switch
            {
                "A" => new ConcreteProductA(),
                "B" => new ConcreteProductB(),
                _ => throw new ArgumentException($"未知产品类型: {type}")
            };
        }
    }
}
