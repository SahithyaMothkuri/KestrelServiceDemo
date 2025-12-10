using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; 


namespace AeroChat
{
    public class LogMessages
    {
        static string fileName = "MessagesLog.txt";


        public LogMessages()
        {

            //using (StreamWriter sw = File.AppendText(fileName))
            //{
            //    sw.WriteLine(DateTime.Now.ToString() + " **** Init Messages Log ***");
            //}

        }

        public void AppendLine(string line)
        {
            using (StreamWriter sw = File.AppendText(fileName))
            {
                sw.WriteLine(line);
            }
        }


        public void LastLines()
        {
            //// Read in lines from file.
            //using (FileStream sr = File.OpenRead(fileName))
            //{
            //    sr.
            //}
            //foreach (string line in File.ReadLines(fileName))
            //{
            //    line.
            //    Console.WriteLine( line);
            //}
        }
    }
}
