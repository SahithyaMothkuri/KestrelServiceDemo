/*************************************************************************************
* Copyright © 2025 HID Global Corporation.  All rights reserved.
* This software is protected by copyright law and international treaties, as well as any nondisclosure agreements that you or the organization you represent have signed.  
* Any unauthorized reproduction, distribution or use of the software is prohibited.
***********************************************************************************/

using System;
using System.Text;
using HID.Aero.ScpdNet.Wrapper;

namespace AeroChat
{
    public class Transaction
    {
        
        IGui igui;
        ScpdWrite _scpdWrite;


        // Constructors
        public Transaction(IGui igui)
        {
            this.igui = igui;       
        }

        public Transaction( IGui igui, ScpdWrite scpdWrite)
        {
            this.igui = igui;
            _scpdWrite = scpdWrite;
        }
       

        // Process Transaction Log Event
        public void ProcessTransactionLogEvent(SCPReplyMessage message)
        {
            DisplayTransactionMessage(ExtractTranHeader(message));
            string strMessage = "";

            switch (message.tran.tran_type)
            {
                case (short)tranType.tranTypeSys: strMessage = ProcessTypeSys(message); break; //1:x
                case (short)tranType.tranTypeSioComm: strMessage = ProcessSioCommStatus(message); break; //2:x
                case (short)tranType.tranTypeCardBin: strMessage = ProcessTransactionCardBin(message); break;  //3:x
                case (short)tranType.tranTypeCardFull: strMessage = ProcessTypeCardFull(message); break; //5:x
                case (short)tranType.tranTypeCardID: strMessage = ProcessTypeCardID(message); break;  //6:x
                case (short)tranType.tranTypeCoS: strMessage = ProcessTypeCoS(message); break; //7:x
                case (short)tranType.tranTypeREX: strMessage = ProcessRexReport(message); break;  //8:x
                case (short)tranType.tranTypeCoSDoor: strMessage = ProcessTypeCoSDoor(message); break; //9:x
                case (short)tranType.tranTypeProcedure: strMessage = ProcessTypeProcedure(message); break; //10:x
                case (short)tranType.tranTypeUserCmnd: strMessage = ProcessTypeUserCommand(message); break; //11:x
                case (short)tranType.tranTypeActivate: strMessage = ProcessTypeActivate(message); break; //12:x
                case (short)tranType.tranTypeAcr: strMessage = ProcessTypeAcr(message); break; //13:x
                case (short)tranType.tranTypeMpg: strMessage = ProcessTypeMpg(message); break; //14:x
                case (short)tranType.tranTypeArea: strMessage = ProcessTypeArea(message); break; //15:x
                case 18: strMessage = ProccesTypeUserCommandX(message); break; //18:x
                case (short)tranType.tranTypeUseLimit: strMessage = ProcessUserLimit(message); break; // 19:x
                case (short)tranType.tranTypeWebActivity: strMessage = ProcessTypeWebActivity(message); break; // 20:x
                case (short)tranType.tranTypeDblCardFull: strMessage = ProcessTypeDblCardFull(message); break; //21:x
                case (short)tranType.tranTypeDblCardID: strMessage = ProcessTypeDblCardId(message); break; //22:x
                case (short)tranType.tranTypeOperatingMode: strMessage = ProcessTypeOperatingMode(message); break; //24:x
                case (short)tranType.tranTypeCoSElevator: strMessage = ProcessTypeCoSElevator(message); break; //26:x
                case (short)tranType.tranTypeCoSElevatorAccess: strMessage = ProcessTypeCoSElevatorAccess(message); break; //29:1
                case (short)tranType.tranTypeI64CardFull: strMessage = ProcessType64CardFull(message);  break; //37:x
                case (short)tranType.tranTypeI64CardFullIc32: strMessage = ProcessTypeCardFull(message); break;  //53:x

                case (short)tranType.tranTypeAcrExtFeatureStls: strMessage = ProcessTypeAcrExtFeatureStls(message); break; //64:x
                case (short)tranType.tranTypeAcrExtFeatureCoS: strMessage = ProcessTypeAcrExtFeatureCoS(message); break; //65:x
                //case (short)tranType.tranTypeHostCardFullPin: strMessage = ProcessTypeHostCardFullPin(message); break; //66:x
                //case (short)69: ProcessType64i32CardFull(message); break; //69
                case (short)tranType.tranTypeAsci: strMessage = ProcessTypeAscii(message); break;  //126:x
                default: break;
            }
            DisplayTransactionMessage(strMessage);
            DisplayTransactionMessage(" ");


        }
        
