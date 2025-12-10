
/*************************************************************************************
* Copyright © 2025 HID Global Corporation.  All rights reserved.
* This software is protected by copyright law and international treaties, as well as any nondisclosure agreements that you or the organization you represent have signed.  
* Any unauthorized reproduction, distribution or use of the software is prohibited.
***********************************************************************************/

using HID.Aero.ScpdNet.Wrapper;
using System;
using System.CodeDom.Compiler;

using System.Text;


namespace AeroChat
{
    static internal class Description
    {
        public static string GetReaderTamperStatusDescription(short readerStatus)
        {
            string description = "";
            switch (readerStatus)
            {
                case 0: description = "Online, reader tamper inactive"; break;
                case 1: description = "Online, reader tamper active"; break;

                case 3: description = "Communication broken"; break;
                case 8: description = "Offline"; break;
                case 128: description = "Not attached"; break;

                default: break;
            }
            return $"0x{readerStatus:X2}  {description}";
        }

        // Get TypeCoS transaction code description
        public static string GetTypeCoSTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "Disconnected (from an Input point ID)"; break;
                case 2: description = "Unknown (offline): no report from the ID"; break;
                case 3: description = message.tran.source_type == (short)tranSrc.tranSrcCP ? "Deactivate Relay" : "Secure"; break;
                case 4: description = message.tran.source_type == (short)tranSrc.tranSrcCP ? "Activated Relay: perm or temp" : "Alarm"; break;
                case 5: description = "Fault"; break;
                case 6: description = "Exit delay in progress"; break;
                case 7: description = "Entry delay in  progress"; break;
                default: break;
            }

