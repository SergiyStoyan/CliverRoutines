//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Linq;
using System.Collections.Generic;

namespace Cliver
{
    public partial class Log
    {
        public partial class Session
        {
            public partial class ThreadWriter
            {
                void writeExit()
                {
                    Log.Write("EXITING...: due to thread #" + Name + ". See the respective Log");
                }

                override public void Exit(string message)
                {
                    writeExit();
                    base.Exit(message);
                }

                override public void Exit2(string message)
                {
                    writeExit();
                    base.Exit2(message);
                }

                override public void Exit(Exception e)
                {
                    writeExit();
                    base.Exit(e);
                }
            }
        }
    }
}