        //  Transaction Header
        private string ExtractTranHeader(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | {message.tran.ser_num} | SCPID-{message.SCPId} | {message.tran.time} {_scpdWrite.GetStrScpLocalTime((short)message.SCPId, message.tran.time)} | {Description.GetSourceTypeTran(message)}-{message.tran.source_number} | {message.tran.tran_type}:{message.tran.tran_code}";
        }
     
         //Process TypeSys transaction 1:x
        private string  ProcessTypeSys(SCPReplyMessage message)
        {
            var strBuffer = new StringBuilder();
            strBuffer.Append($" **TypeSys** | error_code: {message.tran.sys.error_code:X2}");
            strBuffer.Append($"{(message.tran.tran_code == 1 ? Description.GetPowerUpDiagnosticDescripition(message.tran.sys.error_code): "")}");
    
            if (message.tran.tran_code == 2 || message.tran.tran_code == 3)
            {         
                strBuffer.Append($@" | current_primary_comm: {message.tran.sys_comm.current_primary_comm} | previous_primary_comm: {message.tran.sys_comm.previous_primary_comm}");
            }
            strBuffer.Append($"\n{Description.GetTypeSysTranCodeDescription(message)}");
            return strBuffer.ToString(); 
        }

        
        // Process SioCommStatus transaction 2:x
        private string ProcessSioCommStatus(SCPReplyMessage message)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append($"** TypeSioCommStatus ** | comm_status: {message.tran.s_comm.comm_sts} {Description.GetSioCommStatusDescription(message)}");

            if (message.tran.s_comm.comm_sts == 2)
            {
                sb.Append($" | {message.tran.s_comm.model}  {Description.GetModelDescritptionOffline(message.tran.s_comm.model)}");
                sb.Append($" | Retry count (before going offline): {message.tran.s_comm.revision}  | Retry count (cumulative): {message.tran.s_comm.ser_num}");
            }
            else
            {
                //strFields = strFields +
                sb.Append($" | model: {message.tran.s_comm.model} {Description.GetModelDescription(message.tran.s_comm.model)}");
                sb.Append($" | revision: {message.tran.s_comm.revision} | ser_num: {message.tran.s_comm.ser_num}");
            }

            if (message.tran.s_comm.nExtendedInfoValid != 0)
            {

                sb.Append($" | nHardwareID: " + message.tran.s_comm.nHardwareId.ToString());
                sb.Append($" | nHardwareRev: " + message.tran.s_comm.nHardwareRev.ToString());
                sb.Append($" | nProductId: " + message.tran.s_comm.nProductId.ToString());
                sb.Append($" | nProductVer: " + message.tran.s_comm.nProductVer.ToString());
                sb.Append($" | nFirmwareBoot: " + Description.GetFirmwareVerFormatted(message.tran.s_comm.nFirmwareBoot));
                sb.Append($" | nFirmwareLdr: " + Description.GetFirmwareVerFormatted(message.tran.s_comm.nFirmwareLdr));
                sb.Append($" | nFirmwareApp: " + Description.GetFirmwareVerFormatted(message.tran.s_comm.nFirmwareApp));
                sb.Append($" | nOemCode: " + message.tran.s_comm.nOemCode.ToString());
            }

