using System.Diagnostics;
using static System.AttributeTargets;

namespace OptionInject;

[AttributeUsage(Class, Inherited = false)]
[Conditional("OPTIONINJECT_USAGES")]
public sealed class RegisterOptionAttribute(string sectionName) : Attribute
{
    public string SectionName { get; } = sectionName;
}
