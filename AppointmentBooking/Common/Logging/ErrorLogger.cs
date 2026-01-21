using System;
using System.IO;
using System.Web;

public static class ErrorLogger
{
    private static readonly string LogPath =
        HttpContext.Current.Server.MapPath("~/App_Data/ErrorLog.txt");

    public static void Log(Exception ex)
    {
        try
        {
            var log = $@"
                        ========================
                        Date: {DateTime.Now}
                        Message: {ex.Message}
                        StackTrace:
                        {ex.StackTrace}
                        ========================";

            File.AppendAllText(LogPath, log);
        }
        catch
        {
            Console.WriteLine("Can't Print in ErrorLog.txt file");
        }
    }
}
