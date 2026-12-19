namespace Test1.Enums
{
    [Flags]
    public enum UserTypeEnum : byte
    {
        none = 0,
        Specialist = 1,
        User =2,
        Survivor =4
    }
}
