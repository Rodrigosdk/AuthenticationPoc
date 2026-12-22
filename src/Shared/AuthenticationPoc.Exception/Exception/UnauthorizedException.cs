using System.Net;

namespace AuthenticationPoc.Exception.Exception;

public class UnauthorizedException(string message) : AuthenticationPocException(message)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.Unauthorized;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
