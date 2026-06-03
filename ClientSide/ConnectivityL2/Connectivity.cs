using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Connectivity
    {
        // Timer to trigger server connection on loading
        public System.Windows.Forms.Timer serverTmr = new System.Windows.Forms.Timer();

        public void initTimers()
        {
            serverTmr.Interval = 2;
            serverTmr.Tick += new EventHandler(serverTmrTick);
            serverTmr.Start();
        }

        public void stopTimer()
        {
            serverTmr.Stop();
        }

        // On triggering Server Timer Event
        public void serverTmrTick(object sender, EventArgs e)
        {
            serverTmr.Stop();
            if ((DC.connInitialized == false) && (DC.connTypeSel.ServerConnection() == false))
            {
                DC.logtypesel.onlinests(false);
                DC.connInitialized = false;
                serverTmr.Interval = Int32.Parse(DC.dAHolder[(int)DC.dAName.ServerInitialTime]) * 60000;
            }
            // else
            else if ((DC.connInitialized == true) && (DC.connTypeSel.OnlineStsCheck() == false))
            {
                DC.logtypesel.onlinests(false);
                serverTmr.Interval = Int32.Parse(DC.dAHolder[(int)DC.dAName.ServerInitialTime]) * 60000;
                DC.connInitialized = false;
                DC.firstTimeEnter = false;
            }
            else
            {
                DC.logtypesel.onlinests(true);
                DC.connInitialized = true;
                serverTmr.Interval = Int32.Parse(DC.dAHolder[(int)DC.dAName.ServerOnlineTime]) * 60000;
            }
            serverTmr.Start();
            DC.formTriggerTmr.Start();
        }


    }
}
