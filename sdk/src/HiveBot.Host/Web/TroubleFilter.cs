using System.Net;
using Hive.Client;
using HiveBot.Host.Panel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HiveBot.Host.Web;

public sealed class TroubleFilter : IExceptionFilter
{
    private const string UnknownKey = "The Hive does not know this key. Make a new one there under Settings.";

    public void OnException(ExceptionContext context)
    {
        if (!IsForPeople(context.Exception))
        {
            return;
        }

        ObjectResult result = new ObjectResult(new ProblemCard(WriteFor(context.Exception)));
        result.StatusCode = StatusCodes.Status400BadRequest;
        context.Result = result;
        context.ExceptionHandled = true;
    }

    private static bool IsForPeople(Exception problem)
    {
        return problem is RefusedException or HiveRefusedException or HiveUnreachableException or InvalidDataException;
    }

    private static string WriteFor(Exception problem)
    {
        bool isUnknownKey = problem is HiveRefusedException refused && refused.Status == HttpStatusCode.Unauthorized;
        return isUnknownKey ? UnknownKey : problem.Message;
    }
}
