namespace HomeWork.Models;

public static class ConfigurationBuilderExtensions
{
    public static IConfigurationBuilder AddYamlFile(
        this IConfigurationBuilder builder, string path, bool optional = false)
    {
        var source = new ConfigurationSourseYml
        {
            Path = path,
            Optional = optional
        };

        source.ResolveFileProvider();
        return builder.Add(source);
    }
}
