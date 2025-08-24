using YamlDotNet.Serialization;

namespace VirtualDDNSRouter.Client.Context;

[YamlStaticContext]
[YamlSerializable(typeof(Settings))]
public partial class YamlStaticContextClient : StaticContext
{
}