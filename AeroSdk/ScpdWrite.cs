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
using System.Runtime.InteropServices;


namespace AeroChat
{ 
    public class ScpdWrite
    {
        IGui igui;
        public ScpdWrite()
        {

        }


        // Write Command - String Based
        public bool WriteCommand(string command)
        {
            // send the command
            return SCPDLL.scpConfigCommand(command);
        }
        public bool WriteCommandWithTag(string command, int tag)
        {
            return SCPDLL.scpConfigCommandWithTag(command, tag);            
        }

        // WriteCommand - Stucture Based
        public bool WriteCommand(short command, IConfigCommand cfg)
        {
            SCPConfig scp = new SCPConfig();
            return scp.scpCfgCmndEx((Int16)command, cfg);         
        }

        // Wait 
        public void WaitMilliseconds(int milisec)
        {
            Thread.Sleep(milisec);
        }


        // Driver Functions
        #region Debug Functions
        public bool WriteDebugMessage(string message)
        {
            return SCPDLL.scpDebug((int)enSCPMessageType.SCP_MESSAGE, message);
        }

        public int FilterDebugFile(int scpid)
        {
           return SCPDLL.scpDebugSetScpId(scpid);
        }

        public bool TurnOffDebug(string file)
        {
            return SCPDLL.scpDebugSetFile((int)enSCPDebugLevel.enSCPDebugOff, file);
        }
        //////
        // Method: TurnOnDebug
        // 
        // Turn on debugging to a debug file
        //
        //////
        public bool TurnOnDebug()
        {
            // Sets the debugging level to the level passed in. When debugging is enabled the following file name will be used: SCPDEBUG.txt.
            // Some example debug levels are:
            // 
            //   enSCPDebugOff: Turn off debugging
            //   enScpDebugToFile: Turn on debugging to a debug file
            //
            // See API reference for more details
            //
            return SCPDLL.scpDebugSet((int)enSCPDebugLevel.enSCPDebugToFile);
        }



        #endregion

        #region Command Tag Support functions
        // Get the tag of the last command sent to the controller
        public int GetLastTagSent(short scpid)
        {
            return SCPDLL.scpGetTagLastSent(scpid);
        }
       
       // Get the tag of the last command posted in the buffer 
        public int GetLastTagPosted(short scpid)
        {
            return SCPDLL.scpGetTagLastPosted(scpid);
        }

        public string GetDownloadMap(short scpid)
        {
           short[] loadMap = new short[30];
            StringBuilder sb = new StringBuilder(); 
            GCHandle handle = GCHandle.Alloc(loadMap, GCHandleType.Pinned);
            try
            {
                IntPtr pointer = handle.AddrOfPinnedObject();
                sb.Append($"scpGetDownloadMap:{ SCPDLL.scpGetDownloadMap(scpid, pointer)} \n");
                sb.Append(Utilities.ConvertShortArraytoHexString(loadMap, 30));
            }
            finally
            {
                if (handle.IsAllocated)
                {
                    handle.Free();
                }
            }

            return sb.ToString();
          
        }

        public string GetPostError()
        {
            return GetPostErrorDescription(SCPDLL.scpGetPostError());
        }
       

        private string GetPostErrorDescription(int posterror)
        {
            string description ="";
            switch (posterror)
            {
                case (short) enCmndPost.enCpNoError: description = "No error (0): the last post was OK"; break;
                case(short) enCmndPost.enCpScpNum: description = "Invalid SCP"; break;
                case(short) enCmndPost.enCpOffLine: description = "The SCP is offline"; break;
                case(short) enCmndPost.enCpBusy: description = "Busy: no buffers available for posting"; break;
                case(short) enCmndPost.enCpMissingPrereq: description = "Prerequisite command has not been sent"; break;
                case(short) enCmndPost.enCpInvalidData: description = "Invalid data was detected in command"; break;
                default: break;
            }
            return description;
        }

        #endregion

        #region Communication driver support functions

        public int GetDllVersion()
        {
            return SCPDLL.scpGetDllVersion();
        }


     
       

        public string GetDriverState(short channelid )
        {       
            return GetDriverStateDescription(SCPDLL.scpGetDriverState(channelid));
        }


