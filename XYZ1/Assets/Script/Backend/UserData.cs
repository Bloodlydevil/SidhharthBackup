using Newtonsoft.Json.Linq;
using System;

[Serializable]
public class UserData
{
    public string id;
    public string type;
    public string value;
    public string createdAt;
    public string updatedAt;

    public UserData(JToken token)
    {
        id = token["id"]?.ToString();
        type = token["type"]?.ToString();
        value = token["value"]?.ToString();
        createdAt = token["createdAt"]?.ToString();
        updatedAt = token["updatedAt"]?.ToString();
    }
}