            return description;
        }
        // TypeCoS Status Definition
        public static string GetTypeCoSStatusDefinition(short status)
        {

            string definition = "";


            switch (((int)status & 0x07))
            {
                case 0: definition = definition + " Inactive,"; break;
                case 1: definition = definition + " Active,"; break;
                case 2: definition = definition + " Ground Fault,"; break;
                case 3: definition = definition + " Short,"; break;
                case 4: definition = definition + " Open Circuit,"; break;
                case 5: definition = definition + " Foreign Voltage,"; break;
                case 6: definition = definition + " Non-settiling error,"; break;
                case 7: definition = definition + " Supervisory Fault codes,"; break;
                default: break;
            }

            definition = definition + (((int)status & 0x08) != 0 ? " Offline," : "");
            definition = definition + (((int)status & 0x10) != 0 ? " Mask flag," : "");
            definition = definition + (((int)status & 0x20) != 0 ? " Local mask flag," : "");
            definition = definition + (((int)status & 0x40) != 0 ? " Entry Delay in Progress," : "");
            definition = definition + (((int)status & 0x80) != 0 ? " Not attached," : "");

            //Removes the last comma
            definition = definition.Remove(definition.Length - 1, 1);
            return definition;
        }

        // Get AccessPoint Status definition 
        public static string GetAccessPointStatusDefinition(byte status)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"0x{status:X2},");
           
            sb.Append(((int)status & 0x01) != 0 ? " Access Point Unlocked," : "");
            sb.Append(((int)status & 0x02) != 0 ? " Access (Exit) Cycle in Progress," : "");
            sb.Append(((int)status & 0x04) != 0 ? " Forced Open Status," : "");
            sb.Append(((int)status & 0x08) != 0 ? " Forced Open Mask Status," : "");
            sb.Append(((int)status & 0x10) != 0 ? " Held Open Status," : "");
            sb.Append(((int)status & 0x20) != 0 ? " Held Open Mask Status," : "");
            sb.Append(((int)status & 0x40) != 0 ? " Held Open Pre-Alarm status," : "");
            sb.Append(((int)status & 0x80) != 0 ? " Door is in extended held open mode," : "");
           
            return sb.ToString().Remove(sb.ToString().Length - 1, 1); ;

        }

        // Get TypeCoSDoor Tran Code Description
        public static string GetTypeCoSDoorTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 0: description = "not configured"; break;
                case 1: description = "Disconnected"; break;
                case 2: description = "Unknown_RS bits: last known bits"; break;
                case 3: description = "Secure"; break;
                case 4: description = "Alarm (forced, held open or both)"; break;
                case 5: description = "Fault "; break;
                default: break;
            }
            return description;
        }
       
        public static string GetExtFeatureStatusDescription(byte[] status)
        {
            //OSDP Readers
            
            StringBuilder sb = new StringBuilder();
            int statusbyte = (int)status[4];
            
            sb.Append("Primary Reader: ");
            sb.Append((statusbyte & 0x01) != 0 ? " Secure Channel Enabled, " : "");
            sb.Append((statusbyte & 0x02) != 0 ? " Link Mode Enabled, " : "");
            sb.Append((statusbyte & 0x04) != 0 ? " Encrypted Connection, " : "");

            switch (statusbyte & 0xF0)
            {
                case 0x10: sb.Append("9600 Bauds, "); break;
                case 0x20: sb.Append("19200 Bauds, "); break;
                case 0x40: sb.Append("38400 Bauds, "); break;
                case 0x30: sb.Append("57600 Bauds, "); break;
                case 0x80: sb.Append("115200 Bauds, "); break;
                case 0x50: sb.Append("230400 Bauds, "); break;
                default: break;
            }

            sb.Append($"Address: {status[6]:X2}, ");
            sb.Append($"Vendor Code: {status[8]:X2}{status[9]:X2}{status[10]:X2}, ");
            sb.Append($"Model: {status[11]:X2}, ");
            sb.Append($"Version: {status[12]:X2}, ");

            sb.Append($"Serial Number: {status[16]:X2}{status[15]:X2}{status[14]:X2}{status[13]:X2}, ");
            sb.Append($"fw version: {status[17]:X2}.{status[18]:X2}.{status[19]:X2}");


            // Add more status definitions for alternate reader ...
            return sb.ToString();
        }

        //Get TypeCoSElevator - Transaction code description 
        public static string GetTypeCoSElevatorTranCodeDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 1: description = "Floor Status is secure"; break;
                case 2: description = "Floor status is public"; break;
                case 3: description = "Floor status is disabled"; break;

                default: break;
            }
            return description;
        }

        // Model Description
        public static string GetModelDescription(short model)
        {
            string description = "";
            switch (model)
            {
                case 196: description = "HID Aero X1100 (Internal 2 reader SIO)"; break;
                case 193: description = "HID Aero X100"; break;
                case 194: description = "HID Aero X200"; break;
                case 195: description = "HID Aero X300"; break;
                case 190: description = "VertX V100"; break;
                case 191: description = "VertX V200"; break;
                case 192: description = "VertX V300"; break;
                case 57: description = "Aperio AH40 IP Hub"; break;
                default: break;
            }
            return description;
        }
       
        // Encryption Configuration Description 
      public static string GetnEncConfigDescription(byte nEncConfig)
        {
            string description = "";
            switch (nEncConfig)
            {
                case 0: description = "None"; break;
                case 1: description = "AES Default Key"; break;
                case 2: description = "AES Master/Secret Key"; break;
                case 6: description = "AES 256 Session Key Derived from default key"; break;

                default: break;
            }
            return description;
        }
        
        //Key Status Descritption
        public  static string GetnKeyStatusDescription(byte nKeyStatus)
        {
            string description = "";
            switch (nKeyStatus)
            {
                case 0: description = "Not loaded to the controller"; break;
                case 1: description = "Loaded to controller, unverified w/SIO"; break;
                case 2: description = "Loaded to controller, conflicts w/SIO"; break;
                case 3: description = "Loaded to controller, verified w/SIO"; break;
                case 4: description = "AES 256 verified"; break;

                default: break;
            }
            return description;
        }
        
        // Comm Status Error Code  Description 
        public static string GetErrorCodeDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 0: description = "No error"; break;
                case 1: description = "Communication timeout"; break;
                case 2: description = "CommReplyTooLong"; break;
                case 3: description = "CommCommandTooLong"; break;
                case 4: description = "CRC Error"; break;
                case 5: description = "CommSequenceNumber"; break;
                case 6: description = "Communication channel detached"; break;
                case 7: description = "CommDeleted"; break;
                case 8: description = "CommCipher"; break;
                case 20: description = "enSCPCommLogOn"; break;
                case 21: description = "enSCPCommNoErrAes"; break;
                case 31: description = "enSCPCommNoPassword"; break;
                case 32: description = "enSCPCommNoAesSet"; break;
                case 33: description = "enSCPCommNoAesScp"; break;
                case 34: description = "enSCPCommAesKey"; break;
                default: break;

            }
            return description;
        }

        // Comm Status Description
        public static string GetCommStatusDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 0: description = "Unknown"; break;
                case 1: description = "Communication failed"; break;
                case 2: description = "Communication OK"; break;
                default: break;
            }
            return description;
        }

        // Channel Comm Status  Description 
        public static string GetChannelCommStatus(short code)
        {
            string description = "";
            switch (code)
            {
                case 0: description = "Channel detached"; break;
                case 1: description = "Communication not yet attempted"; break;
                case 2: description = "Device Offline"; break;
                case 3: description = "Device Online"; break;
                default: break;

            }
            return description;
        }
        
        // Command Status Description
        public static string GetCommandStatusDescription(SCPReplyMessage message)
        {
            string description = "none";
            switch (message.cmnd_sts.status)
            {
                case 0: description = "FAILED"; break;
                case 1: description = "OK"; break;
                case 2: description = "NAK"; break;
                case 3: description = "BAD COMMAND"; break;
                default: break;
            }
            return description;
        }

        // Area Flags Description
        public static string GetAreaFlagsDescription(short flags)


        {
            string description = "";
            if ((flags & 0x80) != 0)
            {
                description = " Area has not been configured";
            }
            else
            {
                if ((flags & 0x01) != 0)
                {
                    description = " Area is enabled";
                }

                int multiOccMode = (int)flags & 0x06;
                switch (multiOccMode)
                {
                    case 0: description = description + ", Multiple occupancy mode not enabled"; break;
                    case 2: description = description + ", 'Standard' multiple occupancy rules"; break;
                    case 4: description = description + ", 'Modified-1-man' multiple occupancy rules"; break;
                    case 6: description = description + ", 'Modified-2-man' multiple occupancy rules"; break;
                    default: break;
                }

            }

            return description;


        }

        //Get TimeZone status description
        public static string GetTzStatusDescription(short status)
        {
            string description = "";
            if (status == 0)
            {
                description = "not defined";
            }
            else
            {
                description = (status & 0x01) != 0 ? "Tz active" : "Tz inactive";
                if ((status & 0x02) != 0) description = description + ", Time based scan state";
                if ((status & 0x04) != 0) description = description + ", Time based scan override";

            }

            return description;
        }
        

        // Get StatusType Description  for SCPReply to command 1853
        public static string GetStatusTypeDescription(SCPReplyMessage.StrSpec strSpec)
        {
            string strType = "";
            switch (strSpec.nStrType)
            {
                case 1: strType = $"Transactions | number: {strSpec.nRecords} |size: {strSpec.nRecSize} |buffer: {strSpec.nActive}"; break;
                case 2: strType = $"Time Zones   | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 3: strType = $"Holidays     | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 4: strType = $"MSP1 Ports   | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 5: strType = $"SIOs         | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 6: strType = $"Monitor Points | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 7: strType = $"Control Points | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 8: strType = $"ACRs         | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 9: strType = $"Access Levels  | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 10: strType = $"Triggers    | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 11: strType = $"Procedures  | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 12: strType = $"Monitor Point Groups  | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 13: strType = $"Areas       | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 14: strType = $"Elevator Access Levels | number: {strSpec.nRecords} |size: {strSpec.nRecSize}"; break;
                case 15: strType = $"Cards  | number: {strSpec.nRecords} | size: {strSpec.nRecSize} | active: {strSpec.nActive}"; break;
                case 20: strType = $"Flash | Manufacture ID: {strSpec.nRecords}  | Block Size: {strSpec.nRecSize}  | Size: {strSpec.nActive}"; break;
                case 21: strType = $"Build Sequence: {strSpec.nActive}"; break;
                case 22: strType = $"AutoSave Status: {strSpec.nActive}"; break;
                case 23: strType = $"Host Config | Total Memory: {strSpec.nRecords} | Free Memory: {strSpec.nActive}"; break;
                case 24: strType = $"Card DB     | Total Memory: {strSpec.nRecords} | Free Memory: {strSpec.nActive}"; break;
                case 33: strType = $"Standard Logins | Total: {strSpec.nRecords} | defined: {strSpec.nActive}"; break;
                case 35: strType = $"File System  | major version: {strSpec.nRecords} | minor version: {strSpec.nActive}"; break;
                default: break;
            }

            return strType;
        }


        // Get ACR Flags Description
        public static string GetAcrFlagsDescription(int flagValue)
        {
            StringBuilder sb = new StringBuilder();
            if ((flagValue & 0x0001 )> 0)
            {
                sb.Append("ACR_F_DCR ");
            }
            if ((flagValue & 0x0002) > 0)
            {
                sb.Append("ACR_F_CUL ");
            }
            if ((flagValue & 0x0004) > 0)
            {
                sb.Append("ACR_F_DRSS ");
            }
            if ((flagValue & 0x0008) > 0)
            {
                sb.Append("ACR_F_ALLUSED  ");
            }
            if ((flagValue & 0x0010) > 0)
            {
                sb.Append("ACR_F_QEXIT  ");
            }
            if ((flagValue & 0x0020) > 0)
            {
                sb.Append("ACR_F_FILTER  ");
            }
            if ((flagValue & 0x0400) > 0)
            {
                sb.Append("CR_F_HOST_CBG ");
            }
            if ((flagValue & 0x0800) > 0)
            {
                sb.Append("ACR_F_HOST_SFT ");
            }
            if ((flagValue & 0x1000) > 0)
            {
                sb.Append("ACR_F_CIPHER ");
            }
            if ((flagValue & 0x4000) > 0)
            {
                sb.Append("ACR_F_LOG_EARLY ");
            }
            if ((flagValue & 0x8000) > 0)
            {
                sb.Append("ACR_F_CNIF_WAIT ");
            }
            return sb.ToString();
        }

        // Get ACR Flags Extended Description
        public static string GetAcrFlagsExtDescription(int flagValue)
        {
            StringBuilder sb = new StringBuilder();
            if ((flagValue & 0x0001) > 0)
            {
                sb.Append("ACR_FE_NOEXTEND ");
            }

            if ((flagValue & 0x0002) > 0)
            {
                sb.Append("ACR_FE_NOPINCARD ");
            }

            if ((flagValue & 0x0008) > 0)
            {
                sb.Append("ACR_FE_DFO_FLTR ");
            }
            if ((flagValue & 0x0010) > 0)
            {
                sb.Append("ACR_FE_NO_ARQ ");
            }
            if ((flagValue & 0x0020) > 0)
            {
                sb.Append("ACR_FE_SHNTRLY ");
            }
            if ((flagValue & 0x0040) > 0)
            {
                sb.Append("ACR_FE_FLOOR_PIN ");
            }
            if ((flagValue & 0x0080) > 0)
            {
                sb.Append("ACR_FE_LINK_MODE ");
            }
            if ((flagValue & 0x0100) > 0)
            {
                sb.Append("ACR_FE_DCARD ");
            }
            if ((flagValue & 0x0200) > 0)
            {
                sb.Append("ACR_FE_OVERRIDE ");
            }
            if ((flagValue & 0x0400) > 0)
            {
                sb.Append("ACR_FE_CRD_OVR_EN ");
            }
            if ((flagValue & 0x0800) > 0)
            {
                sb.Append("ACR_FE_ELV_DISABLE ");
            }
            if ((flagValue & 0x1000) > 0)
            {
                sb.Append("ACR_FE_LINK_MODE_ALT ");
            }
            if ((flagValue & 0x2000) > 0)
            {
                sb.Append("ACR_FE_REX_HOLD ");
            }
            if ((flagValue & 0x4000) > 0)
            {
                sb.Append("ACR_FE_HOST_BYPASS ");
            }
            if ((flagValue & 0x8000) > 0)
            {
                sb.Append("ACR_FE_REX_EARLYTXN ");
            }




            return sb.ToString();
        }

      
        // Get the description for the TranTypeCommandUserX codes      
        public static string GetTranTypeCommandUserXCodes(short code)
        {
            string description = string.Empty;
            switch (code)
            {
                case 1: description = "Executed the command"; break;
                case 2: description = " Rejected user command: command is not allowed at this ACR"; break;
                case 3: description = " Rejected user command: not authorized at this ACR"; break;
                case 4: description = "Rejected user command: invalid command parameter(s)"; break;

                default: break;
            }

            return description;
        }
        // Get SIO Comm Status Transaction code description
        public static string GetSioCommStatusTranCodeDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 1: description = "Communication disabled (result of host command)"; break;
                case 2: description = "Offline: timeout (no/bad response from unit)"; break;
                case 3: description = "Offline: invalid identification from SIO"; break;
                case 4: description = "Offline: command too long"; break;
                case 5: description = "Online: normal connection"; break;
                case 6: description = "hexLoad report: ser_num is address loaded (-1 = last record)"; break;

                default: break;
            }
            return description;
        }

        // Get TypeCardID transactio code description
        public static string GetTypeCardIDTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "Request rejected: description =  deactivated card"; break;
                case 2: description = "Request rejected: before activation date"; break;
                case 3: description = "Request rejected: after expiration date"; break;
                case 4: description = "Request rejected: invalid time"; break;
                case 5: description = "Request rejected: invalid PIN"; break;
                case 6: description = "Request rejected: anti - passback violation"; break;
                case 7: description = "Request granted:  APB violation, not used"; break;
                case 8: description = "Request granted:  APB violation, used"; break;
                case 9: description = "Request rejected: duress code detected"; break;
                case 10: description = "Request granted:  duress, used"; break;
                case 11: description = "Request granted:  duress, not used"; break;
                case 12: description = "Request granted: full test, not used"; break;
                case 13: description = "Request granted: full test, used"; break;
                case 14: description = "Request denied:  never allowed at this reader(all Tz's = 0)"; break;
                case 15: description = "Request denied:  no second card presented"; break;
                case 16: description = "Request denied:  occupancy limit reached"; break;
                case 17: description = "Request denied:  the area is NOT enabled"; break;
                case 18: description = "Request denied:   use limit"; break;
                case 21: description = "Granting access:   used / not used transaction will follow"; break;
                case 24: description = "Request rejected:  no escort card presented"; break;
                case 30: description = "Request rejected:  incomplete CARD & PIN sequence"; break;
                case 31: description = "Request granted: double-card event"; break;
                case 32: description = "Request granted: double-card event while in uncontrolled state (locked/unlocked)"; break;
                case 39: description = "Granting access: requires escort, pending escort card"; break;
                case 40: description = "Request rejected: violates minimum occupancy count"; break;
                case 41: description = "Request rejected: card pending at another reader"; break;
                default: break;
            }
            return description;
        }


        // Get TypeCardFull transaction code description
        public static string GetTypeCardFullTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "Request Rejected: access point locked."; break;
                case 2: description = "Request Accepted: access point unlocked."; break;
                case 3: description = "Request rejected: invalid facility code"; break;
                case 4: description = "Request rejected: invalid facility code extension"; break;
                case 5: description = "Request rejected: not in card file"; break;
                case 6: description = "Request rejected: invalid issue code"; break;
                case 7: description = "Request granted: facility code verified, not used"; break;
                case 8: description = "Request granted: facility code verified, door used"; break;
                case 9: description = "Access denied - asked for host approval, then timed out"; break;
                case 10: description = "Reporting that this card is about to get access granted"; break;
                case 11: description = "Access denied count exceeded."; break;
                case 12: description = "Access denied - asked for host approval, then host denied"; break;
                case 13: description = "Request rejected: Airlock is busy."; break;
                default: break;
            }
            return description;
        }
        
        // Get Device ID Description
        public static string GetDeviceIDDescription(short code)
        {
            string description = "";
            switch (code)
            {
                
                case 3: description = "3  - Aero"; break;
                default: break;
            }
            return description;
        }

        // Get Hardware Component ID Description
        public static string  GetHardwareComponentIDDescription(short code)
        {
            string description = "";
            string strHclPhy = "";
            switch ((code & 0xF0))
            {
                case 0x10: strHclPhy = "HC_PHY_TIPHY"; break;
                case 0x20: strHclPhy = "HC_PHY_WIZNET"; break;
                default: break;
            }
            switch ((code & 0x0F))
            {
                case 1: description = "HC_CRYPTO_AES132 "; break;
                case 2: description = "HC_CRYPTO_ATSHA204"; break;
                case 3: description = "HC_CRYPTO_ATSHA608"; break;
                default:   break;
            }
            return $"{code} - {strHclPhy}, {description}";
        }


        // Get TypeRex transaction code description
        public static string GetRexTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "Exit cycle: door use not verified"; break;
                case 2: description = "Exit cycle: door not used"; break;
                case 3: description = "Exit cycle: door used"; break;
                case 4: description = "Host initiated request: door use not verified"; break;
                case 5: description = "Host initiated request: door not used"; break;
                case 6: description = "Host initiated request: door used"; break;
                case 9: description = "Exit cycle: started"; break;
                default: break;
            }
            return description;
        }

        // Get Source Type transaction  description
        public static string GetSourceTypeTran(SCPReplyMessage message)
        {
            string strSourceType = "";

            switch (message.tran.source_type)
            {
                case (short)tranSrc.tranSrcScpDiag: strSourceType = "SCP Diagnostics"; break;  // 00 SCP Diagnostics
                case (short)tranSrc.tranSrcScpCom: strSourceType = "SCP Communication"; break; // 01 SCP Communication
                case (short)tranSrc.tranSrcScpLcl: strSourceType = "SCP Local monitor point"; break; // 02 SCP Local Monitor points
                case (short)tranSrc.tranSrcSioCom: strSourceType = "SIO COMM"; break;   //04 SIO Comm
                case (short)tranSrc.tranSrcSioTmpr: strSourceType = "SIO TAMPER"; break; //05 SIO Tamper
                case (short)tranSrc.tranSrcSioPwr: strSourceType = "SIO POWER"; break;         //06 SIO Power 
                case (short)tranSrc.tranSrcMP: strSourceType = "Monitor Point"; break;  //07 Monitor 
                case (short)tranSrc.tranSrcCP: strSourceType = "Control Point"; break; // 08 Control Point
                case (short)tranSrc.tranSrcACR: strSourceType = "ACR"; break;        // 09 ACR
                case (short)tranSrc.tranSrcAcrDoor: strSourceType = "Door Sensor"; break;  //11  Door Sensor
                case (short)tranSrc.tranSrcAcrRex0: strSourceType = "REX0"; break; // 13 Rex0 
                case (short)tranSrc.tranSrcAcrRex1: strSourceType = "REX1"; break; // 14 Rex1 
                case (short)tranSrc.tranSrcAcrTmpr: strSourceType = "Reader Tamper"; break;  // 10 
                case (short)tranSrc.tranSrcProcedure: strSourceType = "Procedure"; break; // 16 Procedure  
                case (short)tranSrc.tranSrcTrigger: strSourceType = "Trigger"; break; // 17 Trigger   
                case (short)tranSrc.tranSrcTimeZone: strSourceType = "Timezone"; break;// 15 Timezone 
                case (short)tranSrc.tranSrcTrigVar: strSourceType = "Trigger Variable"; break;  // Trigger Variable 
                default: strSourceType = message.tran.source_type.ToString(); break;
            }

            return strSourceType;
        }

        // Get extFeaturePoint Description
        public static string GetextFeaturePointDescription(short code)
        {
            string resp = "Unknown";
            switch (code)
            {
                case 0: resp = "Interior Push Button (IPB) active"; break;
                case 1: resp = "1 - Deadbolt engaged "; break;
                case 3: resp = "3 - Motor Stall"; break;
                case 2: resp = "2 - Request to Enter"; break;
                case 4: resp = "4 - Lock clutch"; break;
                case 5: resp = "5 - Low Battery"; break;
                case 6: resp = "6 - Battery Critical"; break;
                case 7: resp = "7 - Tamper"; break;
                case 8: resp = "8 - Keyswitch"; break;
                case 9: resp = "9 - RF loss"; break;
                case 11: resp = "11 - Escape & Return unlock is active"; break;
                default: resp = code.ToString(); break;
            }
            return resp;
        }

        public static string GetHardwareTypeDescription(short type)
        {
            string resp = "unknown";
            switch (type)
            {
                case 0: resp = " 0 - Aero"; break;
                case 16: resp = "16 - Aperio"; break;
                default: resp = type.ToString(); break;
            }

            return resp;

        }

        public static string GetTypeAcrExtFeatureCoSTranCodeDescription(short code)
        {
            string resp = "";
            switch (code)
            {
                case 3: resp = "Secure/Inactive"; break;
                case 4: resp = "Alarm/Active"; break;
                default: break;
            }
            return resp;

        }

        // Get TypeWebActivity Transaction code description
        public static string GetTypeWebActivityTranCodeDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 1: description = "Save home notes"; break;
                case 2: description = "Save network sttings"; break;
                case 3: description = "Save host communications settings"; break;
                case 4: description = "Add user"; break;
                case 5: description = "Delete user"; break;
                case 6: description = "Modify user"; break;
                case 7: description = "Save password strength and session timer"; break;
                case 8: description = "Save web server options"; break;
                case 9: description = "Save time server settings"; break;
                case 10: description = "Auto save timer settings"; break;
                case 11: description = "Load Certificate"; break;
                case 12: description = "Logged out by link"; break;
                case 13: description = "Logged out by timeout"; break;
                case 14: description = "Logged out by user"; break;
                case 15: description = "Logged out by apply"; break;
                case 16: description = "Invalid login"; break;
                case 17: description = "Successful login"; break;
                case 18: description = "Network diagnostic saved"; break;
                case 19: description = "Card DB size saved"; break;
                case 21: description = "Diagnostic page saved"; break;
                case 22: description = "Security options page saved"; break;
                case 23: description = "Add-on package page saved"; break;
                case 24: description = ""; break;
                case 25: description = ""; break;
                case 26: description = ""; break;
                case 27: description = "Invalid login limit reached"; break;

                default: break;
            }

            return description;
        }

        //Get TypeOperMode Transaction Code Description
        public static string GetTypeOperModeTranCodeDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 1: description = "Operating mode changed to mode 0"; break;
                case 2: description = "Operating mode changed to mode 1"; break;
                case 3: description = "Operating mode changed to mode 2"; break;
                case 4: description = "Operating mode changed to mode 3"; break;
                case 5: description = "Operating mode changed to mode 4"; break;
                case 6: description = "Operating mode changed to mode 5"; break;
                case 7: description = "Operating mode changed to mode 6"; break;
                case 8: description = "Operating mode changed to mode 7"; break;
                default: break;

            }
            return description;
        }

        //Get TypeSys transaction code description
        public static string GetTypeSysTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "SCP power-up diagnostics"; break;
                case 2: description = "Host communications offline"; break;
                case 3: description = "Host communications online"; break;
                case 4: description = "Transaction count exceeds the preset limit"; break;
                case 5: description = "Configuration database save complete"; break;
                case 6: description = "Card database save complete"; break;
                case 7: description = "Card database cleared due to SRAM buffer overflow"; break;
                default: break;
            }

            return description;
        }

        // Get PowerUpDiagnostic desription
        public static string GetPowerUpDiagnosticDescripition(short code)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append((code & 0x04) != 0 ? " External Reset" : "");
            sb.Append((code & 0x08) != 0 ? " Power on Reset" : "");
            sb.Append((code & 0x10) != 0 ? " Watchdog Timer" : "");
            sb.Append((code & 0x20) != 0 ? " Software" : "");
            sb.Append((code & 0x40) != 0 ? " Low Voltage" : "");
            sb.Append((code & 0x80) != 0 ? " Fault" : "");

            return sb.ToString();
        }

        // Get ModelDescription Offline
        public static string GetModelDescritptionOffline(short code)
        {
            string description = "";
            switch (code)
            {
                case 0: description = "no error"; break;
                case 1: description = "timeout"; break;
                case 2: description = "length - Rx too long"; break;
                case 3: description = "length - Tx to SIO was NAK'ed"; break;
                case 4: description = "checksum error"; break;
                case 5: description = "sequence number error"; break;
                case 6: description = "busy (not a real error, system will retry"; break;

                default: break;
            }
            return description;
        }

        // Get SioCommStatus description 
        public static string GetSioCommStatusDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.s_comm.comm_sts)
            {
                case 0: description = "not configured"; break;
                case 1: description = "not tried: active, not tired to poll it"; break;
                case 2: description = "offline"; break;
                case 3: description = "online"; break;
                default: break;
            }
            return description;
        }

        // Get TypeArea transaction code description
        public static string GetTypeAreaTranCodeDescription(short code)
        {
            string description = "";

            switch (code)
            {
                case 1: description = "Area disabled"; break;
                case 2: description = "Area enabled"; break;
                case 3: description = "Occupancy count reached zero"; break;
                case 4: description = "Occupancy count reached downward-limit"; break;
                case 5: description = "Occupancy count reached upward-limit"; break;
                case 6: description = "Occupancy count reached the max-occupancy-limit"; break;
                case 7: description = "Multi-occupancy mode changed"; break;
                default: break;
            }

            return description;
        }


        // Get TypeAcr transaction code description
        public static string GetTypeAcrTranCodeDescription(short tranCode)
        {
            string description = "";
            switch (tranCode)
            {
                case 1: description = "Disabled"; break;
                case 2: description = "Unlocked"; break;
                case 3: description = "Locked"; break;
                case 4: description = "Facility Code Only"; break;
                case 5: description = "Card Only"; break;
                case 6: description = "PIN Only"; break;
                case 7: description = "Card and PIN"; break;
                case 8: description = "Card or PIN"; break;
            }
            return description;
        }

        //Get TypeAcrProcedure transaction code description
        public static string GetTypeProcedureTranCodeDescription(short code)
        {
            string description = "";
            switch (code)
            {
                case 1: description = "Cancel Proceure (abort delay)"; break;
                case 2: description = "Execute Procedure (start new)"; break;
                case 3: description = "Resume procedure, if paused"; break;
                case 4: description = "Execute procedure with prefix 256 actions"; break;
                case 5: description = "Execute procedure with prefix 512 actions"; break;
                case 6: description = "Exceute procedure with prefix 1024 actions"; break;
                case 7: description = "Resume procedure with prefix 256 actions "; break;
                case 8: description = "Resume procedure with prefix 512 actions  "; break;
                case 9: description = "Resume procedure with prefix 1024 actions "; break;
                case 10: description = "Command was issued to procedure with no actions"; break;

                default: break;
            }
            return description;
        }


        //Get TypeActivate transaction code description
        public static string GetTypeActiveTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "Became inactive"; break;
                case 2: description = "Became active"; break;
                default: break;

            }
            return description;
        }


        //Get Firmware Version formatted
        public static string GetFirmwareVerFormatted(short version)
        {
            return ((version & 0xF000) >> 12).ToString() +
                    "." + ((version & 0xFF0) >> 4).ToString() +
                    "." + ((version & 0x0F)).ToString();
        }

        // Get Monitor Point Group transaction code description
        public static string GetMpgTranCodeDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.tran.tran_code)
            {
                case 1: description = "First disarm command executed(mask_count was 0, all MPs got masked)"; break;
                case 2: description = "Subsequent disarm command executed(mask_count incremented, MPs already masked)"; break;
                case 3: description = "Override command: armed(mask_count cleared, all points unmasked)"; break;
                case 4: description = "Override command: disarmed(mask_count set, unmasked all points) "; break;
                case 5: description = "Force arm command, MPG armed, (may have active zones, mask_count is now zero)"; break;
                case 6: description = "Force arm command, MPG not armed(mask_count decremented)            "; break;
                case 7: description = "Standard arm command, MPG armed(did not have active zones, mask_count is now zero)"; break;
                case 8: description = "Standard arm command, MPG did not arm, (had active zones, mask_count unchanged)"; break;
                case 9: description = "Standard arm command, MPG still armed, (mask_count decremented)  "; break;
                case 10: description = "Override arm command, MPG armed(mask_count is now zero)            "; break;
                case 11: description = "Override arm command, MPG did not arm, (mask_count decremented)     "; break;


            }
            return description;
        }
    }
}
