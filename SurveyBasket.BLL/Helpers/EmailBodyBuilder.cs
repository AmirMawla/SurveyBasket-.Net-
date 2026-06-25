using System.Reflection;

namespace SurveyBasket.Helpers;

public static class EmailBodyBuilder
{
    public static string GenerateEmailBody(string template, Dictionary<string, string> templateModel)
    {
        var assemblyLocation = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        var templatePath = Path.Combine(assemblyLocation!, "Templates", $"{template}.html");
        
        using var streamReader = new StreamReader(templatePath);
        var body = streamReader.ReadToEnd();

        foreach (var item in templateModel)
            body = body.Replace(item.Key, item.Value);

        return body;
    }
}