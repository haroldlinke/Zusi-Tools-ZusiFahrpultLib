using System;

namespace ZusiFahrpultLib.ZusiRemote
{
    sealed class AckHello
    {
        private static readonly ZusiRemoteID _uidVersion = new(1, 2, 1);
        private static readonly ZusiRemoteID _uidConnectionInfo = new(1, 2, 2);
        private static readonly ZusiRemoteID _uidAccepted = new(1, 2, 3);
        private static readonly ZusiRemoteID _uidTimeTableDate = new(1, 2, 4);
        private static readonly ZusiRemoteID _uidProtocolVersion = new(1, 2, 5);

        public string? ZusiVersion { get; private set; }
        public string? ConnectionInfo { get; private set; }
        public bool Accepted { get; private set; }
        public DateTime? TimeTableDate { get; private set; }
        public string? ProtocolVersion { get; private set; }

        public AckHello(ZusiRemoteControlNode node)
        {
            if (node[0] is ZusiRemoteControlNode sn)
            {
                ZusiVersion = (sn[_uidVersion] as ZusiRemoteControlCommonAttribute)?.GetValue<string>()?.TrimStart();
                ConnectionInfo = (sn[_uidConnectionInfo] as ZusiRemoteControlCommonAttribute)?.GetValue<string>();
                Accepted = (sn[_uidAccepted] as ZusiRemoteControlCommonAttribute)?.GetValue<byte>() == 0;
                double? date = (sn[_uidTimeTableDate] as ZusiRemoteControlCommonAttribute)?.GetValue<double>();
                if (date != null && date.Value > 0)
                {
                    TimeTableDate = DateTime.FromOADate(date.Value);
                }
                ProtocolVersion = (sn[_uidProtocolVersion] as ZusiRemoteControlCommonAttribute)?.GetValue<string>();
            }
        }
    }
}
