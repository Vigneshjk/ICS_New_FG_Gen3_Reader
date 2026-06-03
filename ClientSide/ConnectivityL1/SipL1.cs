using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Globalization;
using System.Text.RegularExpressions;

namespace _2CQR
{
    public partial class SipL1
    {
        private static int MAX_RETRY_ALLOWED = 3;
        private static string data = null;
        // To convert the IPAddress and port to respective format
        public IPEndPoint CreateIPEndPoint(string endPoint)
        {
            // To hold the end point
            string[] ep = endPoint.Split('*');

            // if(ep.Length != 2) throw new FormatException("Invalid endpoint format");
            // T
            // o hold the IPAddress in IPAddress format
            IPAddress ip = IPAddress.None; // Assign a default value
            // To hold the port
            int port = 0;
            try
            {
                IPAddress[] addresses = Dns.GetHostAddresses(ep[0]);
                if (addresses.Length > 0)
                {
                    ip = addresses[0];
                    if (ep.Length > 1)
                        int.TryParse(ep[1], NumberStyles.None, NumberFormatInfo.CurrentInfo, out port);
                }
                return new IPEndPoint(ip, port);
                //// Parse IP
                //IPAddress.TryParse(ep[0], out ip);
                //// Parse the port
                //if (ep.Length > 1)
                //    int.TryParse(ep[1], NumberStyles.None, NumberFormatInfo.CurrentInfo, out port);
                //// return IPEndpoint
                //return new IPEndPoint(ip, port);
            }
            // If Ip is not of required format , Catch
            catch (Exception ex)
            {
                // Make Ip address as 0 and port as 0 and return
                IPAddress.TryParse("000.00.00.000", out ip);
                int.TryParse("0", NumberStyles.None, NumberFormatInfo.CurrentInfo, out port);
                return new IPEndPoint(ip, port);
            }


        }

        //public static IPEndPoint CreateIPEndPoint(string endPoint)
        //{
        //    string[] ep = endPoint.Split('*');

        //    if (ep.Length != 2)
        //        throw new FormatException("Invalid endpoint format");

        //    string host = ep[0];
        //    host = Regex.Replace(host, @"^https?://", "").TrimEnd('/');
        //    int port;

        //    if (!int.TryParse(ep[1], NumberStyles.None, NumberFormatInfo.CurrentInfo, out port))
        //        throw new FormatException("Invalid port number");

        //    IPAddress ip;

        //    try
        //    {
        //        if (!IPAddress.TryParse(host, out ip))
        //        {
        //            // Resolve domain name to IP address
        //            IPAddress[] addresses = Dns.GetHostAddresses(host);
        //            if (addresses.Length > 0)
        //                ip = addresses[0]; // Use the first resolved IP
        //            else
        //                throw new Exception("Could not resolve host");
        //        }