        private string GetDriverStateDescription(int state)
        {
            string description = "none";
            switch (state)
            {
                case (int)SCPDLL.p_state.PS_OFF: description = "Inactive"; break;
                case (int)SCPDLL.p_state.PS_IDLE: description = "Idle"; break;
                case (int)SCPDLL.p_state.PS_TX: description = "Sending a Message"; break;
                case (int)SCPDLL.p_state.PS_WSYNC: description = "Waiting for the sync byte"; break;
                case (int)SCPDLL.p_state.PS_WSYNC2: description = "Waiting for the 2nd byte"; break;
                case (int)SCPDLL.p_state.PS_RXHDR: description = "Receiving the rest of the header"; break;
                case (int)SCPDLL.p_state.PS_RXMSG: description = "Receiving the message body"; break;
                case (int)SCPDLL.p_state.PS_DONE: description = "Complete, return to user"; break;
                case (int)SCPDLL.p_state.PS_ERR: description = "Error, waiting for timeout"; break;
                case (int)SCPDLL.p_state.PS_WCNCT: description = "Waiting for connection to happen"; break;
                case (int)SCPDLL.p_state.PS_WRECNCT: description = "Waiting for reconnection time"; break;
                
                default: break;


            }

            return description;
        }

        // This function takes the SCP ID and a UTC time and will convert it to the local time for that SCP.
        public string GetScpLocalTime(short scpid, int etime)
        {
            long seconds = SCPDLL.GetScpLocalTime(scpid, etime);
            return $" {seconds} {DateTimeOffset.FromUnixTimeSeconds(seconds).DateTime}";
        }


        public string GetStrScpLocalTime(short scpid, int etime)
        {
            long seconds = SCPDLL.GetScpLocalTime(scpid, etime);
            
            return DateTimeOffset.FromUnixTimeSeconds(seconds).DateTime.ToString();
        }
        #endregion

        

        // SCP Communication Status functions
        public string CheckOnline(string strScpId)
        {
            short scpid = 0;
            short.TryParse(strScpId, out scpid);
            return CheckOnline(scpid);
        }
        public string CheckOnline(short scpid)
        {
            short resp = SCPDLL.scpCheckOnline(scpid);
            return $"SCP-{scpid}...{(resp==1?"Online": "Offline")}";   
        }

        public string CheckAttached(short scpid)
        {
            short resp = SCPDLL.scpCheckAttached(scpid);
            string strResp = "";
            switch (resp)
            {
                case 0: strResp = "Not Attached"; break;
                case 1: strResp = "1 - Primary"; break;
                case 2: strResp = "2 - Secondary"; break;
                default: strResp = "Unknown"; break;
            }           
            
            return strResp;
        }
      
        // Send command 203 - Shutdown
        public void Shutdown()
        {
            // Closes and deletes any existing communications channels and close the debug file.
            SCPDLL.scpConfigCommand("203 0");
        }
        

        // Functions to establish connection with the controller    
        public void StartIPClientConnection()
        {
            // Command 011 - System Level Specification
            //SCPDLL.scpConfigCommand("11 512 512 0 0 1 0 0 0 0 0");

            // Command 012 - Create Channel
            SCPDLL.scpConfigCommand("012 0 7 3001 0 4000 15000 \"\" 0");

            //CC_CHANNEL channelcfg = new CC_CHANNEL()
            //{
            //    nChannelId = 44,
            //    cType = 7,
            //    cPort = 3001,
            //    timer1 = 4000
            //};

            //SCPConfig scp = new SCPConfig();
            //scp.scpCfgCmndEx((short)enCfgCmnd.enCcCreateChannel, channelcfg);

            CC_ACR acrConfig = new CC_ACR()
            {

            };

        }

        public void StartIPClientConnectionTLSRequired()
        {
            StartIPClientConnection(263);
            //StartIPClientConnection(775);
        }

        public void StartIPClientConnection(short type)
        {

            SCPDLL.scpConfigCommand($"012 44 {type} 3001 0 4000 15000 \"\" 0");
        }
        

        // Start IP Server connection        
        public void StartIPServerConnection(string strIpAddress, string strSCPId)
        {


            // Command 011 - System Level Specification
            //SCPDLL.scpConfigCommand("11 512 512 0 0 1 0 0 0 0 0");

            
            // Command 012 - Create Channel
            SCPDLL.scpConfigCommand("012 257 4 0 0 3000 15000 \"\" 0");

            // Command 1013 - Create 
            SCPDLL.scpConfigCommand($"1013 { strSCPId} 0 4 3 5000 \" { strIpAddress }\" \"\" 15000  0  0  0  0 \"\"");

            // Command 207 - Attach SCP to Channel
            SCPDLL.scpConfigCommand($"207 {strSCPId}  257 0");

            //CC_ATTACHSCP attachscp = new CC_ATTACHSCP()
            //{
            //    nSCPId = 1234,
            //    nChannelId = 257
            //};

            //SCPConfig scp = new SCPConfig();
            //scp.scpCfgCmndEx((short)enCfgCmnd.enCcAttachScp, attachscp);

        }

    }
}

