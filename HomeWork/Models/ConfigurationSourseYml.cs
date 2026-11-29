namespace HomeWork.Models;

public class ConfigurationSourseYml : FileConfigurationSource
{
    public override IConfigurationProvider Build(IConfigurationBuilder builder)
    {
        EnsureDefaults(builder);
        return new ConfigurationProviderYml(this);
    }
}
