using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.Razor.Language;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace BlazorServerAplikace
{
    public class RuntimeComponentCompiler
    {
        public Type CompileRazorComponent(string razorCode, string componentName)
        {
            // AUTOMATICKÝ IMPORT: Přidáme základní jmenné prostory
            string plnyRazorKod = "@using System\n" +
                                  "@using Microsoft.AspNetCore.Components\n" +
                                  "@using Microsoft.AspNetCore.Components.Web\n" + 
                                  razorCode;

            var fileSystem = RazorProjectFileSystem.Create(".");
            
            // Použijeme standardní konfiguraci
            var engine = RazorProjectEngine.Create(RazorConfiguration.Default, fileSystem, builder =>
            {
                builder.SetNamespace("AspNetCoreGeneratedDocument");
            });

            // Vytvoření virtuálního souboru
            var projectItem = new MemoryRazorProjectItem("/Components", $"{componentName}.razor", plnyRazorKod);
            
            // Generování C# kódu z Razoru
            var codeDocument = engine.Process(projectItem);
            string csharpCode = codeDocument.GetCSharpDocument().GeneratedCode;

            // Nastavení Roslyn kompilátoru
            var syntaxTree = CSharpSyntaxTree.ParseText(csharpCode);
            string assemblyName = $"RuntimeAssembly_{Guid.NewGuid():N}";

            var references = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Select(a => MetadataReference.CreateFromFile(a.Location))
                .Cast<MetadataReference>()
                .ToList();

            var compilation = CSharpCompilation.Create(assemblyName)
                .WithOptions(new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                .AddReferences(references)
                .AddSyntaxTrees(syntaxTree);

            // Kompilace do paměti
            using var ms = new MemoryStream();
            var result = compilation.Emit(ms);

            if (!result.Success)
            {
                var failures = string.Join("\n", result.Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error)
                    .Select(d => d.GetMessage()));
                throw new Exception($"Kompilace selhala:\n{failures}");
            }

            ms.Seek(0, SeekOrigin.Begin);
            var assembly = Assembly.Load(ms.ToArray());
            
            // Robustní vyhledání typu v zkompilované assembly
            var componentType = assembly.GetType($"AspNetCoreGeneratedDocument.{componentName}")
                                ?? assembly.GetTypes().FirstOrDefault(t => t.Name == componentName)
                                ?? assembly.GetTypes().FirstOrDefault(t => t.Name.Contains("Generated"))
                                ?? assembly.GetTypes().FirstOrDefault();

            if (componentType == null)
            {
                throw new Exception("V zkompilované assembly se nenachází absolutně žádný typ/třída.");
            }

            return componentType;
        }
    }

    // Pomocná třída pro simulaci souboru v paměti
    public class MemoryRazorProjectItem : RazorProjectItem
    {
        private readonly byte[] _contentBytes;

        public MemoryRazorProjectItem(string basePath, string filePath, string content)
        {
            BasePath = basePath;
            FilePath = filePath;
            _contentBytes = Encoding.UTF8.GetBytes(content);
        }

        public override string BasePath { get; }
        public override string FilePath { get; }
        public override bool Exists => true;
        public override string PhysicalPath => null;

        public override Stream Read() => new MemoryStream(_contentBytes);
    }
}
