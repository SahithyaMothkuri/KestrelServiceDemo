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
using System.Diagnostics.Contracts;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Net;
using System.Reflection;

namespace AeroChat
{
	public class AeroHost
    {
        const string version = "1.4.15";

		private readonly IGui igui;

		// Core classes for commands out and responses in to the driver
		private readonly  ScpdWrite _scpdWrite;
		private readonly  ScpdRead _scpdRead;
        //static public Flags _hostFlags;


        // Create objects in order to send commands
        static Controller _controller; // instantiate object for all controller-related commands
        static Reader _reader; // instantiate object for all reader-related commands
        //static AeroHostCommands _aeroHostCommands;

        // Thread we will use to monitor all responses from the driver, and continually run the driver
        static Thread _threadRead;
        static Thread _threadTimer;
        private static bool _stopTimer = false;

        public static bool ipClientConnection = false;
        private bool _IsMsgLog = true;

        public AeroHost(IGui _igui, ScpdWrite writer, ScpdRead reader)
        {
			igui = _igui;
			_scpdWrite = writer;
			_scpdRead = reader;

			_scpdWrite = new ScpdWrite();
            _scpdRead = new ScpdRead(igui, _scpdWrite);
            
            DisplayMessage("******************* ");
            DisplayMessage("*    AeroChat     * ");
            DisplayMessage("******************* ");
            DisplayMessage($"Ver. {version} \n");

            igui.LogMessage($"[{DateTime.Now}]| Starting Session");
            ExecuteGetDLLVersion();

            _controller = new Controller(_scpdWrite, igui); // instantiate object for all controller-related commands
            ExecuteCommand(_scpdWrite.TurnOnDebug); // turn on the debug for the driver log 

            if (ExecuteCommand(_controller.SystemLevelSpec))
            {
                DisplayMessage("Ready to receive commands...");
                StartGetMessageThread();
            }
        }

		public void Start()
		{
			DisplayMessage("AeroHost starting...");

			// If AeroHost internally starts ScpdRead thread:
			_scpdRead.GetScpdMessagesUntilShutdown();

			// Or if AeroHost initializes the controller:
			// Initialize connection, send login, etc.
		}

		private bool ExecuteCommand(Func<bool> commandMethod)
        {
            bool result = commandMethod();
            igui.LogMessage($"{commandMethod.Method.Name}...{(result ? "[OK]" : "[Fail]")}");
            return result;
        }

        private bool ExecuteStringCommand(string strCommand)
        {
            bool result = _scpdWrite.WriteCommand(strCommand);
            igui.LogMessage($"StringCommand(\'{strCommand}\')...{(result ? "[OK]" : "[Fail]")}");
            return result;

        }
        public int ProcessFileLineInput(string line)
        {
            int resp = 0;
            _IsMsgLog = false;
            resp = ProcessUserInput(line);
            _IsMsgLog = true;
            return resp;
        }

