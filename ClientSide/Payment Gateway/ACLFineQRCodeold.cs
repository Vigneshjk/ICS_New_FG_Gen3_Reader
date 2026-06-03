using getepay_sdk;
using System;


namespace _2CQR
{
    public class ACLFineQRCode : InterFineQRCode
    {
        public PayFineReqVar IsFineChecking(float fine)
        {
            PayFineReqVar payFineVar = new PayFineReqVar();
            try
            {

                GetepayConfig config = new GetepayConfig();
                config.mid = "1143355";
                config.terminalId = DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];

                // config.terminalId = "Getepay.idbibank374868@icici";//DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];// "Getepay.merchant61062@icici";
                config.key = "7b2ZxcV4MgdKtaO2AclGrxmfA19FqWFkSmsQZMhiyYU=";//"JoYPd+qso9s7T+Ebj8pi4Wl8i+AHLv+5UNJxA3JkDgY=";
                config.iv = "fbApYjz4kGqzysozLsuwug==";//"hlnuyA9b4YxDq6oJSZFl8g==";
                config.url = DC.dAHolder[(int)DC.dAName.QRCodeUrl];//"https://portal.getepay.in:8443/getepayPortal/pg/generateInvoice";

                GetepayRequest request = new GetepayRequest();
                request.terminalId = config.terminalId;
                request.udf1 = "";  //phone number
                request.udf2 = "";
                request.udf3 = "Test Form";
                request.udf4 = "";
                request.udf5 = "";
                request.udf6 = "";
                request.mid = config.mid;
                request.amount = fine.ToString();
                request.merchantTransactionId = "Sample07042023-4";
                request.transactionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                request.udf7 = "";
                request.udf8 = "";
                request.udf9 = "";
                request.udf10 = "";
                // request.ru = "https://pay1.getepay.in:8443/getepayPortal/pg/pgPaymentResponse";
                request.ru = "https://portal.getepay.in:8443/getepayPortal/pg/pgPaymentResponse";
                request.callbackUrl = "https://webhook.site/540ffa8e-979e-4074-b9df-e66ba1edd33b"; request.currency = "INR";
                request.paymentMode = "ALL";
                request.bankId = "";
                request.txnType = "single";
                request.productType = "IPG";
                request.txnNote = "Test Txn";
                request.vpa = config.terminalId;
                //Getepay.idbibank374868@icici

                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

                // GetepayOrderResponse orderResponse = Getepay.generateRequest(config, request);

                GetepayOrderResponse orderResponse = null;
                try
                {
                    orderResponse = Getepay.generateRequest(config, request);
                    if (orderResponse == null)
                    {
                        DC.ErrorLogFile(DC.ERRFILELOC, "ENACPF10002: generateRequest returned null");
                        return payFineVar;
                    }
                }
                catch (Exception ex)
                {
                    DC.ErrorLogFile(DC.ERRFILELOC, "ENACPF10003: Exception in generateRequest - " + ex.ToString());
                    return payFineVar;
                }
                payFineVar.qrPath = orderResponse.qrPath;
                payFineVar.paymentid = orderResponse.paymentId;
                payFineVar.fine = fine;
                payFineVar.status = true;
                DC.ErrorLogFile(DC.FINELOC, payFineVar.status.ToString());
                DC.ErrorLogFile(DC.FINELOC, "Payment Initiated Name: " + DC.userName + ", .Fine amount: " + request.amount + ", .Payment Id : " + payFineVar.paymentid);
                DC.payment_sts = "Payment_Initiated";
            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ENACPF10001:" + e.ToString());
            }
            return payFineVar;
        }

        public string requery(string paymentId)
        {
            try
            {


                GetepayConfig config = new GetepayConfig();

                config.mid = "1143355";
                config.terminalId = "Getepay.idbibank374868@icici";//DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];// "Getepay.merchant61062@icici";
                config.key = "7b2ZxcV4MgdKtaO2AclGrxmfA19FqWFkSmsQZMhiyYU=";//"JoYPd+qso9s7T+Ebj8pi4Wl8i+AHLv+5UNJxA3JkDgY=";
                config.iv = "fbApYjz4kGqzysozLsuwug==";
                config.url = DC.dAHolder[(int)DC.dAName.QRCodeUrl].Replace("generateInvoice", "invoiceStatus");// "https://pay1.getepay.in:8443/getepayPortal/pg/invoiceStatus";
                DC.ErrorLogFile(DC.FINELOC, config.url);

                GetepayRequery getepayRequery = new GetepayRequery();
                getepayRequery.paymentId = paymentId;
                getepayRequery.terminalId = config.terminalId;
                getepayRequery.mid = config.mid;


                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
                // Make the requery request
                GetepayRequeryResponse requeryResponse = Getepay.requeryRequest(config, getepayRequery);
                DC.ErrorLogFile(DC.FINELOC, requeryResponse.txnStatus + ", .Payment Id: " + getepayRequery.paymentId.ToString());
                DC.payment_sts = "RequeryStatus_Initiated";
                return requeryResponse.txnStatus;

            }
            catch (Exception e)
            {
                DC.ErrorLogFile(DC.ERRFILELOC, "ENACPF100002:" + e.ToString());
                return "ERROR";
            }
        }
    }

    public class PayFineReqVar
    {
        public bool status = false;
        public string paymentid = "";
        public float fine = 0;
        public string qrPath = "";
    }
}















