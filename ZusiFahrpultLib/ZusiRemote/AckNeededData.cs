namespace ZusiFahrpultLib.ZusiRemote
{
    sealed class AckNeededData
    {
        private static readonly ZusiRemoteID _uidAccepted = new(2, 4, 1);

        public bool Accepted { get; private set; }

        public AckNeededData(ZusiRemoteControlNode node)
        {
            if (node[0] is ZusiRemoteControlNode sn)
            {
                Accepted = (sn[_uidAccepted] as ZusiRemoteControlCommonAttribute)?.GetValue<byte>() == 0;
            }
        }
    }
}
