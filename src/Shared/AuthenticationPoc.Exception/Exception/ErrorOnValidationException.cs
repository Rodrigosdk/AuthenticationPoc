using System.Net;

namespace AuthenticationPoc.Exception.Exception;

public class ErrorOnValidationException(List<string> errors) : AuthenticationPocException(string.Join("; ", errors))
{
    public ErrorOnValidationException(string error) : this([error])
    {
    }

    public override HttpStatusCode GetStatusCode()
    {
        return HttpStatusCode.BadRequest;
    }

    public override List<string> GetErrorMessages()
    {
        return errors;
    }
}
