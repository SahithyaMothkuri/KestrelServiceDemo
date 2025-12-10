/*************************************************************************************
* Copyright © 2025 HID Global Corporation.  All rights reserved.
* This software is protected by copyright law and international treaties, as well as any nondisclosure agreements that you or the organization you represent have signed.  
* Any unauthorized reproduction, distribution or use of the software is prohibited.
***********************************************************************************/

using HID.Aero.ScpdNet.Wrapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeroChat
{
    public  struct Input
    {
        public short ScpId { get; set; }
        public short SioNumber { get; set; }
        public short InputNumber { get; set; }
        public short InputConversionTable { get; set; }
        public Input( short scpid, short sioNumber, short inputNumber, short inputConversionTable )
        {
            ScpId= scpid;
            SioNumber= sioNumber;
            InputNumber= inputNumber;
            InputConversionTable= inputConversionTable;

        }
    }
}
