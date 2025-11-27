using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace OptionInject;

public sealed partial class OptionInjectGenerator : ISourceGenerator
{
    private sealed class SyntaxContextReceiver(CancellationToken cancellationToken) : ISyntaxContextReceiver
    {
        public List<TypeModel>? TypeModels { get; private set; }

        public void OnVisitSyntaxNode(GeneratorSyntaxContext context)
        {
            INamedTypeSymbol? type;
            if (GeneratorUtilities.IsTypeDeclarationWithAttributes(context.Node, cancellationToken)

                && (type = GeneratorUtilities.GetSymbol<INamedTypeSymbol>(context, cancellationToken)) != null

                && GeneratorUtilities.HasAttribute(type, AttributeNames.RegisterOption))
            {
                (TypeModels ??= []).Add(TypeModel.Create(type));
            }
        }
    }

    public void Initialize(GeneratorInitializationContext context)
    {
        context.RegisterForSyntaxNotifications(static () =>
            new SyntaxContextReceiver(CancellationToken.None));
    }

    public void Execute(GeneratorExecutionContext context)
    {
        if (context.SyntaxContextReceiver is not SyntaxContextReceiver receiver
            || receiver.TypeModels == null)
            return;

        var validTypes = receiver.TypeModels
            .Where(static t => t.SectionName.Length > 0)
            .ToImmutableArray();

        var assemblyName = context.Compilation.AssemblyName ?? "";

        Emitter.GenerateSource(context, (assemblyName, validTypes));
    }
}
