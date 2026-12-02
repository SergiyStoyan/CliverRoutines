//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;

namespace Cliver
{
    public partial class Log
    {
        /// <summary>
        /// The base log writer. 
        /// (!)It can be referenced in the code and reused so it never is disposed and removed from the dictionary.
        /// </summary>
        abstract public partial class Writer //: IDisposable
        {
            //public void Dispose()
            //{
            //    Close();
            //}

            ~Writer()
            {
                Close();
            }

            internal Writer(string name)
            {
                Name = name;
                Is2BeLogged = (messageType) => Log.Is2BeLogged(this, messageType);
            }

            /// <summary>
            /// Log name.
            /// </summary>
            public readonly string Name;

            /// <summary>
            /// Message importance level.
            /// </summary>
            public Level Level { get; set; } = Log.DefaultLevel;

            ///// <summary>
            ///// Message handler (optional).
            ///// </summary>
            //public Event<WritingHandlerArguments> WritingEvent { get; set; } = Log.DefaultWritingEvent;

            /// <summary>
            /// Log file path.
            /// </summary>
            public string File { get; protected set; } = null;

            abstract internal void SetFile();
            protected int fileCounter = 0;

            /// <summary>
            /// Maximum log file length in bytes.
            /// If negative than no effect.
            /// </summary>
            public int MaxFileSize = Log.DefaultMaxFileSize;

            /// <summary>
            /// Close the log
            /// </summary>
            public void Close()
            {
                lock (this)
                {
                    logWriter?.Close();
                    logWriter = null;
                }
            }

            internal bool IsClosed
            {
                get
                {
                    return logWriter == null;
                }
            }

            /// <summary>
            /// Base writting log method.
            /// </summary>
            public void Write(Log.MessageType messageType, string message, string details = null)
            {
                lock (this)
                {
                    //bool shouldLog = Writing?.GetInvocationList().Select(a => ((OnWrite)a)(this, messageType, message, details)).Any(a => a == true) ?? true;
                    Writing?.Invoke(this, messageType, message, details);
                    if (Is2BeLogged != null && Is2BeLogged(messageType))
                    {
                        if (MaxFileSize > 0)
                        {
                            FileInfo fi = new FileInfo(File);
                            if (fi.Exists && fi.Length > MaxFileSize)
                            {
                                fileCounter++;
                                SetFile();
                            }
                        }

                        if (logWriter == null)
                        {
                            Directory.CreateDirectory(PathRoutines.GetFileDir(File));
                            logWriter = new StreamWriter(File, true);
                        }

                        message = (messageType == MessageType.LOG ? "" : messageType.ToString() + ": ") + message + (string.IsNullOrWhiteSpace(details) ? "" : "\r\n\r\n" + details);
                        logWriter.WriteLine(DateTime.Now.ToString(Log.TimePattern) + message);
                        logWriter.Flush();
                    }
                    if (messageType == MessageType.EXIT)
                        Environment.Exit(0);
                }
            }
            protected TextWriter logWriter = null;

            public delegate bool OnIs2BeLogged(Log.MessageType messageType);
            public OnIs2BeLogged Is2BeLogged = null;

            /// <summary>
            /// Called for Writing. 
            /// </summary>
            public delegate void OnWrite(Writer writer, Log.MessageType messageType, string message, string details);
            /// <summary>
            /// Triggered before writing message.
            /// </summary>
            static public event OnWrite Writing = null;

            /// <summary>
            /// Remove all subscriptions for the Writing event.
            /// </summary>
            static public void ClearWritingSubscriptions()
            {
                Writing = null;
                //foreach (Delegate d in Writing.GetInvocationList())
                //    Writing -= (OnWrite)d;
            }
        }
    }
}