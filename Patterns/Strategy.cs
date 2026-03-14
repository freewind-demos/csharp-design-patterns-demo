using System;

namespace CsharpDesignPatternsDemo.Patterns
{
    /// <summary>
    /// 策略模式 (Strategy Pattern)
    /// 定义一系列算法，把它们一个个封装起来，使它们可以相互替换
    /// </summary>

    // 策略接口
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    // 具体策略：支付宝支付
    public class AlipayStrategy : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"  [策略] 使用支付宝支付: {amount:C}");
        }
    }

    // 具体策略：微信支付
    public class WechatPayStrategy : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"  [策略] 使用微信支付: {amount:C}");
        }
    }

    // 具体策略：银行卡支付
    public class BankCardStrategy : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"  [策略] 使用银行卡支付: {amount:C}");
        }
    }

    // 上下文类
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;

        public PaymentContext(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void SetStrategy(IPaymentStrategy strategy)
        {
            _strategy = strategy;
        }

        public void Pay(decimal amount)
        {
            _strategy.Pay(amount);
        }
    }
}
