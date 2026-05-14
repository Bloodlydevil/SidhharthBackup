using Newtonsoft.Json.Linq;
using System;

[Serializable]
public class AuthResponce
{
    public UserData user;
    public string accessToken;

    public AuthResponce(JToken token)
    {
        accessToken = token["user"]["id"]?.ToString();
        user = new UserData(token["user"]);
    }
}
