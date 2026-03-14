using System;

namespace CsharpDesignPatternsDemo.Patterns
{
    /// <summary>
    /// 装饰器模式 (Decorator Pattern)
    /// 动态地给一个对象添加一些额外的职责，比继承更灵活
    /// </summary>

    // 组件接口
    public interface ICoffee
    {
        string GetDescription();
        decimal GetCost();
    }

    // 具体组件：基础咖啡
    public class SimpleCoffee : ICoffee
    {
        public string GetDescription() => "原味咖啡";

        public decimal GetCost() => 10.0m;
    }

    // 抽象装饰器
    public abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;

        protected CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }

        public virtual string GetDescription() => _coffee.GetDescription();
        public virtual decimal GetCost() => _coffee.GetCost();
    }

    // 具体装饰器：加牛奶
    public class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + " + 牛奶";
        public override decimal GetCost() => _coffee.GetCost() + 3.0m;
    }

    // 具体装饰器：加糖
    public class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + " + 糖";
        public override decimal GetCost() => _coffee.GetCost() + 1.0m;
    }

    // 具体装饰器：加冰
    public class IceDecorator : CoffeeDecorator
    {
        public IceDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => _coffee.GetDescription() + " + 冰";
        public override decimal GetCost() => _coffee.GetCost() + 2.0m;
    }
}
