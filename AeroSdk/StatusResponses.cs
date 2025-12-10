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
    public class StatusResponses
    {

        IGui igui;
        ScpdWrite _scpdWrite;
        private bool _siosOnlineOnly = false;
        private static int _siosCounter = 0;

        public StatusResponses(IGui igui, ScpdWrite scpdWrite)
        {
            this.igui = igui;
            _scpdWrite = scpdWrite;
        }

        public bool SiosOnlineOnly   // the Name property
        {

            set => _siosOnlineOnly = value;
        }

        //Communication Status
        public string ProcessCommStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now.ToString()}] | ** SCPReplyCommStatus ** | SCP-{message.SCPId}" +
                $" | channel: {message.comm.nChannelId}" +
                $" | status:  {message.comm.status} - {Description.GetCommStatusDescription((short)message.comm.status)}" +
                $" | error_code: {message.comm.error_code} { Description.GetErrorCodeDescription((short)message.comm.error_code)}" +
                $" | current_primary_comm: {message.comm.current_primary_comm} - {Description.GetChannelCommStatus(message.comm.current_primary_comm)}" +
                $" | previous_primary_comm: {message.comm.previous_primary_comm} - {Description.GetChannelCommStatus(message.comm.previous_primary_comm)}";
        }

        //Response to command 401
        public string ProcessIDReport(SCPReplyMessage message)
        {

            string strIdReport =
                 $"[{DateTime.Now}] | **ID Report** " +
                 $"| SCP-{message.SCPId} | Device ID: {Description.GetDeviceIDDescription(message.id.device_id)} | Device Ver: {message.id.device_ver} " +
                 $"| Firmware ver. {message.id.sft_rev_major}.{message.id.sft_rev_minor / 10}.{message.id.sft_rev_minor % 10} ({message.id.cumulative_bld_cnt}) " +
                 $"| serial_number: {message.id.serial_number}" +
                 $"\nram_size: {message.id.ram_size} | ram_free: {message.id.ram_free} " +
                 $"| MAC: {Utilities.ConvertHexStringToByteArrayReversed(message.id.mac_addr).Replace('-', ':')} " +
                 $"| e_sec: {message.id.e_sec} ( {_scpdWrite.GetStrScpLocalTime((short)message.SCPId, message.id.e_sec)} )" +
                 $"\ndb_max: {message.id.db_max} | db_active: {message.id.db_active} | SCP ID: {message.id.scp_id} | scp_in_2: {message.id.scp_in_2}" +
                 $"\ndip_switch_pwrup: {message.id.dip_switch_pwrup} | dip_switch_current: {message.id.dip_switch_current} " +
                 $"| nOemCode: {message.id.nOemCode} " +
                 $"| tls_status: {message.id.tls_status} " +
                 $"| Config_flags: {message.id.config_flags} " +
                 $"| Operating Mode: {message.id.oper_mode}" +
                 $"\nHardware_ID: {message.id.serial_number} | Hardware_Revision: {message.id.serial_number} | Hardware_Component_ID: {Description.GetHardwareComponentIDDescription((short)message.id.oper_mode)}";


            //DisplayStatus(strIdReport);
            return strIdReport;

        }

        //Response to command 402
        public string ProcessTransactionLogStatus(SCPReplyMessage message)
        {
            string strTranLogStatus = DateTime.Now.ToString() +
                $" | SCPReplyTranStatus | SCP-{message.SCPId}  | Capacity: {message.tran_sts.capacity} | Oldest: {message.tran_sts.oldest}" +
                $" | last_reported: {message.tran_sts.last_rprtd} | last_logged: {message.tran_sts.last_loggd} | Disabled: {message.tran_sts.disabled}";
            return strTranLogStatus;

        }

        //Response to command 403
        public string ProcessSIOCommDriverStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | ** SCPReplySrMsp1Drvr ** | SCP-{message.SCPId}" +
                $" | number: { message.sts_drvr.number}" +
                $" | Port: { message.sts_drvr.port } | Mode: { message.sts_drvr.mode}"+
                $" | baud_rate: { message.sts_drvr.baud_rate} | throughput: { message.sts_drvr.throughput}";
        }
      
        //Response to command 404
        public string ProcessSioStatus(SCPReplyMessage message)
        {
            StringBuilder sb = new StringBuilder();
            if (_siosOnlineOnly)
            {
                if (message.sts_sio.com_status == 5)
                {
                    sb.Append(
                    $" SCP-{message.SCPId} | SIO-{message.sts_sio.number} | {message.sts_sio.model}-{Description.GetModelDescription(message.sts_sio.model)} | ONLINE ");
                }
            }
            else
            {
                sb.Append($"\n[{DateTime.Now}]" +
                      $" | ** SCPReplySrSio **  | SCP-{message.SCPId}" +
                      $" | SIO-{message.sts_sio.number}" +
                      $" | com_status: {message.sts_sio.com_status}  {Description.GetSioCommStatusTranCodeDescription(message.sts_sio.com_status)}" +
                      $" | msp1_dnum: {message.sts_sio.msp1_dnum} \n"
                      );

                // if SIO is online
                if (message.sts_sio.com_status == 5)
                {
                    sb.Append (
                        $"model identification: {message.sts_sio.model}-{Description.GetModelDescription(message.sts_sio.model)}" +
                        $" | revision: {message.sts_sio.revision}  | serial_number: {message.sts_sio.serial_number}" +
                        $"\ncom_retries: {message.sts_sio.com_retries}  | cabinet status: {message.sts_sio.ct_stat}  | power_status:  {message.sts_sio.pw_stat}" +
                        $"\ninputs: {message.sts_sio.inputs} | outputs: {message.sts_sio.outputs} | readers: {message.sts_sio.readers}" + 
                        $"\nip_stat: " + Utilities.ConvertShortArraytoHexString(message.sts_sio.ip_stat, message.sts_sio.inputs) +
                        $" | op_stat: " + Utilities.ConvertShortArraytoHexString(message.sts_sio.op_stat, message.sts_sio.outputs) +
                        $" | rdr_stat: " + Utilities.ConvertShortArraytoHexString(message.sts_sio.rdr_stat, message.sts_sio.readers) + 
                        $"\nnHardwareId: { message.sts_sio.nHardwareId} | nHardwareRev:{ message.sts_sio.nHardwareRev}"+
                        $" | nProductId: { message.sts_sio.nProductId } | nProductVer: { message.sts_sio.nProductVer}" +
                        $"\nnFirmwareBoot: " + Description.GetFirmwareVerFormatted(message.sts_sio.nFirmwareBoot) +
                        $" | nFirmwareLdr: " + Description.GetFirmwareVerFormatted(message.sts_sio.nFirmwareLdr) +
                        $" | nFirmwareApp: " + Description.GetFirmwareVerFormatted(message.sts_sio.nFirmwareApp) +
                        $" | nOemCode: { message.sts_sio.nOemCode }" + 
                        $"\nnEncConfig: { message.sts_sio.nEncConfig}  - { Description.GetnEncConfigDescription(message.sts_sio.nEncConfig)}" +
                        $" | nEncKeyStatus: {message.sts_sio.nEncKeyStatus} -  {Description.GetnKeyStatusDescription(message.sts_sio.nEncKeyStatus)}"+
                        $"\nmac_addr:  {Utilities.ConvertByteArrayToHexString(message.sts_sio.mac_addr).Replace('-', ':')}"
                        );

                }   
            }

            return sb.ToString();
        }

        //Response to command 405
        public string ProcessMonitorPointStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | ** SCPReplySrMp **  | SCP-" + message.SCPId.ToString() +
                $" | first: {message.sts_mp.first}  | count: { message.sts_mp.count.ToString()}\n"+
                $"status: " + Utilities.ConvertShortArraytoHexString(message.sts_mp.status, message.sts_mp.count);

        }

        //Response to command 406
        public string ProcessControlPointStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}]" +
                $" | ** SCPReplySrCp ** " +
                $" | SCP-{message.SCPId}" +
                $" | first: { message.sts_cp.first}" +
                $" | count: { message.sts_cp.count}\n"+ 
                $"status: { Utilities.ConvertShortArraytoHexString(message.sts_cp.status, message.sts_cp.count)}";
        }

        //Response to command 407        
        public string ProcessACRStatus(SCPReplyMessage message)
        {
            StringBuilder strBuffer = new StringBuilder();

            strBuffer.Append($"[{DateTime.Now}]" +
                $" | **SCPReplySrAcr** | SCP-{message.SCPId} | ACR-{message.sts_acr.number} | Mode: { message.sts_acr.mode} {Description.GetTypeAcrTranCodeDescription(message.sts_acr.mode)}" 
                );


            if (message.sts_acr.mode != 0)
            {
                strBuffer.Append(              
                $"\nreader_status: { Description.GetReaderTamperStatusDescription(message.sts_acr.rdr_status) }" +
                $" | strk_status: { Description.GetTypeCoSStatusDefinition(message.sts_acr.strk_status)}" +
                $" | door_status: { Description.GetTypeCoSStatusDefinition(message.sts_acr.door_status)}" +
                $" | ap_status: {Description.GetAccessPointStatusDefinition((byte)message.sts_acr.ap_status)} \n" +
              $"rex_status0: {Description.GetTypeCoSStatusDefinition(message.sts_acr.rex_status0) }" +
              $" | rex_status1: {Description.GetTypeCoSStatusDefinition(message.sts_acr.rex_status1) }" +
              $"\nled_mode: " + message.sts_acr.led_mode.ToString() +            
              $" | altrdr_status: {Description.GetReaderTamperStatusDescription(message.sts_acr.altrdr_status)}" +
              $"\nactl_flags: 0x{message.sts_acr.actl_flags:X4} {Description.GetAcrFlagsDescription(message.sts_acr.actl_flags)}" +
              $"\nactl_flags_extd: 0x{message.sts_acr.actl_flags_extd:X4} {Description.GetAcrFlagsExtDescription(message.sts_acr.actl_flags_extd)}" +
              $"\nnHardwareType: {message.sts_acr.nHardwareType}" +
              $" | nExtFeatureType: 0x{message.sts_acr.nExtFeatureType:X2}" +
              $"\nnExtFeatureStatus: {Utilities.ConvertByteArrayToHexString(message.sts_acr.nExtFeatureStatus, message.sts_acr.nExtFeatureStatus.Length)} \n"+
              $"{Description.GetExtFeatureStatusDescription(message.sts_acr.nExtFeatureStatus)}\n" 
              );
            }
            else
            {
                strBuffer.Append("| Not defined \n");
            }
            return strBuffer.ToString();
        }
        
        //Response to command 408
        public string ProcessTimezoneStatus(SCPReplyMessage message)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append($"[{DateTime.Now}]" +
                $" **SCPReplySrTz**| SCP-{message.SCPId}" +
                $" | first: {message.sts_tz.first}" +
                $" | count: {message.sts_tz.count}" +
            $" | status: {Utilities.ConvertShortArraytoHexString(message.sts_tz.status, message.sts_tz.count)}\n" 
            );
            int tznumber = message.sts_tz.first;
            for (int i = 0; i < message.sts_tz.count; i++)
            {
                sb.Append($"Timezone-{(tznumber + i)}  {Description.GetTzStatusDescription(message.sts_tz.status[i])}\n");
            }
            return sb.ToString();
        }


        //Response to command 409
        public string ProcessTriggerVariableStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | ** SCPReplySrTv ** " +
                $" | SCP-{message.SCPId}" +
                $" | first: {message.sts_tv.first}" +
                $" | count: {message.sts_tv.count}" +
                $" | status:{Utilities.ConvertShortArraytoHexString(message.sts_tv.status, message.sts_tv.count)}";
        }

        //Response to command 411
        public string ProcessMonitorPointGroupStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | ** SCPReplySrMpg ** " +
                $" | SCP-{message.SCPId}" +
                $" | mask_count: {message.sts_mpg.mask_count}" +
                $" | num_active: {message.sts_mpg.num_active}" +
                $" | active_mp_list: {Utilities.ConvertShortArraytoHexString(message.sts_mpg.active_mp_list,(int)message.sts_mpg.num_active*2)}";   
        }

        //Response to command 412
        public string ProcessAccessAreaStatus(SCPReplyMessage message)
        {
            string strAccessAreaStatus = $"[DateTime.Now] | **SCPReplySrAre**" +
                $" | SCP-{message.SCPId}" +
                $" | number: {message.sts_area.number}" +
                $" | flags: {message.sts_area.flags} , { Description.GetAreaFlagsDescription(message.sts_area.flags)} " +
                $" | Occupancy: {message.sts_area.occupancy}";
            return strAccessAreaStatus;
        }
           
        //Response to command 415
        public string ProcessRelayActivationCount(SCPReplyMessage message)
        {
            string strRelayActivationStatus = $"[{DateTime.Now}]" +
               $" | SCPReplyRelayCounts " + 
               $" | SCP-{message.SCPId}" +
               $" | SIO-{message.sio_relay_counts.sio_number}" +
               $" | num_relays: {message.sio_relay_counts.num_relays}" +
               $" | relay_counts: {Utilities.ConvertIntArraytoHexString(message.sio_relay_counts.data,message.sio_relay_counts.num_relays)}";
            return strRelayActivationStatus;           
        }
     
        // Response to command 416
        public string ProcessElevRelayInfo(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | SCPReplyElevRelayInfo | SCP-{message.SCPId} | ACR-{message.elev_relay_info.acr_number} " +
                $"\nstatus: {Utilities.ConvertByteArrayToHexString(message.elev_relay_info.status)} ";

        }
        // Response to command 1853
        public string ProcessStructureStatus(SCPReplyMessage message)
        {
            StringBuilder stringBuffer = new StringBuilder();
            SCPReplyMessage.StrSpec[] strStatus = message.str_sts.sStrSpec; //new SCPReplyMessage.StrSpec[message.str_sts.nListLength];
            string response = $"[{DateTime.Now}] | SCPReplyStrStatus | nListLength: {message.str_sts.nListLength} \n";
            stringBuffer.Append(response);           
                for ( int i = 0; i < message.str_sts.nListLength; i++) {
                stringBuffer.Append($"{Description.GetStatusTypeDescription(strStatus[i])} \n");
            }
            return stringBuffer.ToString();            
        }

        // Process Command Status
        public string ProcessCommandStatus(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}] | **SCPReplyCmndStatus**" +
                $" |SCPID-{message.SCPId} |Status: {Description.GetCommandStatusDescription(message)}" +
                $" |Command Tag: {message.cmnd_sts.sequence_number}";            
        }
            
    }
}
