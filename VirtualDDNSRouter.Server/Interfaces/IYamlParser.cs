namespace VirtualDDNSRouter.Server.Interfaces;

public interface IYamlParser
{
    Task<List<Models.Rule>> GetRules();
}