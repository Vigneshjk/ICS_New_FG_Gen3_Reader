using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class Sound: InterSound
    {
        public void PlaySound()
        {
            if(DC.ItemSts == true)
            System.Media.SystemSounds.Beep.Play();
        }
    }
}