            sb.Append($"\nnEncConfig: {message.tran.s_comm.nEncConfig} | nEncKeyStatus: {message.tran.s_comm.nEncKeyStatus}");
            sb.Append($"\n{Description.GetSioCommStatusTranCodeDescription(message.tran.tran_code)}");
            return sb.ToString();
        }
            


        // Process TypeCardBin 3:x
        private string ProcessTransactionCardBin(SCPReplyMessage message)
        {
            int nNum = message.tran.c_bin.bit_count / 8;
            if (message.tran.c_bin.bit_count % 8 != 0)
            {
                nNum++;
            }
            return
                $"** TypeCardBin ** | Bit count: { message.tran.c_bin.bit_count }"+
                $" | {Utilities.ConvertByteArrayToHexString(message.tran.c_bin.bit_array, nNum)}" +
                $"\nAccess Denied, Invalid Card Format";             
        }


        // Process TypeCardFull 5:x, 
        private string ProcessTypeCardFull(SCPReplyMessage message)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"** TypeCardFull ** ");
            sb.Append($" | Format: {message.tran.c_full.format_number}");
            sb.Append($" | Facility Code: {message.tran.c_full.facility_code}");
            sb.Append($" | Cardholder_ID: {(message.tran.c_full.cardholder_id & 0X00000000FFFFFFFF)}");
            sb.Append($" | Issue_Code: {message.tran.c_full.issue_code}");
            sb.Append($" | Floor_number: {message.tran.c_full.floor_number}");
            sb.Append($"\nEncoded_card: " + Utilities.ConvertByteArrayToHexString(message.tran.c_full.encoded_card, 32));
            sb.Append($"\n{Description.GetTypeCardFullTranCodeDescription(message)}");
          
            return sb.ToString();
        }
        
              
        private void ProcessType64i32CardFull(SCPReplyMessage message)
        {
            string strFields =
                "** Type64i32CardFull ** " +
                " | Format: " + message.tran.c_fulli64i32.format_number.ToString() +
                " | Facility Code: " + message.tran.c_fulli64i32.facility_code.ToString() +
                " | Cardholder_ID: " + message.tran.c_fulli64i32.cardholder_id.ToString() +
                " | Issue_Code: " + message.tran.c_fulli64i32.issue_code.ToString() +
                " | Floor_number: " + message.tran.c_fulli64i32.floor_number.ToString() +
                " | encoded_card: " + Utilities.ConvertByteArrayToHexString(message.tran.c_fulli64i32.encoded_card, 32);

            DisplayTransactionMessage(strFields);
            DisplayTransactionMessage(Description.GetTypeCardFullTranCodeDescription(message));
        }

      
        // Process TypeCardID transaction 6:x
        private string ProcessTypeCardID(SCPReplyMessage message)
        {
            StringBuilder sb = new StringBuilder();       
            sb.Append($"** TypeCardID **  | Format: {message.tran.c_id.format_number}"); 
            sb.Append($" | Cardholder_ID: {(message.tran.c_id.cardholder_id & 0X00000000FFFFFFFF)}");
            sb.Append($" | Floor Number: {message.tran.c_id.floor_number}| Card Type Flags: {message.tran.c_id.card_type_flags}");  
            sb.Append($"\n{Description.GetTypeCardIDTranCodeDescription(message)}");
            return sb.ToString();
        }
       
        //Process TypeCoS transaction 7:x
        private string ProcessTypeCoS(SCPReplyMessage message)
        {
            return $"** TypeCoS ** | Status: {message.tran.cos.status:X2} | " +
                (message.tran.source_type != (short)tranSrc.tranSrcAcrTmpr ? Description.GetTypeCoSStatusDefinition(message.tran.cos.status) : Description.GetReaderTamperStatusDescription(message.tran.cos.status)) +
                $"| Old Status: {message.tran.cos.old_sts} \n{Description.GetTypeCoSTranCodeDescription(message)}";  
        }

        // Process TypeRex transaction 8:x
        private string ProcessRexReport(SCPReplyMessage message)
        {
            return $" ** TypeRex ** | REX-{message.tran.rex.rex_number} \n{Description.GetRexTranCodeDescription(message)}";   
        }
    
        // Process TypeCoSDoor 9:x
        private string ProcessTypeCoSDoor(SCPReplyMessage message)
        {
            return 
               $" ** TypeCosDoor ** | door_status: 0x{message.tran.door.door_status:X2} | door_prior: 0x{ message.tran.door.door_prior:X2}" +
               $" | accesspoint_status:{ Description.GetAccessPointStatusDefinition(message.tran.door.ap_status)}" +
               $" | accesspoint_prior: { Description.GetAccessPointStatusDefinition(message.tran.door.ap_prior)} \n{Description.GetTypeCoSDoorTranCodeDescription(message)}";     
        }
        
       
        // Process TypeProcedure transaction 10:x
        private string ProcessTypeProcedure(SCPReplyMessage message)
        {
            return $"** TypeProcedure ** | {Description.GetTypeProcedureTranCodeDescription(message.tran.tran_code)}";
        }

        //Process TypeUserCommand transaction 11:x
        private string ProcessTypeUserCommand(SCPReplyMessage message)
        {
            char[] digits = new char[message.tran.usrcmd.nKeys];
            for (int i = 0; i < message.tran.usrcmd.nKeys; i++)
            {
                digits[i] = message.tran.usrcmd.keys[i];
            }
            return $"Number of digits:{message.tran.usrcmd.nKeys} | Digits: { new string(digits)} \nCommand entered by the user";
        }


        //Process TypeActivate transaction 12:x
        private string ProcessTypeActivate(SCPReplyMessage message)
        {
            return $"** TypeActivate ** | {Description.GetTypeActiveTranCodeDescription(message)}";
        }

    
        //Process TypeAcr transaction 13:x
        private string ProcessTypeAcr(SCPReplyMessage message)
        {
            return
               $"** TypeAcr ** | actl_flags: 0x{message.tran.acr.actl_flags:X2}" +
               $" | prior_flags: 0x{message.tran.acr.prior_flags:X2} | prior_mode: 0x{message.tran.acr.prior_mode:X2}" +
               $" | actl_flags_e: 0x{message.tran.acr.actl_flags_e:X2} | prior_flags_e: 0x{message.tran.acr.prior_flags_e:X2}" +
               $"\n{Description.GetTypeAcrTranCodeDescription(message.tran.tran_code)}";    
        }

  
        // Process TypeMpg transaction 14:x
        private string ProcessTypeMpg(SCPReplyMessage message)
        {
           return $"[{DateTime.Now.ToString()}]" +
               $" | ** TypeMpg **  " +
               $" | SCP-{message.SCPId}" +
               $" | mask_count: {message.tran.mpg.mask_count}" +
               $" | num_active: {message.tran.mpg.nActiveMps}" +
               $" | active_mp_list: {Utilities.ConvertShortArraytoHexString(message.tran.mpg.nMpList, (int)message.tran.mpg.nActiveMps * 2) } \n" +
               Description.GetMpgTranCodeDescription(message);
      
        }


        //Process TypeArea transaction 15:x
        private string ProcessTypeArea(SCPReplyMessage message)
        {
            return
            $"** TypeArea ** " +
            $" | status: {message.tran.area.status}" +
            $" | occupancy: {message.tran.area.occupancy}\n" +
            $" | {Description.GetTypeAreaTranCodeDescription(message.tran.tran_code)}";                   
        }
     
        // Process TyppeUserCommand 18:x
        private string ProccesTypeUserCommandX(SCPReplyMessage message)
        {

            return Description.GetTranTypeCommandUserXCodes(message.tran.tran_code);
        }

        // Process TypeUserLimit transaction 19:x
        private string ProcessUserLimit(SCPReplyMessage message)
        {
            return
            "** User Limit ** " +
            $" | Use_count: {message.tran.c_uselimit.use_count}" +
            $" | cardholder_id: {message.tran.c_uselimit.cardholder_id} \n"  +
            $" Use limit changed, reporting new limit";           
        }

      
        // Process TypeWebActivity  20:x
        private string ProcessTypeWebActivity(SCPReplyMessage message)
        {
            return
                $"**TypeWebActivity**  | iType: {message.tran.web_activity.iType} " +
            $" | iCurUserId: {message.tran.web_activity.iCurUserId} " +
            $" | iObjectUserId: {new String(message.tran.web_activity.szObjectUser).Trim(new char[] { '\0' })}" +
            $" | ipAddress: {Utilities.GetIPfromInt(message.tran.web_activity.ipAddress) }"+
            $" | {Description.GetTypeWebActivityTranCodeDescription(message.tran.tran_code)}";

        }

        // Process TypeDblCardFull  21:x,
        private string ProcessTypeDblCardFull(SCPReplyMessage message)
        {
            string strFields =
                "** TypeDblCardFull ** " +
                $" | Format: {message.tran.c_fulldbl.format_number}" +
                $" | Facility Code: {message.tran.c_fulldbl.facility_code}" +
                $" | Cardholder_ID: {message.tran.c_fulldbl.cardholder_id}" +
                $" | Issue_Code: {message.tran.c_fulldbl.issue_code}" +
                $" | Floor_number: {message.tran.c_fulldbl.floor_number}" +
                $" | encoded_card: {Utilities.ConvertByteArrayToHexString(message.tran.c_fulldbl.encoded_card, 32)}\n" +
                Description.GetTypeCardFullTranCodeDescription(message);
            return strFields;
        }

        // Process TypeDblCardID transaction  22:x
        private string ProcessTypeDblCardId(SCPReplyMessage message)
        {
            return
                $"** TypeDblCardID ** " +
                $" | Format: {message.tran.c_iddbl.format_number}" +
                $" | Cardholder_ID: {message.tran.c_iddbl.cardholder_id}"+
                $" | Floor Number: {message.tran.c_iddbl.floor_number }"+
                $" | Card Type Flags: {message.tran.c_iddbl.card_type_flags}\n" +
                Description.GetTypeCardIDTranCodeDescription(message);     
        }
        
      
        // Process TypeOperatingMode transaction 24:x
        private string ProcessTypeOperatingMode(SCPReplyMessage message)
        {
            return $"prev_oper: {message.tran.oper_mode.prev_oper} | {Description.GetTypeOperModeTranCodeDescription(message.tran.tran_code)}";            
        }

       
        // Process TypeCoSElevator transaction 26:x
        private string ProcessTypeCoSElevator(SCPReplyMessage message)
        {
            return
                $"** TypeCoSElevator **" +
                $" | prevFloorStatus:: { message.tran.elev_access.cardholder_id.ToString()}" +
                $" | floorNumber: { Utilities.ConvertByteArrayToHexString(message.tran.elev_access.floors, 16)}\n" +
                $" | {Description.GetTypeCoSElevatorTranCodeDescription(message.tran.tran_code)}";                     
        }
       

        //Process TypeCoSElevator Access 29:x
        private string ProcessTypeCoSElevatorAccess(SCPReplyMessage message)
        {
            string strFields =
                $" **TypeCoSElevatorAccess** | cardholder_id: {message.tran.elev_access.cardholder_id}" +
                $" | nCardFormat: {message.tran.elev_access.nCardFormat.ToString()}\n" +
                $" floors [16]: {Utilities.ConvertByteArrayToHexString(message.tran.elev_access.floors, 16)}\n"+
                $" Elevator Access ";
            return strFields;
        }

        // Process Type64CardFull 37:x
        private string ProcessType64CardFull(SCPReplyMessage message)
        {
            string strFields =
                "** Type64CardFull ** " +
                " | Format: " + message.tran.c_fulli64.format_number.ToString() +
                " | Facility Code: " + message.tran.c_fulli64.facility_code.ToString() +
                " | Cardholder_ID: " + message.tran.c_fulli64.cardholder_id.ToString() +
                " | Issue_Code: " + message.tran.c_fulli64.issue_code.ToString() +
                " | Floor_number: " + message.tran.c_fulli64.floor_number.ToString() +
                " | encoded_card: " + Utilities.ConvertByteArrayToHexString(message.tran.c_fulli64.encoded_card, 32) + System.Environment.NewLine +
                Description.GetTypeCardFullTranCodeDescription(message);

            return strFields;


        }


        // Process TypeAcrExtFeatureStls transaction 64:x
        public string ProcessTypeAcrExtFeatureStls( SCPReplyMessage message)
        {
            return
                $"** TypeAcrExtFeatureStls ** | nExtFeatureType: {message.tran.extfeat_stls.nExtFeatureType}" +
                $" | nHardwareType: {message.tran.extfeat_stls.nHardwareType}" +
                $" | nExtFeatureData: { Utilities.ConvertByteArrayToHexString(message.tran.extfeat_stls.nExtFeatureData,16)}\n" +
                $"nExtFeatureStatus: { Utilities.ConvertByteArrayToHexString(message.tran.extfeat_stls.nExtFeatureStatus, 32)}\n" +
                $"{Description.GetExtFeatureStatusDescription(message.tran.extfeat_stls.nExtFeatureStatus) }\n"+   
                $"Extended status updated";         
        }

 
        // Process TypeAcrExtFeatureCoS transaction 65:x  
        public string ProcessTypeAcrExtFeatureCoS(SCPReplyMessage message)
        {
            return
                $"**TypeAcrExtFeatureCoS** | Feature Type: { message.tran.extfeat_cos.nExtFeatureType}" +
                $" | Hardware Type: { Description.GetHardwareTypeDescription(message.tran.extfeat_cos.nHardwareType)}"+ 
                $" | Ext Feature Point: { Description.GetextFeaturePointDescription( message.tran.extfeat_cos.nExtFeaturePoint)}" +
                $" | Status { message.tran.extfeat_cos.nStatus}" +
                $" | Status Prior:{ message.tran.extfeat_cos.nStatusPrior}\n" + 
                $" | nExtFeatureData: { Utilities.ConvertByteArrayToHexString(message.tran.extfeat_cos.nExtFeatureData, 16)}\n" + 
                $" | nExtFeatureStatus: { Utilities.ConvertByteArrayToHexString(message.tran.extfeat_cos.nExtFeatureStatus, 32)}\n " +
                Description.GetTypeAcrExtFeatureCoSTranCodeDescription(message.tran.tran_code);
        }

        
        //Process TypeHostCardFullPin transaction 66:x
        string ProcessTypeHostCardFullPin(SCPReplyMessage message)
        {           
            return "** TypeHostCardFullPin** " +
                $" | Format: { message.tran.c_fulli64i32.format_number}" +
                $" | Cardholder_ID: { message.tran.c_fulli64i32.cardholder_id}" +
                $" | PIN: {Utilities.ConvertBcdToString(message.tran.c_fulli64i32.encoded_card)}" +
                $" | Floor Number: { message.tran.c_fulli64i32.floor_number}" +
                $" | Facility Code: { message.tran.c_fulli64i32.facility_code}/n";            
        }
     
        // Process Type ASCII transaction 126:x
        private string ProcessTypeAscii(SCPReplyMessage message)
        {
            return $"**TypeAscii** | bfr: {new string(message.tran.t_diag.bfr).Trim(new char[] { '\0' })}";
        }

        // Display Transaction Message 
        private void DisplayTransactionMessage(string transactioMsg)
        {
            igui.LogMessageWithColor(transactioMsg, System.Drawing.Color.GreenYellow);
        }
        
    }
}
