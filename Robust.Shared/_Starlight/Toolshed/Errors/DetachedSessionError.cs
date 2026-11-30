using Robust.Shared.Localization;
using Robust.Shared.Utility;

namespace Robust.Shared.Toolshed.Errors;

public sealed class DetachedSessionError : ConError
{
    public override FormattedMessage DescribeInner()
        => FormattedMessage.FromUnformatted(Loc.GetString("toolshed-error-detached-session"));
}
