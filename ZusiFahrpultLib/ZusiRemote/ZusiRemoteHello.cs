namespace ZusiFahrpultLib.ZusiRemote
{
    public enum ZusiRemoteClientType
    {
        Zusi = 1,
        Fahrpult = 2
    }

    sealed class ZusiRemoteHello : ZusiRemoteControlNode
    {
        public ZusiRemoteClientType ClientType => GetValue<ZusiRemoteClientType>(1);
        public string ClientName => GetValue<string>(2);
        public string ClientVersion => GetValue<string>(3);

        //---------------------------------------------------------------------
        public ZusiRemoteHello(string clientString, string clientVersion)
            : this(ZusiRemoteClientType.Fahrpult, clientString, clientVersion)
        { }

        //---------------------------------------------------------------------
        public ZusiRemoteHello(ZusiRemoteClientType clientType, string clientName, string clientVersion)
            : base((int)ZCommands.Hello)
        {
            // protocol version
            AddChild(new ZusiRemoteControlAttribute<ushort>(1, 2));
            // client type
            AddChild(new ZusiRemoteControlAttribute<ushort>(2, (ushort)clientType));
            // client identifier
            AddChild(new ZusiRemoteControlAttributeString(3, clientName));
            // client version
            AddChild(new ZusiRemoteControlAttributeString(4, clientVersion));
        }
    }
}
