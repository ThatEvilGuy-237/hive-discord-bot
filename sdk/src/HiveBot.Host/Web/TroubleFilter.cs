using System.Net;
using Hive.Client;
using HiveBot.DiscordNet.Lines;
using HiveBot.Hive;
using HiveBot.Host.Panel;
using HiveBot.Settings;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HiveBot.Host.Web;

public sealed class TroubleFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not (PanelRefusedException or SettingRefusedException or DiscordRefusedException or HiveRefusedException or HiveUnreachableException or NoHiveException or InvalidDataException))
        {
            return;
        }

        string words = context.Exception is HiveRefusedException { Status: HttpStatusCode.Unauthorized } ? "The Hive does not know this key. Make a new one there under Settings." : context.Exception.Message;
        ObjectResult result = new ObjectResult(new ProblemCard(words));
        result.StatusCode = StatusCodes.Status400BadRequest;
        context.Result = result;
        context.ExceptionHandled = true;
    }
}