//using getepay_sdk;
//using System;


//namespace _2CQR
//{
//    public class ACLFineQRCode : InterFineQRCode
//    {
//        public PayFineReqVar IsFineChecking(float fine)
//        {
//            PayFineReqVar payFineVar = new PayFineReqVar();
//            try
//            {
//                DC.enterCriticalArea = true;
//            //    System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

//                GetepayConfig config = new GetepayConfig();
//                config.mid = "1143355";
//                config.terminalId = DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];
//                //config.terminalId = "Getepay.idbibank374868@icici";//DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];// "Getepay.merchant61062@icici";
//                config.key = "7b2ZxcV4MgdKtaO2AclGrxmfA19FqWFkSmsQZMhiyYU=";//"JoYPd+qso9s7T+Ebj8pi4Wl8i+AHLv+5UNJxA3JkDgY=";
//                config.iv = "fbApYjz4kGqzysozLsuwug==";//"hlnuyA9b4YxDq6oJSZFl8g==";
//                config.url = DC.dAHolder[(int)DC.dAName.QRCodeUrl];//"https://portal.getepay.in:8443/getepayPortal/pg/generateInvoice";

//                GetepayRequest request = new GetepayRequest();
//                request.terminalId = config.terminalId;
//                request.udf1 = "";  //phone number
//                request.udf2 = "";
//                request.udf3 = "Test Form";
//                request.udf4 = "";
//                request.udf5 = "";
//                request.udf6 = "";
//                request.mid = config.mid;
//                request.amount = fine.ToString();
//                request.merchantTransactionId = "Sample07042023-4";
//                request.transactionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
//                request.udf7 = "";
//                request.udf8 = "";
//                request.udf9 = "";
//                request.udf10 = "";
//                // request.ru = "https://pay1.getepay.in:8443/getepayPortal/pg/pgPaymentResponse";
//                request.ru = "https://portal.getepay.in:8443/getepayPortal/pg/pgPaymentResponse";
//                request.callbackUrl = "https://webhook.site/540ffa8e-979e-4074-b9df-e66ba1edd33b";
//                request.currency = "INR";
//                request.paymentMode = "ALL";
//                request.bankId = "";
//                request.txnType = "single";
//                request.productType = "IPG";
//                request.txnNote = "Test Txn";
//                request.vpa = config.terminalId;
//                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
//                GetepayOrderResponse orderResponse = Getepay.generateRequest(config, request);
//                payFineVar.qrPath = orderResponse.qrPath;
//                payFineVar.paymentid = orderResponse.paymentId;
//                payFineVar.fine = fine;
//                payFineVar.status = true;
//                DC.ErrorLogFile(DC.FINELOC, payFineVar.status.ToString());
//                DC.ErrorLogFile(DC.FINELOC, "Payment Initiated Name: " + DC.userName + ", Fine amount: " + request.amount + ", Fine ID: " + payFineVar.paymentid);
//                DC.payment_sts = "Payment_Initiated";
//            }
//            catch (Exception e)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "ENACPF10001:" + e.ToString());
//            }
//            DC.enterCriticalArea = false;
//            return payFineVar;
//        }

//        public string requery(string paymentId)
//        {
//            try
//            {
//                DC.enterCriticalArea = true;
//                System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;

//                GetepayConfig config = new GetepayConfig();
//                config.mid = "1143355";
//                config.terminalId = DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];
//                //config.terminalId = "Getepay.idbibank374868@icici";//DC.dAHolder[(int)DC.dAName.QRCodeTerminalId];// "Getepay.merchant61062@icici";
//                config.key = "7b2ZxcV4MgdKtaO2AclGrxmfA19FqWFkSmsQZMhiyYU=";//"JoYPd+qso9s7T+Ebj8pi4Wl8i+AHLv+5UNJxA3JkDgY=";
//                config.iv = "fbApYjz4kGqzysozLsuwug==";//"hlnuyA9b4YxDq6oJSZFl8g==";
//                config.url = DC.dAHolder[(int)DC.dAName.QRCodeUrl].Replace("generateInvoice", "invoiceStatus");// "https://pay1.getepay.in:8443/getepayPortal/pg/invoiceStatus";

//                GetepayRequery getepayRequery = new GetepayRequery();
//                getepayRequery.paymentId = paymentId;
//                getepayRequery.terminalId = config.terminalId;
//                getepayRequery.mid = config.mid;

//                // Make the requery request
//                GetepayRequeryResponse requeryResponse = Getepay.requeryRequest(config, getepayRequery);
//                DC.ErrorLogFile(DC.FINELOC, requeryResponse.txnStatus + getepayRequery.paymentId.ToString());

//               // DC.payment_sts = "RequeryStatus_Initiated";
//                return requeryResponse.txnStatus;
//            }
//            catch(Exception e)
//            {
//                DC.ErrorLogFile(DC.ERRFILELOC, "ENACPF100002:" + e.ToString());                 
//            }
//            DC.enterCriticalArea = false;
//            return "ERROR";
//        }
//    }

//    public class PayFineReqVar
//    {
//        public bool status = false;
//        public string paymentid = "";
//        public float fine = 0;
//        public string qrPath = "";
//    }
//}


