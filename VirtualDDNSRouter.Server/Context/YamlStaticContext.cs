using VirtualDDNSRouter.Server.Models;
using YamlDotNet.Serialization;

namespace VirtualDDNSRouter.Server.Context;

[YamlStaticContext]
[YamlSerializable(typeof(Rule))]
public partial class YamlStaticContext : YamlDotNet.Serialization.StaticContext
{
}