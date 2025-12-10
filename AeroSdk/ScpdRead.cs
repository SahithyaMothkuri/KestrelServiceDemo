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
using System.Drawing;

namespace AeroChat
{
    public class ScpdRead
    {
        private bool shutdownFlag;
        private bool _newConnection = false;
        private bool _iPClientEnable = false;

        public bool IPClientEnable 
        { 
            get => _iPClientEnable ;
            set => _iPClientEnable = value; 
        }

        private Color _statusColor = Color.Yellow;
        private Color _commandStatusColor = Color.Orange;
        private Color _nakStatusMessage = Color.Red;

        // Colors for type of messages
        private bool _siosOnlineOnly = false;
        private bool _commandStatusEnabled = true;
        private int _siosCounter = 0;
        
        IGui igui;
        ScpdWrite _scpdWrite;
        SCPReplyMessage message;
        short[] _expectedTransactionFields= new short[5];

        private DateTime _startTime;
        private int _elapseTime= 5000;
        private bool _IsWaitingFor = false;

      
      
        public ScpdRead()
        {
            shutdownFlag = false;
        }

        public ScpdRead(IGui igui)
        {
            this.igui = igui;
        }

        public bool SiosOnlineOnly
        {
            get => _siosOnlineOnly;
            set=>_siosOnlineOnly=value;
        }

       

        public bool CommandStatusEnabled
        {
            set=> _commandStatusEnabled = value;
        }

        public void StartSiosCounter(int counter)
        {
            _siosCounter = counter;
        }

        public ScpdRead(IGui igui, ScpdWrite scpdWrite)
        {
            this.igui = igui;
            _scpdWrite = scpdWrite;
        }

        // The main program will signal for thread shutdown using this method
        public void SetShutdownFlag()
        {
            SCPDLL.scpDebugSet((int)enSCPDebugLevel.enSCPDebugToFile);
            Thread.Sleep(100);
            shutdownFlag = true;
        }

        // Entry point for the thread which will keep the thread alive until shutdown is signaled
        public void GetScpdMessagesUntilShutdown()
        {
            while (shutdownFlag == false)
            {
                GetScpdMessage();
                Thread.Sleep(10);
            }
        }

        // The reply message class is populated with replies from the driver
        // This method runs the driver and must be continuously called. Without continuously calling this method, 
        // connections will fall offline and transactions will not make their way into the host software.

        private void GetScpdMessage()
        {
            

            short msgSize = SCPDLL.GetScpReplySize();
            bool messageAvailable = false;
            SCPReplyMessage message = new SCPReplyMessage();
            if (message.GetMessage())
            {
                messageAvailable = true;
                ProcessMessage(message);
            }
            if (_IsWaitingFor)
            {
                DateTime currentTime = DateTime.Now;
                TimeSpan timeDifference = currentTime - _startTime;
                if (timeDifference.TotalMilliseconds > _elapseTime)
                {
                    igui.LogMessageWithColor($"[{DateTime.Now}] | TIMEOUT - Expected Transaction NOT received", Color.Red);
                    _IsWaitingFor = false;
                }
                else
                {
                    if (messageAvailable)
                    {
                        //compare the message
                        if (_expectedTransactionFields[0] == message.SCPId)
                            if (message.ReplyType == (short)enSCPReplyType.enSCPReplyTransaction) // Check if it is a controller transaction
                                if (_expectedTransactionFields[1] == message.tran.tran_type)
                                    if(_expectedTransactionFields[2] == message.tran.tran_code)
                                        if(message.tran.source_type == _expectedTransactionFields[3])
                                            if (message.tran.source_number == _expectedTransactionFields[4])
                                            {
                                                _IsWaitingFor = false;
                                                igui.LogMessageWithColor($"[{DateTime.Now}] | OK - Expected transaction received", Color.Green);
                                            }
                    }
                }
            }        
        }

