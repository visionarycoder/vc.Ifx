using System.Reflection;

namespace vc.Ifx.UnitTests.Architecture;

[TestClass]
public sealed class InterceptorOrderTests
{
    [TestMethod]
    public void EveryBuiltInInterceptorDeclaresItsOwnPublicOrder()
    {
        var policies = typeof(IInterceptor).Assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract && type.GetInterfaces().Contains(typeof(IInterceptor)))
            .ToArray();

        Assert.IsTrue(policies.Length > 0);
        foreach (var policy in policies)
        {
            var order = policy.GetProperty(nameof(IInterceptor.Order),
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            Assert.IsNotNull(order, policy.FullName);
            Assert.AreEqual(typeof(int), order.PropertyType, policy.FullName);
            Assert.IsTrue(order.GetMethod?.IsPublic == true, policy.FullName);
            Assert.AreEqual(0, order.GetIndexParameters().Length, policy.FullName);
        }
    }
}
