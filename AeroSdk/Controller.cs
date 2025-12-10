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
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace AeroChat
{
    public class Controller
    {
        ScpdWrite _scpdWrite;
        IGui igui;


        private short _scpid = 1234;
        private short _channelId = 257;
        private short _cType = 4;
        private string _ipaddress = "192.168.10.251";
        private DateTime _daylightSavingTimeStart = new DateTime(2022, 4, 3, 2, 0, 0);
        private DateTime _daylightSavingTimeEnd = new DateTime(2022, 10, 30, 01, 00, 00);
        private short _msp1 = 0;
        private short _port = 0;

        
        
        private CC_SIO _ccSIO = new CC_SIO();
        private CC_IP _input = new CC_IP();
        private Output _output = new Output();
        private Reader _reader = new Reader();
        private CC_ACR _ccacr = new CC_ACR();




        public Controller(ScpdWrite scpdWrite, IGui igui)
        {
            _scpdWrite = scpdWrite;
            this.igui = igui;
        }

        // Properties
        public short SCPID{ get => _scpid; set => _scpid = value; }

        public short ChannelID
        {
            get => _channelId; set => _channelId = value;
        }

        public short CType
        {
            get => _cType;
            set => _cType = value;
        }

        public void OutputConfig(Output output){ this._output = output; }
        public void ReaderConfig(Reader reader) { this._reader = reader; }
        
        public string Ipaddress { get=> _ipaddress; set => _ipaddress = value; }
        public DateTime DaylightSavingTimeStart { get => _daylightSavingTimeStart; set => _daylightSavingTimeStart = value; }
        public DateTime DaylightSavingTimeEnd { get => _daylightSavingTimeEnd; set => _daylightSavingTimeEnd = value; }
        public short MSP1 {  get=> _msp1; set => _msp1 = value; }
        public short Port { get=>_port; set => _port = value; }
        

        //Command 900 - Read Config Web
        //////
        // Method: Send_CC_WEB_CONFIG_READ
        // 
        // Sample 900 command that will get web config information from the SCP
        // There are various 900 read commands that will read the different webpages
        //
        // Sample command 900. 
        //   Find thie command by searching the API manual for "900" or by looking up "900" in the HID Aero Product Line Overview \
        //   "API Quick Reference". You will find the associated class "CC_WEB_CONFIG_READ" in the API manual.
        //   You will find the following parameters in the API manual.
        //
        //  Command 900: Reads Configuration
        //    Field         Name            Comments
        //    1             900             Read Configuration
        //    2             scp_number      SCP (intelligent controller) number - unique reference per driver
        //    3             read_type       Read type   
        //                                  1 = Home notes
        //                                  2 = Network settings
        //                                  3 = Host communication primary settings
        //                                  ...
        //////
        public bool Send_CC_WEB_CONFIG_READ(short scpNumber, Int16 iReadType)
        {
            bool success = false;

            CC_WEB_CONFIG_READ webConfig = new CC_WEB_CONFIG_READ
            {
                scp_number = scpNumber,
                read_type = iReadType
            };

            _scpdWrite.WriteCommand(900, webConfig);

            return success;
        }

        


        // Command 301 - Reset
        //////
        // Method: Send_CC_RESET
        // 
        // Reset the SCP database. This will remove all hardware and database settings, for example, anything set by 1107 and 1105 commands, as well
        // as subsequent commands to setup hardware, card IDs, PINs, etc.
        //
        //////
        public bool Send_CC_RESET(short scpNumber)
        {
            bool success = false;
          
            CC_RESET reset = new CC_RESET
            {
                scp_number = scpNumber
            };

            success = _scpdWrite.WriteCommand((short)enCfgCmnd.enCcReset, reset);

            return success;
        }

        public bool Send_CC_RESET()
        {
            return Send_CC_RESET(_scpid);
        }
        

        // Command 206 - Send Firmware
        //////
        // Method: Send_CC_FIRMWARE
        // 
        // Reset the SCP database. This will remove all hardware and database settings, for example, anything set by 1107 and 1105 commands, as well
        // as subsequent commands to setup hardware, card IDs, PINs, etc.
        //
        //////
        public bool Send_CC_FIRMWARE(short scpNumber, string sFileName)
        {
            bool success = false;

            CC_FIRMWARE firmware = new CC_FIRMWARE();
            firmware.scp_number = scpNumber;

            // Set Field #3, path and file name for the binary firmware file
            // The .NET wrapper's marshalling which requires the underlying C data structure be maintained
            // This is why we cannot use methods like sFileName.ToCharArray() in the class constructor
            sFileName.CopyTo(0, firmware.file_name, 0, sFileName.Length);

            success = _scpdWrite.WriteCommand((short)enCfgCmnd.enCcFirmwareDown, firmware);

            return success;
        }

        
        //Command 11 - System Level Specification
        public bool SystemLevelSpec()
        {
            
            CC_SYS csys = new CC_SYS()
            {
                nPorts = 1024,
                nScps = 1024,
                nTimezones = 0,
                nHolidays = 0,
                bDirectMode = 1,
                
            };

            return _scpdWrite.WriteCommand((short)enCfgCmnd.enCcSystem, csys);
        }
       

        
        // Command 12 - Create Channel
        public bool CreateChannel()
        {
            return CreateChannel(_channelId, _cType);
        }
        public bool CreateChannel(short channelId, short type)
        {
            
            CC_CHANNEL cfg = new CC_CHANNEL()
            {
                nChannelId = channelId,
                cType = type,
                cPort = 3001,
                baud_rate = 0,
                timer1 = 3000,
                timer2 = 15000,
                cModemId = null,
                cRTSMode = 0

            };

            return _scpdWrite.WriteCommand((short)enCfgCmnd.enCcCreateChannel, cfg);
        }

      
        // Set IP Client - Configurations for the IP client mode
        public bool SetIPClient(short e_max, short poll_delay, short offline_time, short provisioningTime)
        {

            CC_IP_CLIENT_DEFAULTS ccipclientdef = new CC_IP_CLIENT_DEFAULTS()
            {
              e_max = e_max,
              poll_delay = poll_delay,
              offline_time = offline_time,  // Max 32767
              provisioning_time = provisioningTime
            };
            short command = (short)enCfgCmnd.enCcIpClientDefaults;


            return _scpdWrite.WriteCommand(command, ccipclientdef);
        }
       
        //Command 1013 - Create SCP 
        public bool CreateSCP()
        {
            return CreateSCP(_scpid, _ipaddress);
        }
        public bool CreateSCP(short scpid, string ipaddress)
        {
            char[] charArray = new char[128];
            for (int i = 0; i < 128; i++)
            {
                charArray[i] = '\0';
            }

            for (int i = 0; i < ipaddress.Length; i++)
                charArray[i] = ipaddress[i];


            CC_NEWSCP_LN cfg = new CC_NEWSCP_LN()
            {
                nSCPId = scpid,
                nCommAccess = 4,
                e_max = 3,
                poll_delay = 5000,
                cCommString = charArray,
                offline_time = 15000
            };

            return _scpdWrite.WriteCommand((short)enCfgCmnd.enCcCreateScpLn, cfg);
        }


        // Command 207 - AttachSCP
        public bool AttachScp()
        {
            return AttachScp(_scpid, _channelId);
        }
        public bool AttachScp(short scpid, short channelid)
        {
            CC_ATTACHSCP cfg = new CC_ATTACHSCP()
            {
                nSCPId=scpid,
                nChannelId=channelid,
                nToAltPort=0
            };

            return _scpdWrite.WriteCommand((short)enCfgCmnd.enCcAttachScp, cfg);

        }
        

        // Command 8304 - Add Credential 
        //public bool AddCredential2(short scpid, long cardNumber, short accesslevel, string strLongCardNumber)
        //{
        //    bool r = true;
        //    var pin = new char[16];
        //    var alvl = new short[32];
        //    alvl[0] = accesslevel;
        //    var userlevel = new short[8];
        //    var alvlprec = new short[64];
        //    //byte[] largeEncodedId = new byte[10];
        //    //Utilities.ConvertHexStringToByteArray("3410001987654111234567890113411", largeEncodedId, 10);
        //    byte[] largeEncodedId = new byte[] { 0x01, 0x23, 0x34, 0x45, 0x56, 0x78, 0x99, 0x77, 0x66, 0x56 };
        //    byte[,] freeformData = new byte[8,128];
        //    Buffer.BlockCopy(largeEncodedId, 0, freeformData, 0, 10);
        //    for (int j = 0; j < 10; j++)
        //    {
        //        freeformData[0,j] = largeEncodedId[j];
        //    }

        //    var card = new CC_ADBC_I64DTIC32
        //    {
        //        lastModified = 0,
        //        scp_number = scpid,
        //        card_number = cardNumber,
        //        issue_code = 0,
        //        pin = pin,
        //        flags = 1,
        //        alvl = alvl,
        //        apb_loc = 0,
        //        use_count = 0,
        //        act_time = (int)((DateTimeOffset)DateTime.Parse("02/01/2022 00:00")).ToUnixTimeSeconds(),
        //        dact_time = (int)((DateTimeOffset)DateTime.Parse("02/01/2029 00:00")).ToUnixTimeSeconds(),
        //        vac_date = 0,
        //        vac_days = 0,
        //        tmp_date = 0,
        //        tmp_days = 0,
        //        //user_level = userlevel,
        //        //alvl_prec = alvlprec,
        //        asset_group = 0,
        //        freeform = freeformData
                
                

        //    };

        //    igui.LogMessage(card.freeform.Rank.ToString());
        //    igui.LogMessage(card.freeform.GetLength(0).ToString());
        //    igui.LogMessage(card.freeform.GetLength(1).ToString());
        //    short command = (short)enCfgCmnd.CC_ADBC_I64DTIC32;

        //    if (!_scpdWrite.WriteCommand(command, card))
        //    {
        //        igui.LogMessageWithColor(command.ToString() + " fail!", System.Drawing.Color.Red);
        //        r = false;
        //    }

        //    return r;
        //}
       

        // Command 5304 - AddCredential
        public bool AddCredential(short scpid, long cardNumber, short accesslevel)
        {
            bool r = true;
            var pin = new char[16];
            var alvl = new short[32];
            alvl[0] = accesslevel;
            var userlevel = new short[8];
            var alvlprec = new short[64];
            var card = new CC_ADBC_I64DTIC32
            {
                lastModified = 0,
                scp_number = scpid,
                card_number = cardNumber,
                issue_code = 0,
                pin = pin,
                flags = 1,
                alvl = alvl,
                //apb_loc = 0,
                use_count = 0,
                act_time = (int)((DateTimeOffset)DateTime.Parse("02/01/2022 00:00")).ToUnixTimeSeconds(),
                dact_time = (int)((DateTimeOffset)DateTime.Parse("02/01/2029 00:00")).ToUnixTimeSeconds(),
                vac_date = 0,
                vac_days = 0,
                tmp_date = 0,
                tmp_days = 0,
                //user_level = userlevel,
                //alvl_prec = alvlprec,
                asset_group = 0


            };
            short command = (short)enCfgCmnd.enCcAdbCardI64DTic32;

            if (!_scpdWrite.WriteCommand(command, card))
            {
                igui.LogMessageWithColor(command.ToString() +" fail!", System.Drawing.Color.Red);
                r = false;
            }

            return r;
        }
       

        // Command 1102 - Add Format 26 bits
        public bool Add26Format(short formatNumber, short facilityCode)
            
        {
            bool r = true;
            CardFormatWGND wiegandFormat = new CardFormatWGND()
            {
                bits = 26,
                ch_ln = 16,
                ch_loc = 9,
                fc_ln = 8,
                fc_loc = 1,
                po_ln = 13,
                po_loc= 13,
                pe_ln= 13,   
                pe_loc= 0
            };

            SCP_CARD_FORMAT format = new SCP_CARD_FORMAT()
            {
                sensor = wiegandFormat
            };

            CC_SCP_CFMT formatConfig = new CC_SCP_CFMT()
            {
                nScpID = 1234,
                number = formatNumber, // format number
                facility = facilityCode,
                offset = 0,
                function_id = (short)CFMT.CFMT_F_WGND,
                arg = format
            };
            short command = (short)enCfgCmnd.enCcScpCfmt;

            return _scpdWrite.WriteCommand(command, formatConfig);
        }

        // Command 1102 - Add Clock & Data format
        public bool AddClockandDataFormat(short scpID, short formatNumber)

        {
            bool r = true;
            CardFormatMT2 clockanddataformat = new CardFormatMT2()
            {
               flags= 0,
               min_digits= 4,
               max_digits= 8,
               fc_ln= 0,
               fc_loc= 0,
               ch_ln= 8,
               ch_loc= 0,
               ic_ln= 0,
               ic_loc= 0,   
            };

            SCP_CARD_FORMAT format = new SCP_CARD_FORMAT()
            {
                mt2_acs= clockanddataformat
                
            };


            CC_SCP_CFMT formatConfig = new CC_SCP_CFMT()
            {
                nScpID = scpID,
                number = formatNumber, // format number
                facility = -1,
                offset = 0,
                function_id = (short)CFMT.CFMT_F_MT2,
                arg = format
            };
            short command = (short)enCfgCmnd.enCcScpCfmt;


            return _scpdWrite.WriteCommand(command, formatConfig);
        }
       
     
        //Command 1709 - Read a Card
        public bool ReadCard(short scpid, long cardNumber)
        {

            CC_READ aStruct = new CC_READ()
            {
                nScpID = scpid,
                nFirst = cardNumber,
                nCount =1
            };
            short command = (short)enCfgCmnd.enCcRdAdbCard;
            //enCfgCmnd.enCcRdAlvl = 1

            return _scpdWrite.WriteCommand(command, aStruct);
        }
    

       
        // Command 902 - Network Settings
        public void ConfigNetworkStatic(short scpid, string ipaddress, string subnetmask, string defaultgatewayaddres, string hostname, string dnsaddress, string dnssuffix)
        {
            CC_WEB_CONFIG_NETWORK webCfgNet = new CC_WEB_CONFIG_NETWORK()
            {
                scp_number = scpid,
                method = 2,
                cIpAddr = Utilities.IpToInt(ipaddress),
                cSubnetMask = Utilities.IpToInt(subnetmask),
                cDfltGateway = Utilities.IpToInt(defaultgatewayaddres),
                cHostName = hostname.ToCharArray(),
                dnsType = 2,
                cDns = Utilities.IpToInt(dnsaddress),
                cDnsSuffix = dnssuffix.ToCharArray(),
                

            };

         
        }

       
        // Commmand 913 - Apply/Reboot
        public bool ApplyReboot(short scpid)
        {
            CC_WEB_CONFIG_APPLY_REBOOT wecfg = new CC_WEB_CONFIG_APPLY_REBOOT()
            {
                scp_number = scpid,
            };
           return _scpdWrite.WriteCommand((short)enCfgCmnd.enCcWebConfigApplyReboot, wecfg);
        }


        // Command 115 -  Add ACR Elevator
        public bool AddAcrForElevator(short numberOfFloors)
        {
            CC_ACR acrConfig = new CC_ACR()
            {
                access_cfg = 4, //Elevator, no floor select feedback, type 1
                scp_number = 1234,
                rdr_sio = 1,
                rdr_number = 0,
                strk_sio = 2,
                strk_number = 0,
                strike_mode = numberOfFloors,
                strike_t_max = 5


            };
            return _scpdWrite.WriteCommand((short)enCfgCmnd.enCcACR, acrConfig);
        }
    

        // Command 502 - Add Elevator Access Level
        public bool AddElevatorAccessLevel(short elalvlNumber)
        {
            short[] elevAccessLevelTimezones = new short[128];

            for (int i = 0; i < elevAccessLevelTimezones.Length; i++)
            {
                elevAccessLevelTimezones[i] = 0;
            }

            elevAccessLevelTimezones[0] = 1;  //Timezone 1 for the first floor

            CC_ELALVL elalvl = new CC_ELALVL()
            {
                scp_number = 1234,
                lastModified = 0,
                el_number = elalvlNumber,
                tz = elevAccessLevelTimezones
            };
            return _scpdWrite.WriteCommand((short)502, elalvl);
        }
       

        // Command 1116 - Daylight Savign Time        
        public bool AddDaylightSavingTime()
        {

            CC_SCP_DAYLIGHT ccdaylight = new CC_SCP_DAYLIGHT()
            {
                nScpID = _scpid,
                nSYear = (short)_daylightSavingTimeStart.Year,
                nSMonth = (short)_daylightSavingTimeStart.Month, 
                nSDay = (short)_daylightSavingTimeStart.Day,               
                nSHh = (short)_daylightSavingTimeStart.Hour,                
                nSMm = (short)_daylightSavingTimeStart.Minute,                
                nSSs = (short)_daylightSavingTimeStart.Second,                
                nEYear = (short)_daylightSavingTimeEnd.Month,                
                nEMonth = (short)_daylightSavingTimeEnd.Month,              
                nEDay = (short)_daylightSavingTimeEnd.Month,                
                nEHh = (short)_daylightSavingTimeEnd.Month,                
                nEMm = (short)_daylightSavingTimeEnd.Month,                
                nESs = (short)_daylightSavingTimeEnd.Month,                
            };
            return AddDaylightSavingTime(ccdaylight);
        }

        private bool AddDaylightSavingTime(CC_SCP_DAYLIGHT ccdaylight)
        {          
            short command = (short)enCfgCmnd.enCcScpDaylight;
            return _scpdWrite.WriteCommand(command, ccdaylight);

        }




        // Command 1107 - SCP Specification
        public bool AddSCPDefaultSpecification()
        {
            return AddSCPDefaultSpecification(_scpid);
        }
        public bool AddSCPDefaultSpecification(short scpid)
        {
            // 1107 0 1234 0 0 0 0 3 50000 32 615 388 64 255 1000 1000 21600  100 255 100  0 10000  0  1  0  0
            
            CC_SCP_SCP ccscp = new CC_SCP_SCP()
            {
                number = scpid,
                lastModified = 0,
                ser_num_low = 0,
                ser_num_high = 0,
                rev_major =0,
                rev_minor =0,
                nMsp1Port = 3,
                nTransactions = 50000,
                nSio =33,   // Use 33 when the X1100 Internal SIO is 32 and external SIOs go from 0 to 31
                nMp = 615,
                nCp = 388,
                nAcr = 64,
                nAlvl = 255,
                nTrgr = 1000,
                nProc = 1000,
                gmt_offset = 21600,
                nDstID = 100,
                nTz = 255,
                nHol = 100,
                nMpg = 0,
                nTranLimit = 10000,
                nAuthModType =0,
                nOperModes =1,
                oper_type = 0,
                nLanguages = 0,
                nSrvcType = 0
               
            };

            short command = (short)enCfgCmnd.enCcScpScp;

            return _scpdWrite.WriteCommand(command, ccscp);
        }

        
        // Command 1105 - Cardholder Specification
        public bool AddDefaultCardholderSpecification()
        {
            return AddDefaultCardholderSpecification(_scpid);
        }
        public bool AddDefaultCardholderSpecification(short scpid)
        {
            //1105 0 1234 100000 32 68 1 1 2  2  0  0  1  1  1  0  0  5  0  0  0  0  0  0  0  0  0  0  0  0   0  0  0  0  0  0  0 15 15 10  1  0
            flds_freeform[] freef = new  flds_freeform[8];
            freef[0].nFieldType = 0;
            freef[0].nFieldSize = 0;
            freef[1].nFieldType = 0;
            freef[1].nFieldSize = 0;
            freef[2].nFieldType = 0;
            freef[2].nFieldSize = 0;
            freef[3].nFieldType = 0;
            freef[3].nFieldSize = 0;
            freef[4].nFieldType = 0;
            freef[4].nFieldSize = 0;
            freef[5].nFieldType = 0;
            freef[5].nFieldSize = 0;
            freef[6].nFieldType = 0;
            freef[6].nFieldSize = 0;
            freef[7].nFieldType = 0;
            freef[7].nFieldSize = 0;

            CC_SCP_ADBS ccadbs = new CC_SCP_ADBS()
            {
                nScpID = scpid,
                lastModified = 0,
                nCards = 100000,
                nAlvl = 32,
                nPinDigits = 68,
                bIssueCode = 1,
                bApbLocation = 1,
                bActDate = 2,
                bDeactDate = 2,
                bVacationDate = 1,
                bUpgradeDate = 1,
                bUserLevel = 1,
                bUseLimit = 1,
                bSupportTimedApb = 1,
                nTz = 64,
                bAssetGroup = 0,
                nHostResponseTimeout = 5,
                nMxmTypeIndex = 0,
                nAlvlUse4Arq = 0,
                fldsFreeform = freef,
                 nEscortTimeout= 15,
                 nMultiCardTimeout= 15,
                 nAssetTimeout= 10,
                 bAccExceptionList= 1,
                 adbFlags= 0,

            };
            short command = (short)enCfgCmnd.enCcScpAdbSpec;
            return _scpdWrite.WriteCommand(command, ccadbs);
        }
      
        // Command 302 - TimeSet
        public bool SetTime()
        {
            
            CC_TIME cctime = new CC_TIME()
            {
               scp_number = _scpid,
            };

            short command = (short)enCfgCmnd.enCcTime;
          
            return _scpdWrite.WriteCommand(command, cctime);
        }

        // Command 108 - Add SIO Channel
        public bool AddSioChannel()
        {
            return AddSioChannel(_scpid, _msp1, _port);
        }
        public bool AddSioChannel(short scpid, short msp1, short port)
        {

            CC_MSP1 ccmsp1 = new CC_MSP1()
            {
                scp_number = scpid,
                msp1_number = msp1,
                port_number = port, // Physical RS-485 port on the X1100
                baud_rate = -1,
                nProtocol = 0,
                nDialect = 0,
                reply_time = 90
            };
            short command = (short)enCfgCmnd.enCcMsp1;


            return _scpdWrite.WriteCommand(command, ccmsp1);
        }
      
        // Command 109 - Add SIO Panel Configuration   
        public bool AddSioPanel()
        {
            short command = (short)enCfgCmnd.enCcSio;

            return _scpdWrite.WriteCommand(command, _ccSIO);
        }
        public void SioConfig(short scpid, short sioNumber, short model, short nInputs, short nOutputs, short nReaders, short msp1_number, short address, short enable, 
            short sioNextIn = -1, short sioNextOut = -1, short sioNextRdr = -1)
        {           
            _ccSIO = new CC_SIO()

            {
                scp_number = scpid,
                sio_number = sioNumber,
                model = model,
                nInputs = nInputs,
                nOutputs = nOutputs,
                nReaders = nReaders,
                port = msp1_number,
                address = address,
                enable = enable,
                revision = 0,
                ser_num_low = 0,
                ser_num_high = -1,
                channel_out = 0,
                channel_in = 0,
                e_max = 3,
                flags = 0,
                nSioNextIn = sioNextIn,
                nSioNextOut = sioNextOut,   
                nSioNextRdr = sioNextRdr,
                nSioConnectTest = 0,
                nSioOemCode = 0,
                nSioOemMask = 0

            };
           
        }
       
        // Command 110 - Add Input
        public bool AddInput()
        {
            
            short command = (short)enCfgCmnd.enCcInput;
            return _scpdWrite.WriteCommand(command, _input);
        }
        public void InputConfig(short scpid, short sioNumber, short inputNumber, short inputConversion)
        {
            _input = new CC_IP()
          
            {
                scp_number = scpid,
                sio_number = sioNumber,
                input = inputNumber,
                icvt_num = inputConversion,
                debounce = 4,
                hold_time = 5
               
            };
            
        }

        public void InputConfig(Input input)
        {
            this._input.scp_number = input.ScpId;
            this._input.sio_number = input.SioNumber;
            this._input.input = input.InputNumber;
            this._input.hold_time = 5;
            this._input.debounce = 4;
            this._input.icvt_num = input.InputConversionTable;

        }
      


        // Command 111 - Add Output
        
        public bool AddOutput()
        {
            return AddOutput(_output.SCPID, _output.SioNumber, _output.OutputNumber);
        }
        public bool AddOutput(short scpid, short sioNumber, short output)
        {
            
            CC_OP ccop = new CC_OP()

            {
                scp_number = scpid,
                sio_number = sioNumber,
             
                output = output

            };
            short command = (short)enCfgCmnd.enCcOutput;

            return _scpdWrite.WriteCommand(command, ccop);
        }

        //

        // Command 112 - AddReader
        public bool AddReader()
        {
            return AddReader(_reader.ScpId,_reader.SioNumber, _reader.ReaderNumber);
        }
        public bool AddReader(short scpid, short sio, short readerNumber)
        {
            
            CC_RDR ccrdr = new CC_RDR()
            {
                scp_number = scpid,
                sio_number = sio,
                reader = readerNumber,
                dt_fmt = 1,
                keypad_mode = 0,
                led_drive_mode = 1,
                osdp_flags = 0
            };
            short command = (short)enCfgCmnd.enCcReader;
            return _scpdWrite.WriteCommand(command, ccrdr);
        }


        //

        // Command 113 - Add Monitor Point
        public bool AddMonitorPoint(short scpID, short mpNumber, short sioNumber, short input)
        {

            bool r = true;

            CC_MP ccmp = new CC_MP()
            {
                scp_number = scpID,
                mp_number = mpNumber,
                sio_number = sioNumber,
                ip_number = input,
                lf_code = 0,
                mode = 0,
                delay_entry = 0,
                delay_exit = 0
               
            };
            short command = (short)enCfgCmnd.enCcMP;

            if (!_scpdWrite.WriteCommand(command, ccmp))
            {
                igui.LogMessageWithColor(command.ToString() + " fail!", System.Drawing.Color.Red);
                r = false;
            }
            return r;


        }
        


        // Command 114 - Add Control Point
        public bool AddControlPoint(short scpID, short cpNumber, short sioNumber, short output)
        {

            bool r = true;

            CC_CP cccp = new CC_CP()
            {
                scp_number = scpID,
               lastModified = 0,
                cp_number = cpNumber,
                sio_number = sioNumber,
                op_number = output,
                dflt_pulse = 2

            };
            short command = (short)enCfgCmnd.enCcCP;

            if (!_scpdWrite.WriteCommand(command, cccp))
            {
                igui.LogMessageWithColor(command.ToString() + " fail!", System.Drawing.Color.Red);
                r = false;
            }
            return r;


        }
        //

        // Command 115 - Add ACR
        public void ACRConfig(short scpId, short acrNumber, short sioNumber, short readerNumber, short doorStrikeOutput, short doorSensorInput, short rexInput, short acrMode)
        {

            _ccacr = new CC_ACR()
            {
                scp_number = scpId,
                lastModified = 0,
                acr_number = acrNumber,
                access_cfg = 0,  // Single
                pair_acr_number = -1,
                rdr_sio = sioNumber,
                rdr_number = readerNumber,
                strk_sio = sioNumber,
                strk_number = doorStrikeOutput,
                strike_t_min = 1,
                strike_t_max = 5,
                strike_mode = 1,
                door_sio = sioNumber,
                door_number = doorSensorInput,
                rex0_sio = sioNumber,
                rex0_number = rexInput,
                cd_format= 255,  //(Format IDs= 0, 1, 2, 3, 4, 5, 6, 7)
                apb_mode= 0, //ACR_APB_NONE
                apb_in= 0,
                apb_to= 0,
                spare = 0 , //(0x0000)
                actl_flags = 32, //(0x0020) ACR_F_FILTER
                offline_mode= 1, // - disable
                default_mode= acrMode, // Card Only, 6 Pin ony, 8 Card or Pin
                default_led_mode= 1,
                pre_alarm= 0,
                apb_delay= 20,
                strk_t2= 0,
                dc_held2= 0,
                strk_follow_pulse= 0,
                strk_follow_delay= 0,
                nAuthModFlags= 0
            };
            
        }

        public bool AddACR()
        {
            short command = (short)enCfgCmnd.enCcACR;
            return _scpdWrite.WriteCommand(command, _ccacr);
        }
     

        // Command 308 - Change ACR mode
        public bool ChangeAcrMode(short scpID, short acr, short mode)
        {

            bool r = true;
            
            CC_ACRMODE acrmode = new CC_ACRMODE{
                scp_number = scpID,
                acr_number = acr,
                acr_mode = mode,
                nAuthModFlags= 0,
                nExtFeatureType= 0

            };
            CC_SIO_HID_MFG_INFO_SRQ hmfg = new CC_SIO_HID_MFG_INFO_SRQ
            {
                
            };
               
            short command = (short)enCfgCmnd.enCcAcrMode;

            if (!_scpdWrite.WriteCommand(command, acrmode))
            {
                igui.LogMessageWithColor(command.ToString() + " fail!", System.Drawing.Color.Red);
                r = false;
            }
            return r;


        }
      

        // Command 1117 - Add Trigger
        public bool AddTrigger(short SCPID)
        {
            bool r = true;
            // 1117 0 1234 2 2 2 7 612 7 8 0 1 1 0 0 0 0 0 0 0 1
            CC_TRGR_128 structTrigger = new CC_TRGR_128
            {
                lastModified = 0,
                scp_number =SCPID,
                trgr_number = 2,
                command = 2,
                proc_num = 2,
                src_type = 7,
                src_number = 612,
                tran_type = 7,
                code_map = new long[] {8,0},
                timezone = 0,
                trig_var = new short[] {0,0,0,0},
                arg = new short[] {0,0,0,0},
                //trigger_flags = 1

            };

            short command = (short)enCfgCmnd.enCcTrgr128;
         
            return _scpdWrite.WriteCommand(command, structTrigger);
        }
        //


        // Command 1852- RMS
        //public bool RMS_Allocate_Write(short SCPID)
        //{
        //    CC_RMS rms = new CC_RMS()
        //    {
        //        nScpID = 1234,
        //        nRmsSize = 0,
        //        nOffset = 0,
        //        nDataLength = 0,
        //        nData = new byte[64]
        //    };

        //    return true;
        //}



      

        //  Add AH40

        //public bool AddAH40(short scpid, short sioNumber, string ipaddress)
        //{
        //    //# AH40 IP Hub only supports Static IP, SIO 1 is the AH40 Hub. cMacAddr and cHostname are not used.
        //    //0128 1234 01 192.168.2.26 "" 2
        //    bool r = true;

        //    CC_SIO_NETWORK sioNetwork = new CC_SIO_NETWORK()
        //    {
        //        nScpId = scpid,
        //        sio_number = sioNumber,
        //        cIpAddr = Utilities.ConvertIPaddressStringToCharArray(ipaddress),
        //        nMode = 2
        //    };

        //    short command = (short)enCfgCmnd.enCcSioNetwork;

        //    return _scpdWrite.WriteCommand(command, sioNetwork);
        //}
        //

        // Command 404 -  SIO Status
        
        // GetSioStatus
        public bool GetSioStatus(short scpID, short firstSio, short count)
        {
            bool r = true;
            CC_SIOSRQ siosrq = new CC_SIOSRQ
            {
                scp_number = scpID,
                first = firstSio,
                count = count

            };
           
            short command = (short)enCfgCmnd.enCcSioSrq;
         
            return _scpdWrite.WriteCommand(command, siosrq);
        }
        

        // GetAllSiosStatus
        public bool GetAllSiosStatus(short scpID)
        {
            bool r = true;
            GetSioStatus(scpID, 0, 33);
            
            return r;
        }        
    }
}

