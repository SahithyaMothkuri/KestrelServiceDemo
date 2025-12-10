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
using System.Globalization;
using System.Net;

namespace AeroChat
{
    public static class Utilities
    {
        static public bool ConvertHexStringToByteArray(String pHexString, byte[] pByteArray, int maxSize)
        {
            int iLen = pHexString.Length;
            bool rv = false;
            byte byteVal = 0;

            if (iLen > 0)
            {
                if (pHexString.Length % 2 == 0)
                {
                    for (int index = 0; index < (iLen / 2); index++)
                    {
                        string byteValue = pHexString.Substring(index * 2, 2);
                        byteVal = byte.Parse(byteValue, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                        pByteArray[index] = byteVal;
                    }

                    rv = true;
                }
            }

            return rv;
        }

        static public string ConvertHexStringToByteArray(byte[] pByteArray)
        {
            return BitConverter.ToString(pByteArray);
        }

        static public string ConvertHexStringToByteArrayReversed(byte[] pByteArray)
        {
            return BitConverter.ToString(ReverseByteArray(pByteArray));
        }

        static private byte[] ReverseByteArray(byte[] input)
        {
            if (input == null)
                throw new ArgumentNullException(nameof(input));
            byte[] reversed = new byte[input.Length];
            for (int i = 0; i< input.Length; i++)
            {
                reversed[i] = input[input.Length - 1 - i];
            }
            return reversed;
        }


        static public string ConvertBcdToString(byte[] bcdArray)
        {
            char[] result = new char[bcdArray.Length * 2];

            for (int i = 0; i < bcdArray.Length; i++)
            {
                if (bcdArray[i] == 0xFF)
                {
                    // Skip 0xFF values
                    continue;
                }
                // Extract the high nibble (first 4 bits)
                result[2 * i] = (char)((bcdArray[i] >> 4) + '0');
                // Extract the low nibble (last 4 bits)
                result[2 * i + 1] = (char)((bcdArray[i] & 0x0F) + '0');
            }

            return new string(result);
        }

        static public string ConvertByteArrayToHexString(byte[] pByteArray, int numBytes)
        {
            return BitConverter.ToString(pByteArray, 0, numBytes);
        }
        static public string ConvertByteArrayToHexString(byte[] pByteArray)
        {
            int numBytes = pByteArray.Length;
            return ConvertByteArrayToHexString(pByteArray, numBytes);
        }

        static public string ConvertShortArraytoHexString(short[] shortArray, int numBytes)
        {
            string strShortArray ="";
            int len = shortArray.Length < numBytes ? shortArray.Length : numBytes;
            for (int i = 0; i < len; i++)
            {
                //strShortArray = strShortArray + String.Format("{0:X2}", shortArray[i].ToString()) + " ";
                strShortArray = strShortArray + shortArray[i].ToString("X2") + " ";
            }
            return strShortArray;
        }

        static public string ConvertIntArraytoHexString(int[] intArray, int numBytes)
        {
            string strIntArray = "";
            for (int i = 0; i < numBytes; i++)
            {
                strIntArray = strIntArray + String.Format("{0:X2}", intArray[i].ToString()) + " ";
            }
            return strIntArray;
        }

        static public  int IpToInt(string addr)
        {
           
            return (int)IPAddress.NetworkToHostOrder(
                 (int)IPAddress.Parse(addr).Address);
        }

        internal static char[] InsertIntoCharArray(string str, int charArraySize)
        {
            char[] charArr = new char[charArraySize];

            //get the length of the string
            str = str + '\0';
            int strLen = str.Length;
            char[] strCharArr = str.ToCharArray();
            int j = 0;

            for (int i = charArraySize - strLen; i < charArraySize; i++)
            {
                charArr[i] = strCharArr[j];
                j++;
            }

            return charArr;
        }
         
        internal static string ConvertCharArrayIntoString(char[] charArray, int chaArraySize)
        {
            string r = "";
           
            return r;
        }
        internal static string GetIPfromInt(int ipaddress)
        {
            string strIpaddress =
                ((ipaddress & 0x00000000FF000000) >> 24 ).ToString() +
                "." + ((ipaddress & 0x0000000000FF0000) >> 16).ToString() +
                  "." + ((ipaddress & 0x000000000000FF00) >> 8).ToString() +
                    "." + (ipaddress & 0x00000000000000FF).ToString();

            return strIpaddress;
        }

        internal static char[] ConvertIPaddressStringToCharArray(string strIpAddress)
        {
            char[] charArray = new char[128];
            for (int i = 0; i < 128; i++)
            {
                charArray[i] = '\0';
            }

            for (int i = 0; i < strIpAddress.Length; i++)
                charArray[i] = strIpAddress[i];
            return charArray;
        }
    }
}
