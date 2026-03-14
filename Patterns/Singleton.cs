using System;

namespace CsharpDesignPatternsDemo.Patterns
{
    /// <summary>
    /// 单例模式 (Singleton Pattern)
    /// 确保一个类只有一个实例，并提供一个全局访问点
    /// </summary>
    public class Singleton
    {
        // 使用 volatile 和 Lazy<T> 实现线程安全的单例
        private static readonly Lazy<Singleton> _instance = new Lazy<Singleton>(() => new Singleton());

        // 私有构造函数，防止外部实例化
        private Singleton()
        {
            Console.WriteLine("  [单例] 实例已创建");
        }

        // 全局访问点
        public static Singleton Instance => _instance.Value;

        // 示例方法
        public void ShowMessage()
        {
            Console.WriteLine("  [单例] 这是单例实例的方法");
        }
    }
}
