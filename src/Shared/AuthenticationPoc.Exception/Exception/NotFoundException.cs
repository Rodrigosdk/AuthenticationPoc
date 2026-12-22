using System.Net;

namespace AuthenticationPoc.Exception.Exception;

public class NotFoundException(string message) : AuthenticationPocException(message)
{
    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.NotFound;
    }

    public override List<string> GetErrorMessages()
    {
        return [Message];
    }
}
