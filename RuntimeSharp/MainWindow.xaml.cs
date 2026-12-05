
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using System.IO;
using System.Reflection;
using System.Windows;

namespace RuntimeSharp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ExecuteCode_Click(object sender, RoutedEventArgs e)
    {
        string code = """
            using System.Windows;
            using System.Windows.Controls;

            public class DynamicWindow : Window
            {
                public DynamicWindow()
                {
                    Title = "RuntimeSharp Dynamic Window";
                    Width = 400;
                    Height = 300;

                    var panel = new StackPanel
                    {
                        Margin = new Thickness(20)
                    };

                    var text = new TextBlock
                    {
                        Text = "Hello from RuntimeSharp!",
                        FontSize = 20,
                        Margin = new Thickness(0, 0, 0, 15)
                    };

                    var button = new Button
                    {
                        Content = "Click Me",
                        Width = 120,
                        Height = 35
                    };

                    button.Click += (s, e) =>
                    {
                        MessageBox.Show("Executed dynamically compiled code!");
                    };

                    panel.Children.Add(text);
                    panel.Children.Add(button);

                    Content = panel;
                }
            }
            """;

        var syntax = CSharpSyntaxTree.ParseText(code);

        var trustedAssemblies = ((string)AppContext.GetData(
            "TRUSTED_PLATFORM_ASSEMBLIES")!)
            .Split(Path.PathSeparator);

        var references = trustedAssemblies
            .Select(path => MetadataReference.CreateFromFile(path));

        var compilation = CSharpCompilation.Create(
            "DynamicWpf",
            new[] { syntax },
            references,
            new CSharpCompilationOptions(
                OutputKind.DynamicallyLinkedLibrary));

        using var stream = new MemoryStream();

        var result = compilation.Emit(stream);

        if (!result.Success)
        {
            MessageBox.Show(string.Join("\n",
                result.Diagnostics
                    .Where(d => d.Severity == DiagnosticSeverity.Error)));
            return;
        }

        stream.Position = 0;

        var assembly = Assembly.Load(stream.ToArray());

        var type = assembly.GetType("DynamicWindow");

        var window = (Window)Activator.CreateInstance(type)!;

        window.Show();
    }
}
