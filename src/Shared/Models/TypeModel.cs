using Microsoft.CodeAnalysis;

internal readonly record struct TypeModel(
    string SectionName,
    string FullyQualifiedName,

    string? Namespace,
    string Name,

    EquatableList<string> TypeDeclarations
) : IPartialTypeModel
{
    public static TypeModel Create(INamedTypeSymbol type)
    {
        var attribute = type.GetAttributes()
            .First(static a => a.AttributeClass?.ToDisplayString()
            == AttributeNames.RegisterOption);

        var sectionName = attribute.ConstructorArguments.Length > 0
            ? (string?)attribute.ConstructorArguments[0].Value ?? string.Empty
            : string.Empty;

        return new(
            SectionName: sectionName,
            FullyQualifiedName: type.ToDisplayString(FullyQualifiedFormat),

            Namespace: GeneratorUtilities.GetNamespace(type),
            Name: type.Name,

            TypeDeclarations: GeneratorUtilities.GetTypeDeclarations(type)
        );
    }
}
