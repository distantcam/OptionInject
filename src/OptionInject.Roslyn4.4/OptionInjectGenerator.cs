using Microsoft.CodeAnalysis;

namespace OptionInject;

public sealed partial class OptionInjectGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var assemblyName = context.CompilationProvider
            .Select(static (c, ct) => c.AssemblyName ?? "")
            .WithTrackingName(TrackingNames.AssemblyName);

        var types = context.SyntaxProvider.ForAttributeWithMetadataName(
            AttributeNames.RegisterOption,
            GeneratorUtilities.IsTypeDeclarationWithAttributes,
            static (c, ct) => TypeModel.Create((INamedTypeSymbol)c.TargetSymbol))
        .Where(static t => t.SectionName.Length > 0)
        .WithTrackingName(TrackingNames.TypeModels)
        .Collect();

        context.RegisterSourceOutput(assemblyName.Combine(types), Emitter.GenerateSource);
    }
}
