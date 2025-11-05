using System.Net;
using System.Text;
using System.Xml;
using Newtonsoft.Json;

namespace WebAPI.Middleware;

public class ResponseTypeMiddleware(RequestDelegate next)
{
    public async Task Invoke(HttpContext context)
    {
        if (HasXmlHeader(context.Request.Headers))
        {
            var originalBodyStream = context.Response.Body;

            try
            {
                var responseBody = new MemoryStream();
                context.Response.Body = responseBody;

                await next(context);

                responseBody.Seek(0, SeekOrigin.Begin);
                var jsonResponse = await new StreamReader(responseBody).ReadToEndAsync();

                if (context.Response.StatusCode == (int)HttpStatusCode.OK)
                {
                    var xmlResponse = ConvertToXml(jsonResponse);
                    if (xmlResponse != jsonResponse)
                    {
                        context.Response.ContentType = "application/xml";
                        var xmlBytes = Encoding.UTF8.GetBytes(xmlResponse);
                        await originalBodyStream.WriteAsync(xmlBytes, 0, xmlBytes.Length);
                        return;
                    }
                }
                
                var jsonBytes = Encoding.UTF8.GetBytes(jsonResponse);
                await originalBodyStream.WriteAsync(jsonBytes, 0, jsonBytes.Length);
            }
            finally
            {
                context.Response.Body = originalBodyStream;
            }
        }
        else
        {
            await next(context);
        }
    }

    private bool HasXmlHeader(IHeaderDictionary headers)
    {
        if (!headers.TryGetValue("Accept", out var acceptHeader)) 
            return false;
        
        var accept = acceptHeader[0];
        return accept != null && accept.Contains("application/xml");
    }

    private string ConvertToXml(string json)
    {
        var doc = JsonConvert.DeserializeXmlNode(json, "response");
        return doc?.OuterXml ?? json;
    }
}