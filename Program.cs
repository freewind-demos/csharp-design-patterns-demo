using System;
using CsharpDesignPatternsDemo.Patterns;

namespace CsharpDesignPatternsDemo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("  C# 设计模式 Demo - 六种常见设计模式");
            Console.WriteLine("========================================\n");

            // 1. 单例模式
            Console.WriteLine("【1. 单例模式 (Singleton)】");
            Console.WriteLine("确保类只有一个实例，并提供全局访问点");
            var s1 = Singleton.Instance;
            var s2 = Singleton.Instance;
            Console.WriteLine($"  两个变量是否指向同一实例: {ReferenceEquals(s1, s2)}");
            s1.ShowMessage();
            Console.WriteLine();

            // 2. 工厂模式
            Console.WriteLine("【2. 工厂模式 (Factory)】");
            Console.WriteLine("定义创建对象的接口，由子类决定实例化哪个类");
            var factory = new ProductFactory();
            var productA = factory.CreateProduct("A");
            var productB = factory.CreateProduct("B");
            productA.Operation();
            productB.Operation();
            Console.WriteLine();

            // 3. 策略模式
            Console.WriteLine("【3. 策略模式 (Strategy)】");
            Console.WriteLine("定义一系列算法，使它们可以相互替换");
            var context = new PaymentContext(new AlipayStrategy());
            context.Pay(100m);
            context.SetStrategy(new WechatPayStrategy());
            context.Pay(200m);
            context.SetStrategy(new BankCardStrategy());
            context.Pay(300m);
            Console.WriteLine();

            // 4. 观察者模式
            Console.WriteLine("【4. 观察者模式 (Observer)】");
            Console.WriteLine("定义对象间的一对多依赖关系");
            var publisher = new MessagePublisher();
            var userA = new UserA();
            var userB = new UserB();
            publisher.Attach(userA);
            publisher.Attach(userB);
            publisher.SetMessage("新商品上架了！");
            Console.WriteLine();

            // 5. 装饰器模式
            Console.WriteLine("【5. 装饰器模式 (Decorator)】");
            Console.WriteLine("动态给对象添加额外职责，比继承更灵活");
            var coffee = new SimpleCoffee();
            Console.WriteLine($"  {coffee.GetDescription()} - 价格: {coffee.GetCost()}");

            var coffeeWithMilk = new MilkDecorator(coffee);
            Console.WriteLine($"  {coffeeWithMilk.GetDescription()} - 价格: {coffeeWithMilk.GetCost()}");

            var coffeeWithMilkAndSugar = new SugarDecorator(coffeeWithMilk);
            Console.WriteLine($"  {coffeeWithMilkAndSugar.GetDescription()} - 价格: {coffeeWithMilkAndSugar.GetCost()}");

            var iceCoffee = new IceDecorator(new MilkDecorator(new SimpleCoffee()));
            Console.WriteLine($"  {iceCoffee.GetDescription()} - 价格: {iceCoffee.GetCost()}");
            Console.WriteLine();

            // 6. 适配器模式
            Console.WriteLine("【6. 适配器模式 (Adapter)】");
            Console.WriteLine("将不兼容的接口转换为兼容的接口");
            Console.WriteLine("  类适配器:");
            var classAdapter = new ClassAdapter();
            classAdapter.Request();
            Console.WriteLine("  对象适配器:");
            var objectAdapter = new ObjectAdapter(new Adaptee());
            objectAdapter.Request();

            Console.WriteLine("\n========================================");
            Console.WriteLine("  Demo 演示完成！");
            Console.WriteLine("========================================");
        }
    }
}