        private void ProcessMessage(SCPReplyMessage message)
        {
            Transaction transaction = new Transaction(igui, _scpdWrite);
            StatusResponses response = new StatusResponses(igui, _scpdWrite);

            WebConfig webConfig = new WebConfig();

            // message.SCPId contains the SCPID that sent the message
            // message.ReplyType contains the reply type - test the reply type to determine how to process. 
            // See HIDAero_scp_in.h > Enumeration enSCPReplyType for enumerations to test against
            //  All would be processed in a complete application. This sample implements a few examples (not commented out below)

            string strMessage = null;
            Color msgcolor = Color.White;


            switch (message.ReplyType)
            { 
                // case (int)enSCPReplyType.enSCPReplyUnknown:                              // 00 - not recognized: passed on as is
                //case (int)enSCPReplyType.enSCPReplyACK: strMessage = "Ack"; msgcolor = _commandStatusColor;  break;		                            // 01 - ACK        
                case (int)enSCPReplyType.enSCPReplyCommStatus: strMessage = ProcessCommStatusReply(message, response); break;   // 02 - comm_status
                case (int)enSCPReplyType.enSCPReplyNAK: strMessage = ProcessNakReply(message);msgcolor = _nakStatusMessage; break;                           // 03 - NAK
                case (int)enSCPReplyType.enSCPReplyIDReport: strMessage = ProcessIDReportReply(message, response);msgcolor = _statusColor; break;     // 04 - ID Report                
                // case (int)enSCPReplyType.enSCPReplyUTAGReport                            // 05 - UTAG report
                case (int)enSCPReplyType.enSCPReplyTranStatus:  strMessage = response.ProcessTransactionLogStatus(message); msgcolor = _statusColor; break;                  // 06 - transaction log status                      
                case (int)enSCPReplyType.enSCPReplyTransaction: transaction.ProcessTransactionLogEvent(message); break;                                          // 07 - transaction log event                    
                case (int)enSCPReplyType.enSCPReplySrMsp1Drvr:  strMessage = response.ProcessSIOCommDriverStatus(message); msgcolor = _statusColor; break;       // 08 - status: MSP1 (SIO comm) driver
                case (int)enSCPReplyType.enSCPReplySrSio: strMessage = ProcessSioReplyStatus(message, response); msgcolor = _statusColor; break;                 // 09 - status: SIO
                case (int)enSCPReplyType.enSCPReplySrMp:	strMessage = response.ProcessMonitorPointStatus(message); msgcolor = _statusColor; break;	                         // 10 - status: Monitor Point
                case (int)enSCPReplyType.enSCPReplySrCp: strMessage = response.ProcessControlPointStatus(message); msgcolor = _statusColor;  break;                            // 11 - status: Control Point  
                case (int)enSCPReplyType.enSCPReplySrAcr: strMessage = response.ProcessACRStatus(message); msgcolor = _statusColor;  break;                //12 - status: Access Control 
                case (int)enSCPReplyType.enSCPReplySrTz: strMessage = response.ProcessTimezoneStatus(message); msgcolor = _statusColor;  break;              //13 - status: Timezone
                case (int)enSCPReplyType.enSCPReplySrTv: strMessage = response.ProcessTriggerVariableStatus(message); msgcolor = _statusColor; break;      //14 - status: Trigger Variable
                case (int)enSCPReplyType.enSCPReplyCmndStatus: strMessage = response.ProcessCommandStatus(message); msgcolor = _commandStatusColor; break;  //15 - Direct command delivery status
                case (int)enSCPReplyType.enSCPReplySrMpg: strMessage = response.ProcessMonitorPointGroupStatus(message); msgcolor = _statusColor;  break;   //16 - status: Monitor Point Group
                case (int)enSCPReplyType.enSCPReplySrArea: strMessage = response.ProcessAccessAreaStatus(message); msgcolor = _statusColor; break;          //17 - status: Access Area
                // case (int)enSCPReplyType.enSCPReplyBioAddResult,		                    // 19 - Bio Add/Modify/Delete Result
                case (int)enSCPReplyType.enSCPReplyStrStatus: strMessage =response.ProcessStructureStatus(message); msgcolor = _statusColor; break;  // 20 - SCP Structure Status report, response to command 1853
                // case (int)enSCPReplyType.enSCPReplyCmndStatusExt,                        // 23 - Extended Direct command delivery status
                case (int)enSCPReplyType.enSCPReplyLoginInfo: strMessage = ProcessLoginInfo(message); break;		                    // 24 - Login info
                // case (int)enSCPReplyType.enSCPReplyPkgInfo,			                    // 25 - Installed package information
                // case (int)enSCPReplyType.enSCPReplyWebConfigNotes,		                // 26 - Web Config Notes
                case (int)enSCPReplyType.enSCPReplyWebConfigNetwork: strMessage = webConfig.ProcessWebNetworkSettings(message);  break;                  // 27 - Web Config Network > example implemented
                case (int)enSCPReplyType.enSCPReplyWebConfigHostCommPrim: strMessage = webConfig.ProcessHostCommunicationPrimarySettings(message); break; // 28 - Host Config


                // case (int)enSCPReplyType.enSCPReplyWebConfigHostCommAlt		            // 29 - Web Config Host Comm
                // case (int)enSCPReplyType.enSCPReplyWebConfigSessionTmr		            // 30 - Web Config Session Timer
                // case (int)enSCPReplyType.enSCPReplyWebConfigWebConn			            // 31 - Web Config Web Connection
                // case (int)enSCPReplyType.enSCPReplyWebConfigAutoSave		                // 32 - Web Config Auto Save
                // case (int)enSCPReplyType.enSCPReplyWebConfigNetDiag			            // 33 - Web Config Network Diagnostic
                // case (int)enSCPReplyType.enSCPReplyWebConfigTimeServer		            // 34 - Web Config Time Server
                // case (int)enSCPReplyType.enSCPReplyWebConfigCentralStation	            // 35 - Web Config Central station
                // case (int)enSCPReplyType.enSCPReplyWebConfigCardDBSize		            // 36 - Web Config Card DB Size
                // case (int)enSCPReplyType.enSCPReplyWebConfigDiagnostics		            // 37 - Web Config Diagnostics
                // case (int)enSCPReplyType.enSCPReplyCertInfo					            // 38 - Web Config Cert Info
                case (int)enSCPReplyType.enSCPReplyElevRelayInfo: strMessage = response.ProcessElevRelayInfo(message); msgcolor = _statusColor; break;				            // 39 - Elevator Relay Status Info
                // case (int)enSCPReplyType.enSCPReplySrFileInfo				            // 40 - File Information
                // case (int)enSCPReplyType.enSCPReplyOsdpPassthrough = 50	                // 50 - OSDP passthrough
                case (int)enSCPReplyType.enSCPReplySioRelayCounts: strMessage = response.ProcessRelayActivationCount(message); msgcolor = _statusColor; break;  // 51 - SIO relay counts

                // RESPONSE TO READ COMMANDS

                // case (int)enSCPReplyType.enSCPReplyAdbs=enCcScpAdbSpec,
                // case (int)enSCPReplyType.enSCPReplyAccException=enCcAccException,
                // case (int)enSCPReplyType.enSCPReplyMP=enCcMP,
                // case (int)enSCPReplyType.enSCPReplyCP=enCcCP,
                // case (int)enSCPReplyType.enSCPReplyACR=enCcACR,
                case (int)enSCPReplyType.enSCPReplyTimezone: strMessage = ProcessTimezoneConfigReply(message); msgcolor = Color.MistyRose;break; //Reponse to command 1707: Read Time zone confiuration
                // case (int)enSCPReplyType.enSCPReplyHoliday=enCcScpHoliday,
                case (int)enSCPReplyType.enSCPReplyAlvl: strMessage = ProcessAlvlReply(message); msgcolor = Color.MistyRose; break;// Response to command 1814: Read Accesslevels
                // case (int)enSCPReplyType.enSCPReplyTrgr=enCcTrgr,
                // case (int)enSCPReplyType.enSCPReplyTrgr128=enCcTrgr128,    
                case (int)enSCPReplyType.enSCPReplyCard:  strMessage = ProcessCardReply(message); msgcolor = Color.MistyRose; break;   //  Response to command 1709: 5304 Read Card Records
                //case (int)enSCPReplyType.enSCPReplyCard255FF: strMessage = ProcessCardReply8304(message); msgcolor = Color.MistyRose; break;    // Response to command 1709: 8304 Read Card Records
                // case (int)enSCPReplyType.enSCPReplyMemRead=enCcMemRead
                default: break;
            }
            if (!String.IsNullOrEmpty(strMessage)){

                igui.LogMessageWithColor(strMessage, msgcolor);
            }
        }

