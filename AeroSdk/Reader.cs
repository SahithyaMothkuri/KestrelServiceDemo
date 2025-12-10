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
using HID.Aero.ScpdNet.Wrapper;
using System.Threading;

namespace AeroChat
{
    public struct Reader
    {
        public short ScpId { get; set; }
        public short SioNumber { get; set; }
        public short ReaderNumber { get; set; }

        public Reader(short scpid, short sio, short readerNumber)
        {
            ScpId = scpid;
            SioNumber = sio;
            ReaderNumber = readerNumber;
        }





    }
}

