using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace _31241024675_NguyenThanhNam.Extensions;

public static class SessionExtensions
{
    public static void Set<T>(
        this ISession session,
        string key,
        T value)
    {
        var json = JsonConvert.SerializeObject(
            value,
            new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore
            });

        session.SetString(key, json);
    }

    public static T Get<T>(
        this ISession session,
        string key)
    {
        var json = session.GetString(key);

        if (string.IsNullOrEmpty(json))
        {
            return default;
        }

        return JsonConvert.DeserializeObject<T>(json);
    }
}