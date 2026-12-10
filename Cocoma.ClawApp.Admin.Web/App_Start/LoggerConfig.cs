using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web.Http;
using System.Web.Http.ExceptionHandling;
using Newtonsoft.Json.Serialization;
using NLog;

namespace Cocoma.ClawApp.Admin.Web
{
    public static class LoggerConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.Services.Add(typeof(IExceptionLogger), new NLogExceptionLogger());
        }
    }

    public class NLogExceptionLogger : ExceptionLogger
    {
        private static readonly Logger Nlog = LogManager.GetCurrentClassLogger();
        public override void Log(ExceptionLoggerContext context)
        {
            Nlog.Log(LogLevel.Error, context.Exception);
        }

        //private static string RequestToString(HttpRequestMessage request)
        //{
        //    var message = new StringBuilder();
        //    if (request.Method != null)
        //        message.Append(request.Method);

        //    if (request.RequestUri != null)
        //        message.Append(" ").Append(request.RequestUri);

        //    return message.ToString();
        //}
    }
}
