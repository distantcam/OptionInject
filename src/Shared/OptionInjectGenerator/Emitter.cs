using System.Collections.Immutable;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;

#if ROSLYN_3
using EmitterContext = Microsoft.CodeAnalysis.GeneratorExecutionContext;
#elif ROSLYN_4
using EmitterContext = Microsoft.CodeAnalysis.SourceProductionContext;
#endif

namespace OptionInject;

[Generator(LanguageNames.CSharp)]
public partial class OptionInjectGenerator
{
    private static class Emitter
    {
        public static void GenerateSource(EmitterContext context,
            (string AssemblyName, ImmutableArray<TypeModel> Types) input)
        {
            if (input.Types.IsDefaultOrEmpty) return;

            var source = new CodeBuilder()
                .AppendHeader()
                .AppendLine();

            var methodName = "Add" + Regex.Replace(input.AssemblyName ?? "", "\\W", "") + "Options";

            source.AppendLine("using global::System;");
            source.AppendLine("using global::Microsoft.Extensions.DependencyInjection;");
            source.AppendLine();

            using (source.StartBlock("namespace Microsoft.Extensions.Hosting"))
            {
                using (source.StartBlock("public static class HostApplicationBuilderExtensions"))
                {
                    using (source.StartBlock($"public static IHostApplicationBuilder {methodName}(IHostApplicationBuilder builder)"))
                    {
                        using (source.StartBlock("if (builder is null)"))
                        {
                            source.AppendLine("throw new ArgumentNullException(\"builder\");");
                        }

                        foreach (var type in input.Types)
                        {
                            if (string.IsNullOrEmpty(type.SectionName))
                                continue;

                            source.AppendLine($"builder.Services.Configure<{type.FullyQualifiedName}>(builder.Configuration.GetSection(\"{type.SectionName}\"));");
                        }

                        source.AppendLine("return builder;");
                    }
                }
            }

            context.AddSource("OptionInject.g.cs", source);
        }
    }
}
