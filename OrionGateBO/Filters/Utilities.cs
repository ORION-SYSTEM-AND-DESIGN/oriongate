using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace OrionGateBO.Filters
{
    //https://www.learmoreseekmore.com/2020/05/dotnet-core-session.html
    public static class SessionExtension
    {
        public static void Set<T>(this ISession session, string key, T value)
        {
            session.SetString(key, JsonSerializer.Serialize(value));
        }

        public static T Get<T>(this ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonSerializer.Deserialize<T>(value);
        }
    }
}
