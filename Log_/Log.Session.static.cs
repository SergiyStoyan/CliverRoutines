//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System.Linq;
using System.Collections.Generic;
using System.IO;

namespace Cliver
{
    public static partial class Log
    {
        public partial class Session
        {
            static readonly Dictionary<string, Session> names2Session = new Dictionary<string, Session>();

            /// <summary>
            /// Close all the sessions. The sessions can be used after and will proceed in new folders.
            /// </summary>
            internal static void CloseAll()
            {
                lock (lockLog)//(!)names2Session may bring to interlock
                {
                    foreach (Session s in names2Session.Values)
                        s.Close();
                    //names2Session.Clear(); !!!removing a session will bring to duplicating it if it is referenced in the calling code. It can cause interlock!
                }
            }

            ///// <summary>
            ///// (!)Use with caution. Closes and forgets sessions and their writers. Re-using them can bring to interlock or exceptions.
            ///// </summary>
            //internal static void RemoveAll()
            //{
            //    lock (lockLog)//(!)names2Session may bring to interlock
            //    {
            //        foreach (Session s in names2Session.Values)
            //            s.Remove();
            //    }
            //}

            /// <summary>
            /// Get the session.
            /// It will be created if not exists.
            /// </summary>
            /// <param name="sessionName">session name</param>
            /// <returns>session</returns>
            public static Session Get(string sessionName)
            {
                if (!names2Session.TryGetValue(sessionName, out Session s))
                    lock (lockLog)//(!)names2Session may bring to interlock
                    {
                        if (!names2Session.TryGetValue(sessionName, out s))
                        {
                            s = new Session(sessionName);
                            names2Session[sessionName] = s;
                        }
                    }
                return s;
            }

            /// <summary>
            /// Get all the existing sessions.
            /// </summary>
            /// <returns>existing sessions</returns>
            public static List<Session> GetAll()
            {
                lock (lockLog)//(!)names2Session may bring to interlock
                {
                    return names2Session.Values.ToList();
                }
            }

            //public static void ClearWritingEventHandlersAll()
            //{
            //    lock (lockObject)//(!)names2Session may bring to interlock
            //    {
            //        foreach (Session s in names2Session.Values)
            //            s.ClearWritingEventHandlers();
            //    }
            //}
        }

        //public static readonly sessions Sessions = new sessions();
        //public class sessions
        //{
        //    /// <summary>
        //    /// alias for Session.Get(s)
        //    /// </summary>
        //    /// <param name="s"></param>
        //    /// <returns></returns>
        //    public Session this[string s]
        //    {
        //        get
        //        {
        //            return Session.Get(s);
        //        }
        //    }
        //    /// <summary>
        //    /// alias for Session.GetAll()
        //    /// </summary>
        //    /// <returns></returns>
        //    public static List<Session> GetAll()
        //    {
        //        return Session.GetAll();
        //    }

        //    internal sessions() { }
        //}
    }
}