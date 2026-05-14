using System;

[Serializable]
public class AuthSendPayLoad
{
    public string uuid;
    // Login
    public string device_identifier;
    public MetaData metaData; 
}

// New helper class for the nested JSON requirement
[Serializable]
public class MetaData
{
    public string device_name;
    public string os;
    public string app_version;
}

// New class for OTP request
[Serializable]
public class OtpSendPayLoad
{
    public string email;
    public int otp; // used only for validation
}