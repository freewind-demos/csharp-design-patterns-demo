# C# 设计模式 Demo

## 简介

本项目展示了 C# 中六种最常用的设计模式：单例模式、工厂模式、策略模式、观察者模式、装饰器模式和适配器模式。通过简洁的代码示例，帮助理解每种模式的原理和应用场景。

## 基本原理

设计模式是软件工程中反复出现的问题的解决方案，是经过总结的编码经验。使用设计模式可以：

- 提高代码的可维护性和可扩展性
- 增加代码的复用性
- 使代码更加优雅和易读

本 Demo 包含的六种模式都属于 GoF（ Gang of Four，四人帮）设计模式分类中的创建型、结构型和行为型模式。

## 启动和使用

### 环境要求
- .NET 6.0 或更高版本
- 代码编辑器（推荐 VS Code 或 Rider）

### 安装和运行

```bash
# 克隆项目后，进入目录
cd csharp-design-patterns-demo

# 运行项目
dotnet run
```

## 教程

### 1. 单例模式 (Singleton)

单例模式确保一个类只有一个实例，并提供一个全局访问点。这在需要共享资源（如配置管理器、数据库连接池）时非常有用。

**实现要点：**
- 私有构造函数：防止外部直接实例化
- 静态实例：通过 Lazy<T> 实现线程安全的延迟初始化
- 公共静态方法：提供全局访问点

```csharp
private static readonly Lazy<Singleton> _instance = new Lazy<Singleton>(() => new Singleton());

public static Singleton Instance => _instance.Value;
```

**适用场景：** 配置管理器、日志记录器、缓存管理器

---

### 2. 工厂模式 (Factory)

工厂模式定义了一个创建对象的接口，但由子类决定实例化哪个类。这样可以将对象的创建与使用分离，降低耦合度。

**实现要点：**
- 产品接口：定义产品的通用行为
- 具体产品：实现产品接口的具体类
- 工厂接口：定义创建产品的方法
- 具体工厂：实现创建具体产品的方法

```csharp
public interface IProductFactory
{
    IProduct CreateProduct(string type);
}

public IProduct CreateProduct(string type)
{
    return type switch
    {
        "A" => new ConcreteProductA(),
        "B" => new ConcreteProductB(),
        _ => throw new ArgumentException(...)
    };
}
```

**适用场景：** 对象创建逻辑复杂、需要根据条件创建不同对象

---

### 3. 策略模式 (Strategy)

策略模式定义了一系列算法，把它们一个个封装起来，使它们可以相互替换。这使得算法可以独立于客户端而变化。

**实现要点：**
- 策略接口：定义算法的通用接口
- 具体策略：实现具体的算法
- 上下文类：持有策略引用，可在运行时切换策略

```csharp
public interface IPaymentStrategy
{
    void Pay(decimal amount);
}

public class PaymentContext
{
    private IPaymentStrategy _strategy;

    public void SetStrategy(IPaymentStrategy strategy)
    {
        _strategy = strategy;
    }
}
```

**适用场景：** 多种支付方式、排序算法、压缩算法等需要灵活切换的场景

---

### 4. 观察者模式 (Observer)

观察者模式定义了对象间的一对多依赖关系，当一个对象状态改变时，所有依赖它的对象都会被自动通知。

**实现要点：**
- 观察者接口：定义接收通知的方法
- 具体观察者：实现观察者接口
- 主题接口：定义添加、移除观察者和通知的方法
- 具体主题：维护观察者列表，状态变化时通知

```csharp
public interface IObserver
{
    void Update(string message);
}

public class MessagePublisher : ISubject
{
    private List<IObserver> _observers = new List<IObserver>();

    public void Notify()
    {
        foreach (var observer in _observers)
            observer.Update(_message);
    }
}
```

**适用场景：** 事件处理系统、消息推送、GUI 事件监听

---

### 5. 装饰器模式 (Decorator)

装饰器模式动态地给一个对象添加一些额外的职责，比继承更灵活。它允许在不修改原有类的情况下扩展功能。

**实现要点：**
- 组件接口：定义对象的基本接口
- 具体组件：实现组件接口的基本对象
- 抽象装饰器：持有组件引用，继承组件接口
- 具体装饰者：添加额外的职责

```csharp
public abstract class CoffeeDecorator : ICoffee
{
    protected ICoffee _coffee;

    public virtual decimal GetCost() => _coffee.GetCost();
}

public class MilkDecorator : CoffeeDecorator
{
    public override decimal GetCost() => _coffee.GetCost() + 3.0m;
}
```

**适用场景：** 为对象动态添加功能（如咖啡加料、文件流缓冲）

---

### 6. 适配器模式 (Adapter)

适配器模式将一个类的接口转换成客户期望的另一个接口，使原本不兼容的类可以合作。

**实现要点：**
- 目标接口：客户端期望的接口
- 适配者：需要被适配的类
- 适配器：实现目标接口，调用适配者的方法
- 类适配器：通过继承实现
- 对象适配器：通过组合实现

```csharp
public class ObjectAdapter : ITarget
{
    private readonly Adaptee _adaptee;

    public void Request()
    {
        _adaptee.SpecificRequest();
    }
}
```

**适用场景：** 整合遗留代码、第三方库接口不兼容

---

## 关键代码详解

### Program.cs 入口文件

程序入口展示了每种模式的基本用法：

1. **单例模式**：获取两次实例，验证是同一对象
2. **工厂模式**：通过工厂创建不同产品
3. **策略模式**：在支付场景中切换不同支付策略
4. **观察者模式**：发布消息，两个观察者都收到通知
5. **装饰器模式**：咖啡层层加料，价格累加
6. **适配器模式**：通过适配器调用不兼容的方法

### Patterns 目录结构

```
Patterns/
├── Singleton.cs  # 单例模式
├── Factory.cs    # 工厂模式
├── Strategy.cs   # 策略模式
├── Observer.cs   # 观察者模式
├── Decorator.cs  # 装饰器模式
└── Adapter.cs    # 适配器模式
```

每个文件都包含详细的中文注释，解释模式的核心概念和实现细节。
