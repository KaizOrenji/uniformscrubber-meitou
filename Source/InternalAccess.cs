using System;
[assembly: System.Runtime.CompilerServices.IgnoresAccessChecksTo("MeitouClient")]
[assembly: System.Runtime.CompilerServices.IgnoresAccessChecksTo("Meitou.Simulation")]
[assembly: System.Runtime.CompilerServices.IgnoresAccessChecksTo("Meitou.Data")]
[assembly: System.Runtime.CompilerServices.IgnoresAccessChecksTo("Meitou.Core")]
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    internal sealed class IgnoresAccessChecksToAttribute(string assemblyName) : Attribute
    {
        public string AssemblyName { get; } = assemblyName;
    }
}
