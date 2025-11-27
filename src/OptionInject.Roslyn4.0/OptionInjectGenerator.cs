using Microsoft.CodeAnalysis;

namespace OptionInject;

public sealed partial class OptionInjectGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var assemblyName = context.CompilationProvider
            .Select(static (c, ct) => c.AssemblyName ?? "");

        var types = context.SyntaxProvider.CreateSyntaxProvider(
            GeneratorUtilities.IsTypeDeclarationWithAttributes,
            GeneratorUtilities.GetSymbol<INamedTypeSymbol>)
        .Where(static x => GeneratorUtilities.HasAttribute(x, AttributeNames.RegisterOption))
        .Select(static (x, _) => TypeModel.Create(x!))
        .Where(static t => t.SectionName.Length > 0)
        .Collect();

        context.RegisterSourceOutput(assemblyName.Combine(types), Emitter.GenerateSource);
    }
}