        // Process User text input
        public int ProcessUserInput(string consoleInput)
        {
            int resp = 0;
            //Filtering leading whitespaces
            consoleInput = consoleInput.TrimStart();
            //Filtering comments
            if (consoleInput[0] != '#' && consoleInput[0] != ';')
            {
                //if (_IsMsgLog) igui.LogMessage($"[{DateTime.Now}] ==> {consoleInput}");
                DisplayInput(consoleInput, _IsMsgLog);

                string[] fields = consoleInput.Split();


                if (ExecuteAeroSdkCommand(consoleInput, fields) == -2)
                {


                    switch (fields[0])
                    {

                        case "start": ExecStart(fields); break;
                        case "checkonline": ExecCheckOnline(fields); break;
                        case "checkattached": ExecuteCheckAttached(fields); break;
                        case "getlocaltime": ExecuteSCPLocalTime(fields); break;
                        case "getlasttagsent": ExecuteGetLastTagSent(fields); break;
                        case "getlasttagposted": ExecuteGetLastTagPosted(fields); break;
                        case "getdllversion": ExecuteGetDLLVersion(); break;
                        case "getposterror": ExecuteGetPostError(); break;
                        case "getdownloadmap": ExecuteGetDownloadMap1(fields); break;
                        case "exit": ExecuteExit(); break;
                        case "writedebugmessage": ExecuteWriteDebugMessage(fields); break;
                        case "filterdebug": ExecuteFilterDebug(fields); break;
                        case "getdriverstate": ExecuteGetDriverState(fields); break;
                        case "wait": ExecuteWait(fields); break;
                        case "network": ExecuteNetworkSettings(fields); break;
                        case "addcard": ExecuteAddCard(fields); break;
                        //case "addcard2": ExecuteAddCard2(fields); break;
                        case "addc&dformat": ExecuteAddClockAndDataFormat(fields); break;
                        case "readcard": ExecuteReadCard(fields); break;
                        case "createscp": ExecuteCreateScp(fields); break;
                        case "createchannel": ExecuteCreateChannel(fields); break;
                        case "addreader": ExecuteAddReader(fields); break;
                        case "menu": DisplayMenu(); break;
                        case "initx1100": ExecuteInitX1100(fields); break;
                        case "addsiochannel": ExecuteAddSioChannel(fields); break;
                        case "addx100": ExecuteAddSio(fields, "x100"); break;
                        case "addx200": ExecuteAddSio(fields, "x200"); break;
                        case "addx300": ExecuteAddSio(fields, "x300"); break;
                        case "addv300": ExecuteAddSio(fields, "v300"); break;
                        case "addacr": ExecuteAddAcr(fields); break;
                        case "addmonitorpoint": ExecuteAddMonitorPoint(fields); break;

                        case "addcontrolpoint": ExecuteAddControlPoint(fields); break;
                        case "changeacrmode": ExecuteChangeAcrMode(fields); break;
                        case "addtrigger": ExecuteAddTrigger(fields); break;
                        case "getsiosonline": ExecuteGetSiosOnline(fields); break;

                        case "clear": ExecuteClearLog(); break;
                        case "sendcmndwithtag": resp = ExecuteAeroSdkCommandWithTag(consoleInput, fields); break;
                        case "waitfor": resp = ExecuteWaitFor(fields); break;


                        default: DisplayWhat(); break;
                    }
                }

            }
            else
            {
                // Log comment
                DisplayComment(consoleInput, _IsMsgLog);
            }
            return resp;

        }

        // ExecuteGetPostError
        private void ExecuteGetPostError()
        {
            DisplayFunctionResponse(_scpdWrite.GetPostError());
        }

        // Execute WaitFor
        private int ExecuteWaitFor(string[] fields)
        {
            int resp = 0;
            SCPReplyMessage expectedMessage = new SCPReplyMessage();
            short[] transactionFields = new short[5];
            short scpid = 0;
            short tranType = 0;
            short tranCode = 0;
            short sourceType = 0;
            short sourceNumber = 0;
            if (short.TryParse(fields[1], out scpid) &&
                short.TryParse(fields[2], out tranType) &&
                short.TryParse(fields[3], out tranCode) &&
                short.TryParse(fields[4], out sourceType) &&
                short.TryParse(fields[5], out sourceNumber))
            {
                transactionFields[0] = scpid;
                transactionFields[1] = tranType;
                transactionFields[2] = tranCode;
                transactionFields[3] = sourceType;
                transactionFields[4] = sourceNumber;
                _scpdRead.StartTimer(transactionFields);
            }
            else
            {
                DisplayCommandInfo("waitfor <scpid> <tran_type> <tran_code> <source_type> <source_number>");
                resp = -1;
            }


            return resp;
        }

        
        // Get the status of all SIOs
        private void ExecuteGetSiosOnline(string[] fields)
        {
            if (fields.Length >= 2)
            {
                int scpId = 1;
                if (Int32.TryParse(fields[1], out scpId))
                {
                    _scpdRead.SiosOnlineOnly = true;
                    _scpdRead.StartSiosCounter(33);
                    _controller.GetAllSiosStatus((short)scpId);
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("getallsiostatus <scpId>");
            }
        }
           
        // Add Clock and Data format
        private void ExecuteAddClockAndDataFormat(string[] fields)
        {
            if (fields.Length >= 3)
            {
                int scpId = 1;
                int formatnumber = 0;
                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out formatnumber))
                {
                    _controller.AddClockandDataFormat((short)scpId, (short)formatnumber);
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("addc&dformat <scpId> <formatNumber>");
            }
        }
       
        // Change the ACR Mode
        private void ExecuteChangeAcrMode(string[] fields)
        {
            if (fields.Length >= 4)
            {
                int scpId = 1;
                int acr = 0;
                int mode = 5;

                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out acr) &&
                    Int32.TryParse(fields[3], out mode))
                {
                    if (!_controller.ChangeAcrMode((short)scpId, (short)acr, (short)mode))
                    {                        
                        FailMessage("Fail");
                    }
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("changeacrmode <scpId> <acr> <mode>");
            }
        }

