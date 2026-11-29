using Microsoft.Extensions.Options;

namespace HomeWork.Models;

public class ApplicationInfoService(IOptions<ApplicationOptions> options)
{
    public ApplicationOptions GetProgrammConfig()
    {
        return options.Value;
    }
    
}