using System.Net;

namespace AuthenticationPoc.Exception.Exception;

public abstract class AuthenticationPocException(string message) : System.Exception(message)
{
    public abstract HttpStatusCode GetStatusCode();
    public abstract List<string> GetErrorMessages();
}
