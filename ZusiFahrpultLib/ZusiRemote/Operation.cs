using System.Collections.Generic;

namespace ZusiFahrpultLib.ZusiRemote
{
    public class Operation
    {
        private readonly List<IOperation> _operations = new();

        //---------------------------------------------------------------------
        public IEnumerable<IOperation> Operations => _operations;

        //---------------------------------------------------------------------
        public Operation(ZusiRemoteControlNode node)
        {
            if (node[0] is ZusiRemoteControlNode sn)
            {
                foreach (IZusiRemoteControlItem child in sn.Children)
                {
                    if (child is ZusiRemoteControlNode n)
                    {
                        switch (n.ID)
                        {
                            case 1: // Taste
                                _operations.Add(new KeyboardCommand(n));
                                break;
                            case 2: // Kombischalter
                                _operations.Add(new CombiSwitch(n));
                                break;
                        }
                    }
                }
            }
        }
    }
}