        // Execute Add Trigger
        private void ExecuteAddTrigger(string[] fields)
        {
            if (fields.Length >= 2)
            {
                int scpId = 1;
                if (Int32.TryParse(fields[1], out scpId))
                {
                    _controller.AddTrigger((short)scpId);
                }
                else
                {                
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("addtrigger <scpId>");
            }
        }


        // Execute Clear Log
        private void ExecuteClearLog()
        {
            igui.ClearLogMessage();
        }

        //Display Menu
        private void DisplayMenu()
        {
            igui.LogMessage("*** MENU ***");
            igui.LogMessage("start");
            igui.LogMessage("checkonline");
            igui.LogMessage("checkattached");
            igui.LogMessage("getlocaltime");
            igui.LogMessage("getlasttagsent");
            igui.LogMessage("getlasttagposted");
            igui.LogMessage("getdllversion");
            igui.LogMessage("getposterror");
            igui.LogMessage("getdownloadmap");
            igui.LogMessage("writedebugmessage");
            igui.LogMessage("filterdebug");
            igui.LogMessage("getdriverstate");
            igui.LogMessage("wait");
            igui.LogMessage("network");
            igui.LogMessage("initx1100");
            igui.LogMessage("addcard");
            igui.LogMessage("readcard");
            igui.LogMessage("createscp");
            igui.LogMessage("createchannel");
            igui.LogMessage("addsiochannel");
            igui.LogMessage("addx100");
            igui.LogMessage("addx200");
            igui.LogMessage("addx300");
            igui.LogMessage("addreader");
            igui.LogMessage("addacr");
            igui.LogMessage("menu");
            igui.LogMessage("exit");
        }

        // Execute Aero SDK String command
        private int ExecuteAeroSdkCommand(string consoleInput, string[] fields)
        {
            int commandNumber = 0;
            int resp = 0; // Success
            if (int.TryParse(fields[0], out commandNumber))
            {
                string strCommand = consoleInput.Replace("> ", "");
                if (!_scpdWrite.WriteCommand(strCommand))

                    FailMessage("Fail");
                resp = -1; //Fail
            }
            else
            {
                //igui.LogMessage("What?");
                resp = -2;  // Not a sdk command
            }
            return resp;
        }

        private int ExecuteAeroSdkCommandWithTag(string consoleInput, string[] fields)
        {
            int tag = 0;
            int commandNumber = 0;
            int resp = 0; // Success
            if (int.TryParse(fields[1], out tag))
            {
                if (int.TryParse(fields[2], out commandNumber))
                {
                    string strCommand = consoleInput.Replace("> ", "");
                    string result = string.Join(" ", fields.Skip(2)); // Join the fields skipping the first
                    if (!_scpdWrite.WriteCommandWithTag(result, tag))
                        resp = -1; //Fail
                }
            }
            else
            {
                resp = -2;  // What?
            }
            return resp;
        }

        //Wait Function
        private void ExecuteWait(string[] fields)
        {
            int miliseconds = 0;
            if (fields.Length != 2)
            {
                igui.LogMessageWithColor("wait <num of milliseconds>", Color.Gray);
            }
            else
            {
                if (Int32.TryParse(fields[1], out miliseconds))
                {
                    DisplayMessage($"{DateTime.Now}  | Timer start");
                    Thread.Sleep(miliseconds);
                    DisplayMessage($"{DateTime.Now}  | Timer end");
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
        }

        // Get Driver State
        private void ExecuteGetDriverState(string[] fields)
        {
            int channelId = 1;
            if (fields.Length != 2)
            {
                DisplayCommandInfo("getdriverstate <channel id>");
            }
            else
            {
                if (Int32.TryParse(fields[1], out channelId))
                {
                    DisplayFunctionResponse(_scpdWrite.GetDriverState((short)channelId));
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
        }

        // DownloadMap1
        private void ExecuteGetDownloadMap1(string[] fields)
        {
            int startSCPId = 1;
            if (fields.Length != 2)
            {
                if (Int32.TryParse(fields[1], out startSCPId))
                {
                    DisplayFunctionResponse(_scpdWrite.GetDownloadMap((short)startSCPId));
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("getdownloadmap <scpid>");
            }
           
            
        }

        // Filter Debug
        private void ExecuteFilterDebug(string[] fields)
        {
            if (fields.Length != 2)
            {
                DisplayCommandInfo("filterdebugfile <spcid>");
            }
            else
            {
                int startSCPId = 1;
                if (Int32.TryParse(fields[1], out startSCPId))
                {
                    DisplayFunctionResponse($"SCPIDs filtered: {_scpdWrite.FilterDebugFile(startSCPId)}");
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
        }

        // WriteDebugMessage
        private void ExecuteWriteDebugMessage(string[] fields)
        {
            if (fields[1] != null)
            {
                if (!_scpdWrite.WriteDebugMessage(fields[1]))
                {
                    FailMessage("Faill to write the debug log");
                }
            }
            else
            {
                DisplayCommandInfo("writedebugmessage <message>");
            }
        }

        // Get Las Tag Sent
        private void ExecuteGetLastTagSent(string[] fields)
        {
            if (fields[1] != null)
            {
                int startSCPId = 1;
                if (Int32.TryParse(fields[1], out startSCPId))
                {
                    DisplayFunctionResponse($"Last Tag Sent...{_scpdWrite.GetLastTagSent((short)startSCPId)}");
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("getlastsent <scpId>");
            }
        }

        // Get Last Tag Posted
        private void ExecuteGetLastTagPosted(string[] fields)
        {
            if (fields.Length >= 2)
            {
                int startSCPId = 1;
                if (Int32.TryParse(fields[1], out startSCPId))
                {
                    DisplayFunctionResponse($"Last Tag Posted: {_scpdWrite.GetLastTagPosted((short)startSCPId)}");
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("getlasttagposted <scpId>");
            }
        }

        // Add Card
        private void ExecuteAddCard(string[] fields)
        {
            if (fields.Length >= 5)
            {
                int scpId = 1;
                int cardnumber = 0;
                int accesslevel = 1;
                int numberOfCards = 1;
                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out cardnumber) &&
                    Int32.TryParse(fields[3], out accesslevel) &&
                    Int32.TryParse(fields[4], out numberOfCards))
                {
                    DisplayMessage($"Adding {numberOfCards}  cards in progress");
                    for (int i = 0; i < numberOfCards; i++)
                    {
                        _controller.AddCredential((short)scpId, cardnumber + i, (short)accesslevel);
                        //igui.LogMessage("Adding card number "+ (cardnumber + i).ToString() +", Tag ("+_scpdWrite.GetLastTagPosted((short)scpId).ToString()+ ")");

                    }
                    DisplayMessage("Adding cards completed.");
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("addcard <scpId> <card number> <accesslevel> <numberOfCards>");
            }
        }

        //Add Card 2
        //private void ExecuteAddCard2(string[] fields)
        //{
        //    if (fields.Length >= 5)
        //    {
        //        int scpId = 1;
        //        int cardnumber = 0;
        //        int accesslevel = 1;
        //        int numberOfCards = 1;
        //        string strLargeEncodedId = "12345678901234567890";
        //        if (Int32.TryParse(fields[1], out scpId) &&
        //            Int32.TryParse(fields[2], out cardnumber) &&
        //            Int32.TryParse(fields[3], out accesslevel) &&
        //            Int32.TryParse(fields[4], out numberOfCards))
        //        {
        //            for (int i = 0; i < numberOfCards; i++)
        //            {
        //                _controller.AddCredential2((short)scpId, cardnumber + i, (short)accesslevel, strLargeEncodedId);
        //            }
        //        }
        //        else
        //        {
        //            DisplayWrongParameterMessage();
        //        }
        //    }
        //    else
        //    {
        //        DisplayCommandInfo("addcard2<scpId> <card number> <accesslevel> <numberOfCards> <strLargeEncodedId>");
        //    }
        //}


        // Read Card
        private void ExecuteReadCard(string[] fields)
        {
            if (fields.Length >= 4)
            {
                int scpId = 1;
                int cardnumber = 0;
                int numberOfCards = 1;
                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out cardnumber) &&
                    Int32.TryParse(fields[3], out numberOfCards))
                {
                    for (int i = 0; i < numberOfCards; i++)
                    {
                        if (!_controller.ReadCard((short)scpId, cardnumber + i))
                        {
                            FailMessage("Fail");
                        }
                    }

                }
                else
                {
                    DisplayWrongParameterMessage(); 
                }
            }
            else
            {
                
                DisplayCommandInfo("readcard <scpId> <card number> <numberOfCards>");
            }
        }

        // Create SCP
        private void ExecuteCreateScp(string[] fields)
        {
            if (fields.Length >= 3)
            {
                int scpId = 1;
                string ipaddress = fields[2];
                if (Int32.TryParse(fields[1], out scpId))
                {
                    _controller.SCPID = (short)scpId;
                    _controller.Ipaddress = ipaddress;
                    ExecuteCommand(_controller.CreateSCP);                    
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("createscp <scpId> <ipaddress>");
            }
        }

        //Create Channel
        private void ExecuteCreateChannel(string[] fields)
        {
            if (fields.Length >= 3)
            {
                int ctype = 4;
                int channelId = 257;

                if (Int32.TryParse(fields[1], out channelId) &&
                    Int32.TryParse(fields[2], out ctype))
                {
                    _controller.ChannelID = (short)channelId;
                    _controller.CType = (short)ctype;
                    ExecuteCommand(_controller.CreateChannel);
                }
                else
                {
                    FailMessage("Wrong parameter");
                }
            }
            else
            {
                DisplayCommandInfo("createchannel <channelId> <cType>");
            }
        }


        // Add Reader
        private void ExecuteAddReader(string[] fields)
        {
            if (fields.Length >= 4)
            {
                int scpId = 1;
                int sio = 0;
                int readerNumber = 0;

                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out sio) &&
                    Int32.TryParse(fields[3], out readerNumber))
                {
                    _controller.AddReader((short)scpId, (short)sio, (short)readerNumber);
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("addReader <scpId> <sio> <reader number>");
            }
        }

        private void StartGetMessageThread()
        {
            // Start up a separate thread to process all messages FROM the driver
            // For this sample, we will process all messages TO the driver from this main thread
            _threadRead = new Thread(_scpdRead.GetScpdMessagesUntilShutdown);
            _threadRead.Start();
        }


        // Start
        private void ExecStart(string[] fields)
        {
            int channel = 257;
            int scpid = 1234;
            switch (fields[1])
            {
                case "ipserver":
                    {
                        if (fields.Length >= 5)
                        {
                            if (Int32.TryParse(fields[3], out channel) &&
                                Int32.TryParse(fields[4], out scpid))
                            {
                                string strIpAddress = fields[2];
                                string strSCPId = fields[4];
                                StartIpServerConnection((short)channel, strIpAddress, scpid);
                                DisplayMessage($"Starting  connection in IP Server Mode, IP:{strIpAddress}, SCPID: {strSCPId} ");                                
                            }
                            else
                            {
                                DisplayWrongParameterMessage();
                            }
                        }
                        else
                        {
                            DisplayCommandInfo("start ipserver <IP Address> <channel> <scpid>");
                        }
                        break;
                    }
                case "ipclient":
                    {
                        _scpdWrite.StartIPClientConnection();
                        _scpdRead.IPClientEnable = true;
                        DisplayMessage($"Start connection in IP Client Mode ");                        
                        break;
                    }
                case "ipclienttls":
                    {
                        _scpdWrite.StartIPClientConnectionTLSRequired();
                        _scpdRead.IPClientEnable = true;
                        DisplayMessage($"Start connection in IP Client Mode, TLS Required");
                        break;
                    }
                default:
                    {
                        DisplayMessage("What?");
                        break;
                    }
            }
        }


        //Start Default IP Server connection
        private void StartIpServerConnection(short channel, string strIpAddress, int scpid)
        {
            _controller.ChannelID = channel;
            _controller.Ipaddress = strIpAddress;
            _controller.SCPID = (short)scpid;

            ExecuteCommand(_controller.CreateChannel);
            ExecuteCommand(_controller.CreateSCP);

            //Daylight saving time
            //_controller.DaylightSavingTimeStart = new DateTime(2022, 4, 3, 2, 0, 0);
            //_controller.DaylightSavingTimeEnd = new DateTime(2022, 10, 30, 1, 0, 0);
            //ExecuteCommand(_controller.AddDaylightSavingTime);

            //SCP Specification with Default values
            ExecuteCommand(_controller.AddSCPDefaultSpecification);

            //Card Record Specification
            ExecuteCommand(_controller.AddDefaultCardholderSpecification);


            //Attach SCP to Channel
            ExecuteCommand(_controller.AttachScp);

        }


        // Execute Init X1100

        private void ExecuteInitX1100(string[] fields)
        {
            if (fields.Length >= 2)
            {
                int scpId = 1;

                if (Int32.TryParse(fields[1], out scpId))
                {
                    InitX1100((short)scpId);
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("initx1100 <scpid>");
            }
        }

        // Init X1100 hardware
        private void InitX1100(short scpid)
        {
            _controller.SCPID = scpid;
            short sioNumber = 32;
            short sioAddress = 0;
            short sioModel = 196;
            short msp1 = 0;

            ExecuteCommand(_controller.AddSCPDefaultSpecification);
            ExecuteCommand(_controller.AddDefaultCardholderSpecification);

            // Set Daylight Saving time
            //_controller.AddDaylightSavingTime(1234, 2022, 4, 3, 02, 00, 00, 2022, 10, 30, 01, 00, 00);

            // Set Time
            ExecuteCommand(_controller.SetTime);

            // Add internal SIO channel

            _controller.MSP1 = msp1;
            _controller.Port = 3;
            ExecuteCommand(_controller.AddSioChannel);

            // Add internal SIO 
            AddX100(scpid, sioNumber, msp1, sioAddress, sioModel);

        }


        // Add Sio Channel
        private void ExecuteAddSioChannel(string[] fields)
        {
            if (fields.Length >= 4)
            {

                int scpid = 257;
                int port = 3;
                int msp1 = 1;

                if (Int32.TryParse(fields[1], out scpid) &&
                    Int32.TryParse(fields[2], out msp1) &&
                    Int32.TryParse(fields[3], out port))
                {
                    _controller.AddSioChannel((short)scpid, (short)msp1, (short)port);
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("addsiochannel <scpid> <msp1> <port>");
            }
        }


        // Execute AddSio
        private void ExecuteAddSio(string[] fields, string model)
        {
            int scpId = 1234;
            int sioNumber = 1;
            int msp1 = 1;
            int address = 0;

            if (fields.Length >= 5)
            {
                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out sioNumber) &&
                    Int32.TryParse(fields[3], out msp1) &&
                    Int32.TryParse(fields[4], out address))
                {
                    switch (model) {
                        case "x100": AddX100((short)scpId, (short)sioNumber, (short)msp1, (short)address); break;
                        case "x200": AddX200((short)scpId, (short)sioNumber, (short)msp1, (short)address); break;
                        case "x300": AddX300((short)scpId, (short)sioNumber, (short)msp1, (short)address); break;
                        case "v300": AddV300((short)scpId, (short)sioNumber, (short)msp1, (short)address); break;
                        default: break;
                    }
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo($"add  {model}  <scpId> <sioNumber> <msp1> <address>");
            }
        }
        
       
        // Add X100
        private void AddX100(short scpid, short sioNumber, short msp1, short address, short model = 193)
        {
            // Add internal SIO

           
            

            _controller.SioConfig(scpid, sioNumber, model, 7, 4, 4, msp1, address, 1);
            ExecuteCommand(_controller.AddSioPanel);

            // Add inputs
            List<Input> inputs = new List<Input>();
            inputs.Add(new Input(scpid, sioNumber, 0, 0)); // Normally Open, Door Sensor 1
            inputs.Add(new Input(scpid, sioNumber, 1, 1)); //Normally Closed, Rex 1
            inputs.Add(new Input(scpid, sioNumber, 2, 0)); // Normally Open, Door Sensor 2
            inputs.Add(new Input(scpid, sioNumber, 3, 1)); // Normally Open, Rex2
            inputs.Add(new Input(scpid, sioNumber, 4, 1)); // Normally Open, Tamper
            inputs.Add(new Input(scpid, sioNumber, 5, 1)); // Normally Open, AC Fail
            inputs.Add(new Input(scpid, sioNumber, 6, 1)); // Normally Open, Batt Fail

            foreach (Input i in inputs)
            {
                _controller.InputConfig(i);
                ExecuteCommand(_controller.AddInput);
            }

            // Add outputs
            List<Output> outputs = new List<Output>();
            outputs.Add(new Output(scpid, sioNumber, 0));
            outputs.Add(new Output(scpid, sioNumber, 1));
            outputs.Add(new Output(scpid, sioNumber, 2));
            outputs.Add(new Output(scpid, sioNumber, 3));

            foreach (Output outp in outputs)
            {
                _controller.OutputConfig(outp);
                ExecuteCommand(_controller.AddOutput);
            }

            // Add Wiegand readers to Reader Port 1 and 2
            List<Reader> readers = new List<Reader>();
            readers.Add(new Reader(scpid, sioNumber, 0));
            readers.Add(new Reader(scpid, sioNumber, 1));

            foreach (Reader reader in readers)
            {
                _controller.ReaderConfig(reader);
                ExecuteCommand(_controller.AddReader);
            }
        }


        // Add X200
        private void AddX200(short scpid, short sioNumber, short msp1, short address)
        {
            
            _controller.SioConfig(scpid, sioNumber, 194, 19, 2, 0, msp1, address, 1);
            ExecuteCommand(_controller.AddSioPanel);
            AddSioInputsAndOutputs(scpid, sioNumber, 19, 2);
        }

        // Add SIO Inputs and Outputs
        private void AddSioInputsAndOutputs(short scpid, short sioNumber, short numberOfInputs, short numberOfOutputs)
        {
            List<Input> inputs = new List<Input>();
            for (short i = 0; i < numberOfInputs; i++)
            {
                inputs.Add(new Input(scpid, sioNumber, i, 1));
            }
            foreach (Input input in inputs)
            {
                _controller.InputConfig(input);
                ExecuteCommand(_controller.AddInput);
            }
            List<Output> outputs = new List<Output>();
            for (short i = 0; i < numberOfOutputs; i++)
            {
                outputs.Add(new Output(scpid, sioNumber, i));
            }

            foreach (Output output in outputs)
            {
                _controller.OutputConfig(output);
                ExecuteCommand(_controller.AddOutput);
            }
        }

        // Add X300
        private void AddX300(short scpid, short sioNumber, short msp1, short address)
        {            
            _controller.SioConfig(scpid, sioNumber, 195, 5, 12, 0, msp1, address, 1);
            ExecuteCommand(_controller.AddSioPanel);
            AddSioInputsAndOutputs(scpid, sioNumber, 5, 12);
        }

        //AddV300
        private void AddV300(short scpid, short sioNumber, short msp1, short address)
        {
            _controller.SioConfig(scpid, sioNumber, 192, 5, 12, 0, msp1, address, 0);
           
            if (_controller.AddSioPanel())
            {
                AddSioInputsAndOutputs(scpid, sioNumber, 5, 12);

                // Enable SIO
                _controller.SioConfig(scpid, sioNumber, 192, 5, 12, 0, msp1, address, 1);
                _controller.AddSioPanel();
            }
            else
            {
                FailMessage("fail to add V300");
            }
        }

        //Add Monitor Point
        private void ExecuteAddMonitorPoint(string[] fields)
        {
            if (fields.Length >= 5)
            {
                int scpId = 1;
                int mpNumber = 1;
                int sio = 0;
                int input = 0;

                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out mpNumber) &&
                    Int32.TryParse(fields[3], out sio) &&
                    Int32.TryParse(fields[4], out input))
                {

                    _controller.AddMonitorPoint((short)scpId, (short)mpNumber, (short)sio, (short)input);

                }
                else
                {
                    FailMessage("Wrong Parameter");

                }


            }
            else
            {
                igui.LogMessageWithColor("addmonitorpoint <scpId> <mpNumber> <sio> <input>", System.Drawing.Color.Gray);
            }
        }

        // Add Control Point 
        private void ExecuteAddControlPoint(string[] fields)
        {
            if (fields.Length >= 5)
            {
                int scpId = 1;
                int cpNumber = 1;
                int sio = 0;
                int output = 0;

                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out sio) &&
                    Int32.TryParse(fields[3], out cpNumber) &&
                    Int32.TryParse(fields[4], out output))
                {

                    _controller.AddControlPoint((short)scpId, (short)cpNumber, (short)sio, (short)output);

                }
                else
                {
                    FailMessage("Wrong Parameter");
                }


            }
            else
            {
                igui.LogMessageWithColor("addcontrolpoint <scpId> <mpNumber> <sio> <input>", System.Drawing.Color.Gray);
            }
        }

        // Add ACR
        private void ExecuteAddAcr(string[] fields)
        {
            if (fields.Length >= 9)
            {
                int scpId = 1;
                int acrNumber = 0;
                int doorStrikeOutput = 1;
                int doorSensorInput = 0;
                int rexInput = 1;
                int mode = 5;
                int sio = 0;
                int readerNumber = 0;

                if (Int32.TryParse(fields[1], out scpId) &&
                    Int32.TryParse(fields[2], out acrNumber) &&
                    Int32.TryParse(fields[3], out sio) &&
                    Int32.TryParse(fields[4], out readerNumber) &&
                    Int32.TryParse(fields[5], out doorStrikeOutput) &&
                    Int32.TryParse(fields[6], out doorSensorInput) &&
                    Int32.TryParse(fields[7], out rexInput) &&
                    Int32.TryParse(fields[8], out mode))
                {
                    _controller.ACRConfig((short)scpId, (short)acrNumber, (short)sio, (short)readerNumber, (short)doorStrikeOutput, (short)doorSensorInput, (short)rexInput, (short)mode);
                    ExecuteCommand(_controller.AddACR);

                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("addacr <scpId> <acrNumber> <sio> <reader number>  <doorStrike> <doorSensor> <rex> <mode>");
            }
        }

        //Check Online
        private void ExecCheckOnline(string[] fields)
        {
            int startSCPId = 1;
            int count = 1;
            if (fields.Length >= 3)
            {
                if (Int32.TryParse(fields[1], out startSCPId) &&
                    Int32.TryParse(fields[2], out count))
                {
                    for (int i = startSCPId; i < startSCPId + count; i++)
                    {
                        DisplayFunctionResponse(_scpdWrite.CheckOnline(i.ToString()));
                    }
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("checkonline <scpid> <count>");
            }
        }

        //Check Attached
        private void ExecuteCheckAttached(string[] fields)
        {
            int startSCPId = 1;
            if (fields.Length >= 2)
            {
                if (Int32.TryParse(fields[1], out startSCPId))
                {
                    DisplayFunctionResponse($"CheckAttached...{_scpdWrite.CheckAttached((short)startSCPId)}");
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("checkAttached <scpid>");
            }
        }

        //Get SCP Local Time
        private void ExecuteSCPLocalTime(string[] fields)
        {
            int startSCPId = 1;
            int etime = 1;
            if (fields.Length >= 2)
            {
                if (Int32.TryParse(fields[1], out startSCPId) && Int32.TryParse(fields[2], out etime))
                {
                    DisplayFunctionResponse(_scpdWrite.GetScpLocalTime((short)startSCPId, etime));
                }
                else
                {
                    DisplayWrongParameterMessage();
                }
            }
            else
            {
                DisplayCommandInfo("getlocaltime <scpid> <etime>");
            }
        }

        // Execute Dll version 
        private void ExecuteGetDLLVersion()
        {
            DisplayFunctionResponse($"Aero Driver version: {GetDllVersion()}");
        }


        //Network Settings
        private void ExecuteNetworkSettings(string[] fields)
        {
            int startSCPId = 1234;
            if (Int32.TryParse(fields[1], out startSCPId))
            {
                _controller.ConfigNetworkStatic((short)startSCPId, //scpid
                fields[2], //ipaddress
                fields[3], // subnetmask
                fields[4], // Default Getway Address
                fields[5], // hostname
                fields[6], // dns address
                fields[7]); //dns suffix
            }

            igui.LogMessage(Utilities.IpToInt(fields[1]).ToString());
        }


        // Get DLL version
        private string GetDllVersion()
        {
            int version = _scpdWrite.GetDllVersion();
            string strVersion = "";
            strVersion = ((version & 0xFF000000) >> 24).ToString() +
                "." + ((version & 0x00FF0000) >> 16).ToString() +
                "." + ((version & 0x0000FF00) >> 8).ToString() +
                "." + ((version & 0x000000FF)).ToString();
            return strVersion;
        }

        // Exit 

        private void ExecuteExit()
        {
            igui.LogMessage("Bye");
            Exit();
        }
        private void Exit()
        {

            _scpdRead.SetShutdownFlag();
            _scpdWrite.Shutdown();
            Thread.Sleep(150);
            _threadRead.Abort();
            _threadRead.Join();
            igui.CloseWindow();


        }

        // Display Messages

        private void DisplayFunctionResponse(string response)
        {
            igui.LogMessageWithColor(response, Color.YellowGreen);
        }
        private void FailMessage(string message)
        {
            igui.LogMessageWithColor(message, Color.Red);
        }

        private void DisplayWrongParameterMessage()
        {
            igui.LogMessageWithColor("Wrong parameter", Color.Red);
        }

        private void DisplayCommandInfo(string message)
        {
            igui.LogMessageWithColor(message, Color.Gray);
        }

        private void DisplayWhat()
        {
            igui.LogMessage("What?");
        }

        private void DisplayInput(string strInput, bool enable)
        {
            if (enable) igui.LogMessage($"[{DateTime.Now}] ==> {strInput}");

        }
        private void DisplayComment(string strComment, bool enable)
        {
            if (enable) igui.LogMessageWithColor(strComment, Color.DarkSeaGreen);
        }

        private void DisplayMessage(string message) 
        {
            igui.LogMessage(message);
        }
    }
}