        public int StartTimer(short[] expectedTransactionFields)
        {
            Array.Copy(expectedTransactionFields, _expectedTransactionFields, 5);
            _IsWaitingFor = true;
            _startTime = DateTime.Now;
            return 0;
        }

        private string ProcessSioReplyStatus(SCPReplyMessage message, StatusResponses  response)
        {           
           if (--_siosCounter >= 0)
           {
               response.SiosOnlineOnly = _siosOnlineOnly;
           }
           else
           {
               response.SiosOnlineOnly = false;
           }
           return response.ProcessSioStatus(message);
            
        }
        
        // Reply to read a card in the card DB
        private string ProcessCardReply(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}]" +
                $" | Card number: {message.adbc.card_number}" +
                $" | PIN: {new string(message.adbc.pin).TrimEnd('\0')}" +
                $" | flags: {message.adbc.flags}" +
                $" | Access Levels: {Utilities.ConvertShortArraytoHexString(message.adbc.alvl, message.adbc.alvl.Length)}" +
                $" | Activation Time: {message.adbc.act_time}" +
                $" | Deactivation Time: { message.adbc.dact_time}" +
                $" | Antipassback Loc: {message.adbc.apb_loc}" +
                $" | Use count: { message.adbc.use_count}";
        }

        private string ProcessAlvlReply(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}]" +
                $" | SCP ID-{message.alvl.scp_number}" +
                $" | Alvl number: {message.alvl.alvl_number}" +
                $" | Tz: {Utilities.ConvertShortArraytoHexString(message.alvl.tz, 64)}";
        }

        private string ProcessCardReply8304(SCPReplyMessage message)
        {
            string strpin = new string(message.adbc.pin).TrimEnd('\0');
            StringBuilder sb = new StringBuilder(); 
            //string fields =
            sb.Append(
                $"[{DateTime.Now}]  | Card number: {message.adbc.card_number}" +
                $" | PIN: {strpin}" +
                $" | flags: {message.adbc.flags}" +
                $" | Access Levels: {Utilities.ConvertShortArraytoHexString(message.adbc.alvl, message.adbc.alvl.Length)}" +
                $" | Activation Time: {message.adbc.act_time}| Deactivation Time: {message.adbc.dact_time}" +
                $" | Antipassback Loc: {message.adbc.apb_loc}" +
                $" | Use count: {message.adbc.use_count}");

            //byte[,] freeformData = message.adbc.alvl;
            //byte[] largeEncodedIdData = new byte[10];
            //Buffer.BlockCopy(freeformData, 0, largeEncodedIdData, 0, 10);
            //sb.Append($" | Large encoded ID: {Utilities.ConvertByteArrayToHexString(largeEncodedIdData,10)}");

            return sb.ToString();
        }

        private string ProcessTimezoneConfigReply(SCPReplyMessage message)
        {
            int numOfIntervals = message.tz.intervals;
            tz_int[] intervals = message.tz.i;
            StringBuilder sb = new StringBuilder();           
            sb.Append($"Timezone-{message.tz.number}| Mode: {message.tz.mode}| Num of intervals: {numOfIntervals}");
            for (int i = 0; i < numOfIntervals; i++)
            {
               sb.Append($"Interval {i}" +
               $"| i_days: {intervals[i].i_days}| i_start: {intervals[i].i_start}| i_end: {intervals[i].i_end}");         
            }  
            return sb.ToString();
        }
        private string ProcessIDReportReply(SCPReplyMessage message, StatusResponses response)
        {
            string strResponse = response.ProcessIDReport(message);
            if (_iPClientEnable && _newConnection)
            {
                // Get SCPID from message
                string tempScpid = message.SCPId.ToString();
                _newConnection = false;
                Thread.Sleep(10);
                // Validate inbound controller connection
                SCPDLL.scpConfigCommand($"1107 0 {tempScpid} 0 0 0 0 3 60000 33 615 388 64 1000 1024 1024 21600  0 255 255  128 10000 0  0  0  0");
                SCPDLL.scpConfigCommand($"0302 {tempScpid} 0");
                SCPDLL.scpConfigCommand($"303 {tempScpid} -2");              
            }
            return strResponse;
        }

        private string ProcessNakReply(SCPReplyMessage message)
        {
            
            return $"[{DateTime.Now}] SCPID- {message.SCPId} " +
                $"| **SCPReplyNAK** | NAK reason: {GetNakReasonDescription(message)}" +
                $"| Data: {message.nak.data}" +
                $"| command: {Utilities.ConvertByteArrayToHexString(message.nak.command, 20)}| Description code: { message.nak.description_code}";
          
        }

        private string GetNakReasonDescription(SCPReplyMessage message)
        {
            string description = "";
            switch (message.nak.reason)
            {
                case (int) 0: description = "Invalid Packet Header"; break;
               
                case (int) 4: description = "Command content error"; break;
                case (int) 5: description = "Cannot execute - requieres password logon"; break;
                case (int) 6: description = "The port is standby mode and cannot execute this command"; break;
                case (int) 7: description = "Failed logon - password and/or encryption key"; break;
                case (int) 8: description = "Command not accepted, controller is running in degraded mode and only a limited number of commands are accepted"; break;
                default: description = "Invalid command type"; break;
            }
            return description;
        }
        private string ProcessCommStatusReply(SCPReplyMessage message, StatusResponses response)
        {
            if (message.comm.status == (int)enSCPComm.enSCPCommOk &&
                message.comm.error_code == (int)enSCPCommErr.enSCPCommNoError)
            {
                _newConnection = true;
            }
            return response.ProcessCommStatus(message);           
        }

        // Process Login Information
        private string ProcessLoginInfo(SCPReplyMessage message)
        {
            return $"[{DateTime.Now}]" +
                $"| SCPID-" + message.SCPId.ToString() +
                $"| ** LogInfo** " +
                $"| Name: " + new string(message.login_info.name).Trim(new char[] { '\0' }) +
             $"| Notes: " + new string(message.login_info.notes).Trim(new char[] { '\0' }) +
             $"| User ID: {message.login_info.userId}" +
             $"| User Type: {message.login_info.userType}";           
        }
    }
}

