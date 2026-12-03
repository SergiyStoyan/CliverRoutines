//********************************************************************************************
//Author: Sergiy Stoyan
//        s.y.stoyan@gmail.com, sergiy.stoyan@outlook.com, stoyan@cliversoft.com
//        http://www.cliversoft.com
//********************************************************************************************
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Cliver
{
    /// <summary>
    /// Sleep not freezing the app
    /// </summary>
    public static class ThreadRoutines
    {
        /// <summary>
        /// Locks on multiple objects in a deterministic order to prevent deadlocks caused by circular waiting.
        /// (!)To unlock the objects, Unlock() must be used.
        /// </summary>
        /// <param name="lockObjects">the ordered list of the objects locked on</param>
        public static List<object> Lock(IEnumerable<object> lockObjects)
        {
            // (!)Remember the order of locking so EVERY thread locks to prevent deadlocks caused by circular waiting. 
            var orderedLockObjects = lockObjects.Distinct()/*.OrderBy(a => RuntimeHelpers.GetHashCode(a))*/.ToList();
            orderedLockObjects.ForEach(a => Monitor.Enter(a));
            return orderedLockObjects;
        }

        /// <summary>
        /// Unlocks on multiple objects. Must be used consequently to Lock().
        /// </summary>
        /// <param name="orderedLockObjects">it must be the same list returned by Lock()</param>
        public static void Unlock(List<object> orderedLockObjects)
        {
            // (!)EVERY thread unlocks in the reverse order to prevent deadlocks caused by circular waiting. 
            orderedLockObjects.Reverse();
            orderedLockObjects.ForEach(a => Monitor.Exit(a));
        }

        public static Thread Start(ThreadStart code, bool background = true, ApartmentState state = ApartmentState.Unknown)
        {
            Thread t = new Thread(code);
            if (state != ApartmentState.Unknown)
                t.SetApartmentState(state);
            t.IsBackground = background;
            t.Start();
            return t;
        }

        public delegate void ErrorHandler(Exception e);

        public static Thread StartTry(Action code, ErrorHandler onError = null, Action finallyCode = null, bool background = true, ApartmentState state = ApartmentState.Unknown)
        {
            void start()
            {
                try
                {
                    code.Invoke();
                }
                catch (ThreadAbortException)
                {
                    Thread.ResetAbort();
                }
                catch (Exception e)
                {
                    try
                    {
                        if (onError == null)
                            throw;
                        onError.Invoke(e);
                    }
                    catch (ThreadAbortException)
                    {
                        Thread.ResetAbort();
                    }
                }
                finally
                {
                    finallyCode?.Invoke();
                }
            }
            Thread t = new Thread(start);
            if (state != ApartmentState.Unknown)
                t.SetApartmentState(state);
            t.IsBackground = background;
            t.Start();
            return t;
        }

        public static Thread StartTrySta(Action code, ErrorHandler onError = null, Action finallyCode = null, bool background = true)
        {
            return StartTry(code, onError, finallyCode, background, ApartmentState.STA);
        }

        public static bool TryAbort(this Thread thread, int timeoutMss, int pollTimeSpanMss = 300, int pollMinNumber = -1)
        {
            if (thread == null || !thread.IsAlive)
                return true;
            return WaitRoutines.WaitForCondition(() => { thread.Abort(); thread.Join(pollTimeSpanMss); return !thread.IsAlive; }, timeoutMss, pollTimeSpanMss, true, pollMinNumber);
        }

        //static HashSet<Thread> threads = new HashSet<Thread>();

        //public static Thread GetThread(ThreadStart st)
        //{
        //    lock (threads)
        //    {
        //        Thread t = new Thread(st);
        //        threads.Add(t);
        //        return t;
        //    }
        //}

        //public static void Shutdown()
        //{
        //    lock (threads)
        //    {
        //        foreach (Thread t in threads)
        //            if (t != Thread.CurrentThread)
        //                t.Abort();
        //    }
        //}

        //public static void Kill(Thread t)
        //{
        //    lock (threads)
        //    {
        //        threads.Remove(t);
        //        t.Abort();
        //    }
        //}

        //public static void Wait(long milliseconds, int poll_interval_in_mss = 20)
        //{
        //    if (milliseconds / 2 < poll_interval_in_mss) poll_interval_in_mss /= 2;
        //    DateTime t = DateTime.Now.AddMilliseconds(milliseconds);
        //    while (t > DateTime.Now)
        //    {
        //        Application.DoEvents();
        //        Thread.Yield();
        //        if(poll_interval_in_mss > 0)
        //            Thread.Sleep(poll_interval_in_mss);
        //    }
        //}

        ///// <summary>
        ///// Waiting not freezing the app
        ///// </summary>
        //public static object WaitForObject(Func<object> check_condition, int timeout_in_mss, int poll_interval_in_mss = 20)
        //{
        //    object o = null;
        //    DateTime dt = DateTime.Now + new TimeSpan(0, 0, 0, 0, timeout_in_mss);
        //    while (dt > DateTime.Now)
        //    {
        //        o = check_condition();
        //        if (o != null)
        //            break;
        //        Application.DoEvents();
        //        Thread.Sleep(poll_interval_in_mss);
        //    }
        //    return o;
        //}

        ///// <summary>
        ///// Waiting not freezing the app
        ///// </summary>
        //public static object WaitForCondition(Func<bool> check_condition, int timeout_in_mss, int poll_interval_in_mss = 20)
        //{
        //    bool o = false;
        //    DateTime dt = DateTime.Now + new TimeSpan(0, 0, 0, 0, timeout_in_mss);
        //    while (dt > DateTime.Now)
        //    {
        //        o = check_condition();
        //        if (o)
        //            break;
        //        Application.DoEvents();
        //        Thread.Sleep(poll_interval_in_mss);
        //    }
        //    return o;
        //}   
    }
}

