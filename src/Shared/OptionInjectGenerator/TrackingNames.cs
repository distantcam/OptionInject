namespace OptionInject;

public partial class OptionInjectGenerator
{
    public static class TrackingNames
    {
        public static string AssemblyName => nameof(AssemblyName);
        public static string TypeModels => nameof(TypeModels);

        public static IReadOnlyCollection<string> AllTrackers { get; } = [
            AssemblyName,
            TypeModels,
        ];
    }
}