        //        return new IPEndPoint(ip, port);
        //    }
        //    catch
        //    {
        //        // Fallback to 0.0.0.0:0 in case of errors
        //        return new IPEndPoint(IPAddress.Parse("0.0.0.0"), 0);
        //    }
        //}
        // To establish Socket connection
        public bool ConnectSocket()
        {
            // Initialize sts to true
            bool sts = true;
            // Create IPEndpoint
            IPEndPoint remoteEP = CreateIPEndPoint(DC.dAHolder[(int)DC.dAName.SIP]);//"127.0.0.1:11000");//
            // Create Server Connection
            try
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "----------------------------------------------------------------------------------");
                DC.ErrorLogFile(DC.SERVFILELOC, "SOCKETS: ( " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + ") Connecting to host");
                // Create a TCP/IP  socket.
                DC.sender = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                // Connect the socket to the remote endpoint. Catch any errors.
                try
                {

                    // Connect to server
                    DC.sender.Connect(remoteEP);
                    DC.ErrorLogFile(DC.SERVFILELOC, "SOCKETS: ( " + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + ") Connected to host");
                }
                // Catch if the server is not connecting
                catch (Exception ex)
                {
                    // Make sts false
                    DC.errMsg = "EcoSi1002:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                    sts = false;
                }
            }
            // Catch if the server is not created
            catch (Exception ex)
            {
                // Make sts false
                DC.errMsg = "EcoSi1001:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sts = false;
            }
            // Return status
            return sts;
        }

        public string sendMsgConnCore(byte[] msg)
        {
            string sts = "xxx";
            // Data buffer for incoming data.
            byte[] bytes = new byte[1024];
            // Try to send and receive data from and to server via socket
            try
            {
                DC.sender.SendTimeout = Int32.Parse(DC.dAHolder[(int)DC.dAName.WaitForServerResponse]) * 1000;
                int bytesRec = 0;
                if (DC.sender.Available != 0)
                {
                    bytesRec = DC.sender.Receive(bytes);
                    sts = Encoding.Default.GetString(bytes, 0, bytesRec);
                    DC.ErrorLogFile(DC.SERVFILELOC, "RCVD2: (" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + ") " + sts);
                }

                // Send the bytes
                int bytesSent = DC.sender.Send(msg);
                // Copy in Log
                if (msg.Length == 3)
                    DC.ErrorLogFile(DC.SERVFILELOC, "SENT: (" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + ") " + "97\r");
                else
                    DC.ErrorLogFile(DC.SERVFILELOC, "SENT: (" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + ") " + DC.messSendData);

                // Receive the response from the remote device.
                try
                {
                    // Set the Time Out
                    DC.sender.ReceiveTimeout = Int32.Parse(DC.dAHolder[(int)DC.dAName.WaitForServerResponse]) * 1000; // iT WAS 1000
                    bytesRec = DC.sender.Receive(bytes);
                    sts = Encoding.Default.GetString(bytes, 0, bytesRec);
                    //DC.ErrorLogFile(DC.ERRFILELOC, "Bytes Received" + bytesRec);
                    while (bytesRec == 1024 && DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPCTAE")
                    {
                        //DC.ErrorLogFile(DC.ERRFILELOC, "Bytes Received1" + bytesRec);
                        bytesRec = DC.sender.Receive(bytes);
                        sts += Encoding.Default.GetString(bytes, 0, bytesRec);
                    }
                    if (bytesRec >= 250 && (DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPAgaKhan"))//|| DC.dAHolder[(int)DC.dAName.MeansOfComm] == "SIPSoul"))
                    {
                       // DC.ErrorLogFile(DC.ERRFILELOC, "Bytes Received2" + bytesRec);
                        bytesRec = DC.sender.Receive(bytes);
                        sts += Encoding.Default.GetString(bytes, 0, bytesRec);
                    }
                    if (!sts.Contains(Environment.NewLine))
                        sts += "\n";
                    // Copy in Log
                    DC.ErrorLogFile(DC.SERVFILELOC, "RCVD: (" + DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss") + ") " + sts);
                }
                // If no response from server , Catch
                catch (Exception ex)
                {
                    DC.errMsg = "EcoSi1004:";
                    DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                }
            }
            // If the SC is not sending data to server, Catch
            catch (Exception ex)
            {
                DC.errMsg = "EcoSi1005:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
            }
            return sts;
        }

        private string calcChecksum()
        {
            try
            {
                char[] checkChar = null;
                Int64 tempCheckChar = 0;
                ushort tempChecksum;
                checkChar = DC.messSendData.ToCharArray();
                for (int cnt = 0; cnt < checkChar.Length; cnt++)
                {
                    tempCheckChar += (checkChar[cnt]);
                }
                tempChecksum = (ushort)tempCheckChar;
                //    temp1 = 
                tempChecksum = (ushort)~tempChecksum;
                tempChecksum += 1;
                return (DC.messSendData + String.Format("{0:X}", tempChecksum) + "\r");
            }
            catch (Exception e)
            {
                DC.errMsg = "EcoSi1006:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + e.ToString());
                return DC.messSendData;
            }
        }

        // To send message
        public string SendMsg()
        {
            string sendData = "";
            // Data buffer for incoming data.
            byte[] bytes = new byte[1024];
            DC.enterCriticalArea = true;
            try
            {
                if (DC.dAHolder[(int)DC.dAName.SIPChkSum].Substring(0,1) == "Y")
                {
                    DC.messSendData += "|AY" + DC.sipVariantTypeSel.getSeq().ToString() + "AZ";
                    DC.messSendData = calcChecksum();
                }
                else if(DC.dAHolder[(int)DC.dAName.SIPChkSum].Substring(0,1) == "D")
                {
                    DC.messSendData += "\r";
                }
                else
                {
                    DC.messSendData += "|" + "\r";
                }
                int attempts = 0;
                // Encode the data string into a byte array.
                byte[] msg = Encoding.Default.GetBytes(DC.messSendData);
                while (((data = sendMsgConnCore(msg)) == "xxx") && (attempts < MAX_RETRY_ALLOWED))
                {
                    attempts++;
                }
                if (attempts != MAX_RETRY_ALLOWED)
                {
                    attempts = 0;
                    while ((DC.sipVariantTypeSel.recChkSum(data) == false) && (attempts < MAX_RETRY_ALLOWED + 4))
                    {
                        data = null;
                        attempts++;
                        sendResendMsg();
                    }
                }
                data = data == null ? "xxx" : data;
                sendData = data;
            }
            catch (Exception ex)
            {
                DC.errMsg = "EcoSi1003:";
                DC.ErrorLogFile(DC.ERRFILELOC, DC.errMsg + "-" + ex.ToString());
                sendData = "xxx";
            }
            DC.enterCriticalArea = false;
            return sendData;
        }


        public void getseq()
        {
            /*  string seq = "";
              switch (DC.messSendData.Substring(0, 2))
              {
                  case "11":
                      seq = 
                      break;
                  case "09":
                      break;
                  case "99":
                      break;
                  case "93":
                      break;
                  case "63":
                      break;
                  case "35":
                      break;
                  case "17":
                      break;
              }*/
        }
        public bool sendResendMsg()
        {
            byte[] msg = Encoding.Default.GetBytes("97\r");
            string sts = sendMsgConnCore(msg);
            data = sts;
            return sts != null;

        }
        // To release socket
        public void ReleaseSocket()
        {
            // Try closing socket
            try
            {
                if (DC.sender != null)
                {
                    // Close the Socket
                    DC.ErrorLogFile(DC.SERVFILELOC, "SOCKETS: ( " + DateTime.Now.ToString() + " ) Closing connection to host");
                    // Release the socket.
                    DC.sender.Shutdown(SocketShutdown.Both);
                    DC.sender.Close();
                    DC.ErrorLogFile(DC.SERVFILELOC, "SOCKETS: (" + DateTime.Now.ToString() + " ) Connection to host is closed");
                    DC.ErrorLogFile(DC.SERVFILELOC, "----------------------------------------------------------------------------------");
                }
            }
            // Catch if socket is not released properly
            catch
            {
                DC.ErrorLogFile(DC.SERVFILELOC, "SOCKETS: (" + DateTime.Now.ToString() + " ) Connection to host NOT closed");
                DC.ErrorLogFile(DC.SERVFILELOC, "----------------------------------------------------------------------------------");
            }
        }
    }
}
