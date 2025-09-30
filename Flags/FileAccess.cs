using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Flags
{
    [Flags]
    public enum FileAccess
    {
        None = 0,    // 0000
        Read = 1,    // 0001
        Write = 2,   // 0010
        Execute = 4, // 0100
        Delete = 8,  // 1000

        /*
        None = 0,
        Read = 1 << 0,    // 1
        Write = 1 << 1,   // 2
        Execute = 1 << 2, // 4
        ReadWrite = Read | Write, // 3
        All = Read | Write | Execute // 7
        */
    }
}
