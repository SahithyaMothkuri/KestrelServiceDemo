/*************************************************************************************
* Copyright © 2025 HID Global Corporation.  All rights reserved.
* This software is protected by copyright law and international treaties, as well as any nondisclosure agreements that you or the organization you represent have signed.  
* Any unauthorized reproduction, distribution or use of the software is prohibited.
***********************************************************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeroChat
{
    public struct Output
    {
        public short SioNumber { get; set; } 
        public short SCPID { get; set; }    
        public short OutputNumber { get; set; } 
        public Output(short scpid, short sioNumber, short outputNumber)
        {
            SCPID = scpid;
            OutputNumber = outputNumber;
            SioNumber = sioNumber;
        }
    }
}
